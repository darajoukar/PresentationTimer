using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class SlideTimer : Form
{
    public const int MaxMinutes = 180;
    private const int WarningMs = 60000;
    private const int HeartbeatMs = 1000;
    private const int WmHotkey = 0x0312;
    private const uint CtrlAltNoRepeat = 0x4003;

    private static readonly Keys[] HotKeys =
    {
        Keys.D1, Keys.D2, Keys.D3, Keys.S, Keys.R, Keys.C, Keys.H, Keys.Q
    };

    private readonly Stopwatch _watch = new Stopwatch();
    private readonly Timer _tick = new Timer();
    private readonly string _remoteFolder;
    private readonly HashSet<string> _handled = new HashSet<string>();
    private readonly Stopwatch _sinceStatus = Stopwatch.StartNew();
    private string _sentStatus;
    private long _durationMs;
    private int _corner;
    private string _painted = "";

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo { public int Size; public Rect Monitor; public Rect Work; public int Flags; }

    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindow(string className, string title);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint flags);
    [DllImport("user32.dll")] private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int w, int h, uint flags);
    [DllImport("user32.dll")] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

    public SlideTimer(double minutes, string remoteFolder)
    {
        _remoteFolder = remoteFolder;
        _durationMs = (long)(minutes * 60000);
        Text = "SlideTimer";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        ShowInTaskbar = false;
        DoubleBuffered = true;
        Opacity = 0.85;
        _tick.Interval = 100;
        _tick.Tick += delegate { RunRemoteCommands(); RefreshTimer(); WriteStatus(); };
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

    public static string FormatTime(long ms)
    {
        long seconds = ms > 0 ? (ms + 999) / 1000 : -ms / 1000;
        string sign = ms < 0 && seconds > 0 ? "-" : "";
        return string.Format("{0}{1:00}:{2:00}", sign, seconds / 60, seconds % 60);
    }

    // 0 normal, 1 last minute, 2 time is up
    public static int Level(long remainingMs)
    {
        if (remainingMs <= 0) return 2;
        return remainingMs <= WarningMs ? 1 : 0;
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
        _tick.Start();
        List<string> failed = new List<string>();
        for (int i = 0; i < HotKeys.Length; i++)
        {
            if (!RegisterHotKey(Handle, i, CtrlAltNoRepeat, (uint)HotKeys[i]))
                failed.Add("Ctrl+Alt+" + HotKeys[i].ToString().Replace("D1", "1").Replace("D2", "2").Replace("D3", "3"));
        }
        if (failed.Count > 0)
            MessageBox.Show("این کلیدها را برنامه‌ی دیگری گرفته و کار نمی‌کنند:\n" + string.Join("\n", failed.ToArray()), Text);
        RefreshTimer();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _tick.Stop();
        TryDelete(StatusFile);
        base.OnFormClosed(e);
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
            MessageBox.Show("کنترل از راه دور کار نمی‌کند، ولی کلیدهای میانبر فعال‌اند:\n" + ex.Message, Text);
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
        if (int.TryParse(command, out minutes))
        {
            if (minutes >= 1 && minutes <= MaxMinutes) SetMinutes(minutes);
            return;
        }
        switch (command)
        {
            case "start": _watch.Start(); break;
            case "pause": _watch.Stop(); break;
            case "reset": _watch.Reset(); break;
            case "corner0": _corner = 0; break;
            case "corner1": _corner = 1; break;
            case "corner2": _corner = 2; break;
            case "corner3": _corner = 3; break;
            case "show": Visible = true; break;
            case "hide": Visible = false; break;
            case "quit": Close(); break;
        }
    }

    private void WriteStatus()
    {
        if (IsDisposed) return;
        string status = string.Join("|", new string[]
        {
            DescribeState(_watch.IsRunning, _watch.ElapsedMilliseconds),
            FormatTime(RemainingMs),
            Level(RemainingMs).ToString(),
            (_durationMs / 60000).ToString(),
            _corner.ToString(),
            Visible ? "1" : "0"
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

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey) OnHotKey(HotKeys[m.WParam.ToInt32()]);
        base.WndProc(ref m);
    }

    private void OnHotKey(Keys key)
    {
        switch (key)
        {
            case Keys.D1: SetMinutes(5); break;
            case Keys.D2: SetMinutes(10); break;
            case Keys.D3: SetMinutes(15); break;
            case Keys.S:
                if (_watch.IsRunning) _watch.Stop(); else _watch.Start();
                break;
            case Keys.R: _watch.Reset(); break;
            case Keys.C: _corner = (_corner + 1) % 4; break;
            case Keys.H: Visible = !Visible; break;
            case Keys.Q: Close(); return;
        }
        RefreshTimer();
    }

    private void SetMinutes(int minutes)
    {
        _durationMs = minutes * 60000L;
        _watch.Reset();
    }

    private void RefreshTimer()
    {
        // Re-applied every tick: PowerPoint raises its own slide show window above others.
        if (Visible) Place();
        string state = FormatTime(RemainingMs) + Level(RemainingMs);
        if (state == _painted) return;
        _painted = state;
        Invalidate();
    }

    private void Place()
    {
        // "screenClass" is PowerPoint's full-screen show window; without one, use the primary monitor.
        IntPtr monitor = MonitorFromWindow(FindWindow("screenClass", null), 1);
        MonitorInfo info = new MonitorInfo();
        info.Size = Marshal.SizeOf(typeof(MonitorInfo));
        if (!GetMonitorInfo(monitor, ref info)) return;

        Rect r = info.Monitor;
        int height = (r.Bottom - r.Top) * 7 / 100;
        int width = height * 5 / 2;
        int margin = height / 4;
        bool left = _corner == 1 || _corner == 2;
        bool bottom = _corner == 2 || _corner == 3;
        int x = left ? r.Left + margin : r.Right - margin - width;
        int y = bottom ? r.Bottom - margin - height : r.Top + margin;
        SetWindowPos(Handle, new IntPtr(-1), x, y, width, height, 0x10); // TOPMOST, NOACTIVATE
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        long remaining = RemainingMs;
        int level = Level(remaining);
        e.Graphics.Clear(level == 2 ? Color.FromArgb(200, 0, 0) : level == 1 ? Color.White : Color.Black);
        e.Graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        using (Font font = new Font("Segoe UI Semibold", Math.Max(1, ClientSize.Height * 0.68f), GraphicsUnit.Pixel))
        using (StringFormat format = new StringFormat(StringFormatFlags.NoWrap))
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString(FormatTime(remaining), font, level == 1 ? Brushes.Black : Brushes.White, ClientRectangle, format);
        }
    }

    public static void Start(double minutes, string remoteFolder)
    {
        bool isFirst;
        using (new System.Threading.Mutex(true, "SlideTimer.SingleInstance", out isFirst))
        {
            if (!isFirst)
            {
                MessageBox.Show("تایمر از قبل باز است.", "SlideTimer");
                return;
            }
            SetThreadDpiAwarenessContext(new IntPtr(-4)); // per-monitor v2: real pixels on mixed-scale displays
            Application.Run(new SlideTimer(minutes, remoteFolder));
        }
    }
}
