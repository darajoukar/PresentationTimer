using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class SlideTimer : Form
{
    public const int MaxMinutes = 180;
    public const string ProtocolVersion = "2";
    private const int HeartbeatMs = 1000;
    private const int WmHotkey = 0x0312;
    private const uint ModNoRepeat = 0x4000;

    private readonly Stopwatch _watch = new Stopwatch();
    private readonly Timer _tick = new Timer();
    private readonly string _remoteFolder;
    private readonly HashSet<string> _handled = new HashSet<string>();
    private readonly Stopwatch _sinceStatus = Stopwatch.StartNew();
    private readonly Stopwatch _sinceSettingsCheck = Stopwatch.StartNew();
    private Settings _settings = Settings.Load();
    private DateTime _settingsTime = Settings.FileTime();
    private string _sentStatus;
    private WebServer _web;
    private string _webSetup; // port|key in use, "" while off, null before the first start
    private string _webError;
    private volatile bool _networkChanged;
    private volatile string _firewall = "unknown"; // allowed, blocked, asking or unknown; set on pool threads
    private readonly Stopwatch _sinceFirewallCheck = Stopwatch.StartNew();
    private readonly ConcurrentQueue<string> _webCommands = new ConcurrentQueue<string>(); // from server threads
    private volatile string _webStatus = "{}";
    private long _durationMs;
    private long _totalMs;
    private string _mode = "down"; // down, or up (stopwatch)
    private int _corner;
    private string _painted = "";
    private Rectangle _placed;

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo { public int Size; public Rect Monitor; public Rect Work; public int Flags; }

    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindow(string className, string title);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint flags);
    [DllImport("user32.dll")] private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int w, int h, uint flags);
    [DllImport("user32.dll")] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

    public SlideTimer(double minutes, string remoteFolder)
    {
        _remoteFolder = remoteFolder;
        _durationMs = _totalMs = (long)(minutes * 60000);
        Text = "SlideTimer";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        ShowInTaskbar = false;
        DoubleBuffered = true;
        Opacity = _settings.Opacity;
        _tick.Interval = 100;
        _tick.Tick += delegate { ReloadSettings(); RunRemoteCommands(); RunWebCommands(); RefreshTimer(); WriteStatus(); };
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            // TOPMOST | TRANSPARENT (click-through) | TOOLWINDOW | LAYERED | NOACTIVATE
            cp.ExStyle |= 0x8 | 0x20 | 0x80 | 0x80000 | 0x8000000;
            return cp;
        }
    }

    private long RemainingMs { get { return _durationMs - _watch.ElapsedMilliseconds; } } // negative in overtime

    private int CurrentLevel { get { return _mode == "up" ? 0 : TimerView.Level(_settings, RemainingMs, _totalMs); } }

    private string CurrentText
    {
        get
        {
            // Elapsed time is passed as negative so it rounds down like a stopwatch; the sign is dropped.
            if (_mode == "up") return TimerView.FormatTime(-_watch.ElapsedMilliseconds, _settings.Format).TrimStart('-');
            return TimerView.FormatTime(RemainingMs, _settings.Format);
        }
    }

    public static string DescribeState(bool running, long elapsedMs)
    {
        if (running) return "running";
        return elapsedMs == 0 ? "ready" : "paused";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        StartRemote();
        NetworkChange.NetworkAddressChanged += delegate { _networkChanged = true; };
        StartWeb();
        _tick.Start();
        _watch.Reset();
        List<string> failed = RegisterHotKeys();
        if (failed.Count > 0) MessageBox.Show(Strings.HotKeysTaken + string.Join("\n", failed.ToArray()), Text);
        RefreshTimer();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _tick.Stop();
        StopWeb();
        TryDelete(WebFile);
        TryDelete(StatusFile);
        base.OnFormClosed(e);
    }

    private List<string> RegisterHotKeys()
    {
        List<string> failed = new List<string>();
        for (int i = 0; i < Settings.HotKeyActions.Length; i++)
        {
            UnregisterHotKey(Handle, i);
            Keys keys = _settings.HotKey(Settings.HotKeyActions[i]);
            if (keys == Keys.None) continue;
            uint modifiers = ModNoRepeat | ((keys & Keys.Alt) != 0 ? 1u : 0) | ((keys & Keys.Control) != 0 ? 2u : 0) | ((keys & Keys.Shift) != 0 ? 4u : 0);
            if (!RegisterHotKey(Handle, i, modifiers, (uint)(keys & Keys.KeyCode))) failed.Add(Settings.FormatHotKey(keys));
        }
        return failed;
    }

    // The control window saves settings.ini in this folder; a new timestamp means "Apply" was pressed.
    private void ReloadSettings()
    {
        if (_sinceSettingsCheck.ElapsedMilliseconds < 1000) return;
        _sinceSettingsCheck.Restart();
        if (_networkChanged) ReportWeb();
        if (_web != null && _firewall != "asking" && _sinceFirewallCheck.ElapsedMilliseconds >= 5000) CheckFirewall();
        DateTime time = Settings.FileTime();
        if (time == _settingsTime) return;
        _settingsTime = time;
        _settings = Settings.Load();
        StartWeb();
        RegisterHotKeys();
        _placed = Rectangle.Empty;
        _painted = "";
    }

    private string WebFile { get { return Path.Combine(_remoteFolder, "web.txt"); } }

    // Starts, stops or moves the web server when its settings change, and tells the settings dialog the result in web.txt:
    // "off", "on|port|key|address,address...|firewall state" or "error|port|message".
    private void StartWeb()
    {
        string setup = _settings.WebOn ? _settings.WebPort + "|" + _settings.Get("web_key") : "";
        if (setup == _webSetup) return;
        StopWeb();
        _webSetup = setup;
        _webError = null;
        if (_firewall != "asking") _firewall = "unknown";
        if (setup.Length > 0)
        {
            WebControl control = new WebControl(delegate { return _webStatus; }, _webCommands.Enqueue);
            try { _web = new WebServer(_settings.WebPort, _settings.Get("web_key"), control.Handle); }
            catch (SocketException ex) { _webError = ex.Message; }
        }
        if (_web != null) CheckFirewall();
        ReportWeb();
    }

    // Hundreds of rules to read, so not on the thread that draws the timer.
    private void CheckFirewall()
    {
        _sinceFirewallCheck.Restart();
        int port = _settings.WebPort;
        System.Threading.ThreadPool.QueueUserWorkItem(delegate
        {
            string state;
            try { state = Firewall.Allows(port) ? "allowed" : "blocked"; }
            catch (Exception) { state = "unknown"; } // only a hint; it must never stop the timer
            if (_firewall == "asking" || _firewall == state) return;
            _firewall = state;
            _networkChanged = true;
        });
    }

    // Asked for from the settings dialog. A message here first says who is asking, and brings Windows' question to the front.
    private void AllowFirewall()
    {
        if (_web == null || _firewall == "asking") return;
        _firewall = "asking";
        _networkChanged = true;
        System.Threading.Thread thread = new System.Threading.Thread(delegate()
        {
            const MessageBoxOptions onTop = (MessageBoxOptions)0x50000; // MB_TOPMOST | MB_SETFOREGROUND
            try
            {
                if (MessageBox.Show(Strings.FirewallAsk, Strings.AppName, MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1,
                    onTop | (Strings.Persian ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0)) == DialogResult.OK) Firewall.Allow();
            }
            catch (Exception ex) { MessageBox.Show(Strings.FirewallFailed + ex.Message, Strings.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, onTop); }
            _firewall = "unknown"; // checked again within 5 s
            _networkChanged = true;
        });
        thread.SetApartmentState(System.Threading.ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
    }

    private void ReportWeb()
    {
        _networkChanged = false;
        string report = _web != null ? "on|" + _webSetup + "|" + string.Join(",", WebServer.Addresses().ToArray()) + "|" + _firewall
            : _webError != null ? "error|" + _settings.WebPort + "|" + _webError
            : "off";
        try { File.WriteAllText(WebFile, report); }
        catch (Exception ex) { if (!IsFileError(ex)) throw; }
    }

    private void StopWeb()
    {
        if (_web != null) _web.Stop();
        _web = null;
    }

    private void RunWebCommands()
    {
        string command;
        while (!IsDisposed && _webCommands.TryDequeue(out command)) RunRemoteCommand(command);
    }

    private string StatusFile { get { return Path.Combine(_remoteFolder, "status.txt"); } }

    private void StartRemote()
    {
        try
        {
            Directory.CreateDirectory(_remoteFolder);
            // Commands left over from an earlier run must not act on this one.
            foreach (string file in Directory.GetFiles(_remoteFolder, "*.req"))
            {
                _handled.Add(file);
                TryDelete(file);
            }
            WriteStatus();
        }
        catch (Exception ex)
        {
            if (!IsFileError(ex)) throw;
            MessageBox.Show(Strings.RemoteFailed + ex.Message, Text);
        }
    }

    private static bool IsFileError(Exception ex) { return ex is IOException || ex is UnauthorizedAccessException; }

    private static bool TryDelete(string file)
    {
        try { File.Delete(file); return true; }
        catch (Exception ex) { if (!IsFileError(ex)) throw; return false; }
    }

    private void RunRemoteCommands()
    {
        try
        {
            string[] files = Directory.GetFiles(_remoteFolder, "*.req");
            Array.Sort(files, StringComparer.Ordinal);
            foreach (string file in files)
            {
                if (_handled.Contains(file)) continue;
                string command = File.ReadAllText(file).Trim();
                // Remembered only if it cannot be deleted, so it never runs twice.
                if (!TryDelete(file)) _handled.Add(file);
                RunRemoteCommand(command);
            }
        }
        catch (Exception ex) { if (!IsFileError(ex)) throw; } // retried on the next tick
    }

    private void RunRemoteCommand(string command)
    {
        int minutes;
        if (int.TryParse(command, NumberStyles.None, CultureInfo.InvariantCulture, out minutes))
        {
            if (minutes >= 1 && minutes <= MaxMinutes) SetMinutes(minutes);
            return;
        }
        switch (command)
        {
            case "up": SetStopwatch(); break;
            case "start": Start(); break;
            case "pause": _watch.Stop(); break;
            case "reset": _watch.Reset(); break;
            case "corner0": _corner = 0; break;
            case "corner1": _corner = 1; break;
            case "corner2": _corner = 2; break;
            case "corner3": _corner = 3; break;
            case "show": Visible = true; break;
            case "hide": Visible = false; break;
            case "firewall": AllowFirewall(); break; // not offered by the web page
            case "quit": Close(); break;
        }
    }

    private void WriteStatus()
    {
        if (IsDisposed) return;
        if (_web != null) _webStatus = WebStatus();
        string status = string.Join("|", new string[]
        {
            DescribeState(_watch.IsRunning, _watch.ElapsedMilliseconds),
            CurrentText,
            CurrentLevel.ToString(),
            _mode == "down" ? (_durationMs / 60000).ToString() : "0",
            _corner.ToString(),
            Visible ? "1" : "0",
            ProtocolVersion,
            _mode
        });
        if (status == _sentStatus && _sinceStatus.ElapsedMilliseconds < HeartbeatMs) return;
        try
        {
            // The leading number changes on every write; the control window uses it to see the timer is alive.
            File.WriteAllText(StatusFile, DateTime.UtcNow.Ticks + "|" + status);
            _sentStatus = status;
            _sinceStatus.Restart();
        }
        catch (Exception ex) { if (!IsFileError(ex)) throw; } // retried on the next tick
    }

    private string WebStatus()
    {
        Stage stage = _settings.GetStage(CurrentLevel);
        return "{\"state\":" + WebControl.Text(DescribeState(_watch.IsRunning, _watch.ElapsedMilliseconds))
            + ",\"time\":" + WebControl.Text(CurrentText)
            + ",\"level\":" + CurrentLevel
            + ",\"minutes\":" + (_mode == "down" ? _durationMs / 60000 : 0)
            + ",\"corner\":" + _corner
            + ",\"visible\":" + (Visible ? "true" : "false")
            + ",\"mode\":" + WebControl.Text(_mode)
            + ",\"fg\":" + WebControl.Text(Html(stage.Fore))
            + ",\"bg\":" + WebControl.Text(Html(stage.Back)) + "}";
    }

    private static string Html(Color color) { return string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B); }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey) OnHotKey(Settings.HotKeyActions[m.WParam.ToInt32()]);
        base.WndProc(ref m);
    }

    private void OnHotKey(string action)
    {
        switch (action)
        {
            case "5min": SetMinutes(5); break;
            case "10min": SetMinutes(10); break;
            case "15min": SetMinutes(15); break;
            case "start":
                if (_watch.IsRunning) _watch.Stop(); else Start();
                break;
            case "reset": _watch.Reset(); break;
            case "corner": _corner = (_corner + 1) % 4; break;
            case "hide": Visible = !Visible; break;
            case "quit": Close(); return;
        }
        RefreshTimer();
    }

    private void SetMinutes(int minutes)
    {
        _mode = "down";
        _durationMs = _totalMs = minutes * 60000L;
        _watch.Reset();
    }

    private void SetStopwatch()
    {
        _mode = "up";
        _watch.Reset();
    }

    private void Start() { _watch.Start(); }

    private void RefreshTimer()
    {
        // Re-applied every tick: PowerPoint raises its own slide show window above others.
        if (Visible) Place();

        int level = CurrentLevel;
        Stage stage = _settings.GetStage(level);
        long inLevel = TimerView.TimeInLevel(_settings, level, RemainingMs, _totalMs);
        float alpha = TimerView.PulseAlpha(stage, inLevel);
        bool pulsing = level > 0 && stage.Pulse != "none" && (stage.PulseForMs == 0 || inLevel <= stage.PulseForMs);
        _tick.Interval = pulsing ? 40 : 100; // smooth enough for a fade
        double opacity = Math.Round(_settings.Opacity * alpha, 2);
        if (Opacity != opacity) Opacity = opacity;

        string state = CurrentText + level;
        if (state == _painted) return;
        _painted = state;
        Invalidate();
    }

    private Rectangle MonitorBounds()
    {
        string monitor = _settings.Monitor;
        int number;
        if (int.TryParse(monitor, out number) && number >= 1 && number <= Screen.AllScreens.Length) return Screen.AllScreens[number - 1].Bounds;
        // "screenClass" is PowerPoint's full-screen show window; without one, the primary monitor.
        IntPtr window = monitor == "primary" ? IntPtr.Zero : FindWindow("screenClass", null);
        MonitorInfo info = new MonitorInfo();
        info.Size = Marshal.SizeOf(typeof(MonitorInfo));
        if (!GetMonitorInfo(MonitorFromWindow(window, 1), ref info)) return Screen.PrimaryScreen.Bounds;
        return Rectangle.FromLTRB(info.Monitor.Left, info.Monitor.Top, info.Monitor.Right, info.Monitor.Bottom);
    }

    private void Place()
    {
        Rectangle box = TimerView.Place(MonitorBounds(), _settings, _corner);
        if (box.Size != _placed.Size)
        {
            using (System.Drawing.Drawing2D.GraphicsPath shape = TimerView.Shape(new RectangleF(0, 0, box.Width, box.Height), _settings))
                Region = new Region(shape);
        }
        _placed = box;
        SetWindowPos(Handle, new IntPtr(-1), box.X, box.Y, box.Width, box.Height, 0x10); // TOPMOST, NOACTIVATE
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        int level = CurrentLevel;
        e.Graphics.Clear(_settings.GetStage(level).Back);
        TimerView.Draw(e.Graphics, ClientRectangle, _settings, _settings.GetStage(level), CurrentText, 1f);
    }

    public static void Start(double minutes, string remoteFolder)
    {
        bool isFirst;
        using (new System.Threading.Mutex(true, "SlideTimer.SingleInstance", out isFirst))
        {
            if (!isFirst)
            {
                MessageBox.Show(Strings.AlreadyRunning, "SlideTimer");
                return;
            }
            SetThreadDpiAwarenessContext(new IntPtr(-4)); // per-monitor v2: real pixels on mixed-scale displays
            Application.Run(new SlideTimer(minutes, remoteFolder));
        }
    }
}
