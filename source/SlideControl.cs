using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

public class SlideControl : Form
{
    public const int StatusFields = 16;
    private const int TimeoutMs = 3000;

    private readonly string _folder;
    private readonly ConcurrentQueue<Tuple<long, string>> _outbox = new ConcurrentQueue<Tuple<long, string>>();
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly System.Windows.Forms.Timer _tick = new System.Windows.Forms.Timer();

    // Written by the network thread, read by the window.
    private volatile string[] _status;
    private volatile bool _sendFailed;
    private long _lastAlive;

    private readonly Label _time = new Label();
    private readonly Label _state = new Label();
    private readonly RadioButton[] _minutes = new RadioButton[3];
    private readonly RadioButton _custom;
    private readonly PaddedBox _customBox = PaddedBox.Number(1, SlideTimer.MaxMinutes, 20, 0);
    private readonly RadioButton _stopwatch;
    private Settings _settings = Settings.Load();
    private readonly RadioButton[] _corners = new RadioButton[4];
    private readonly Button _run = new Button();
    private readonly Button _reset = new Button();
    private readonly Button _take = new Button();
    private readonly Button _add = new Button();
    private readonly Button _show = new Button();
    private readonly Button _quit = new Button();

    public SlideControl(string folder)
    {
        _folder = folder;
        Icon = Program.LoadIcon();
        Text = Strings.ControlTitle;
        Font = new Font("Segoe UI", 11f);
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(380, 570);
        MinimumSize = new Size(360, 460);
        StartPosition = FormStartPosition.CenterScreen;

        TableLayoutPanel grid = new TableLayoutPanel();
        grid.Dock = DockStyle.Fill;
        grid.Padding = new Padding(10);
        grid.ColumnCount = 12;
        for (int i = 0; i < 12; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 12));
        float[] rows = { 21, 8, 10, 11, 11, 15, 12, 12 };
        foreach (float row in rows) grid.RowStyles.Add(new RowStyle(SizeType.Percent, row));
        Controls.Add(grid);

        MenuStrip menu = new MenuStrip();
        menu.RightToLeft = Strings.Rtl;
        menu.Items.Add(Strings.AdvancedSettings, null, delegate { ShowSettings(); });
        menu.Items.Add(Strings.Check, null, delegate { ShowCheck(); });
        menu.Items.Add(Strings.About, null, delegate { ShowAbout(); });
        menu.Items.Add(Strings.OtherLanguage, null, delegate { Program.SwitchLanguage(this); });
        Controls.Add(menu);
        MainMenuStrip = menu;

        _time.Font = new Font("Segoe UI Semibold", 44f);
        _time.TextAlign = ContentAlignment.MiddleCenter;
        _state.TextAlign = ContentAlignment.MiddleCenter;
        _state.RightToLeft = Strings.Rtl;
        Place(grid, _time, 0, 0, 12);
        Place(grid, _state, 1, 0, 12);

        // Less on the left and more on the right in both languages.
        _take.Text = Strings.TakeMinute;
        _take.RightToLeft = Strings.Rtl;
        _take.Click += delegate { Send("minus"); };
        Place(grid, _take, 2, 0, 6);
        _add.Text = Strings.AddMinute;
        _add.RightToLeft = Strings.Rtl;
        _add.Click += delegate { Send("plus"); };
        Place(grid, _add, 2, 6, 6);

        for (int i = 0; i < 3; i++)
        {
            int minutes = (i + 1) * 5;
            _minutes[i] = Choice(Strings.Minutes(minutes), minutes.ToString());
            Place(grid, _minutes[i], 3, Column(i * 3, 3), 3);
        }

        _custom = Choice(Strings.Custom, null);
        _custom.Click += delegate { SendCustomMinutes(); };
        Place(grid, _custom, 4, Column(0, 8), 8);

        _customBox.Inner.AccessibleName = Strings.CustomMinutes;
        _customBox.Inner.KeyPress += OnCustomKeyPress;
        Place(grid, _customBox, 4, Column(8, 4), 4);

        _stopwatch = Choice(Strings.Stopwatch, "up");
        Place(grid, _stopwatch, 3, Column(9, 3), 3);

        _run.Font = new Font(Font.FontFamily, 14f, FontStyle.Bold);
        _run.Click += delegate { Send(State == "running" ? "pause" : "start"); };
        Place(grid, _run, 5, Column(0, 8), 8);

        _reset.Text = Strings.Reset;
        _reset.Click += delegate { Send("reset"); };
        Place(grid, _reset, 5, Column(8, 4), 4);

        // A 2 x 2 block placed by screen position, so not mirrored inside; the block itself comes first in reading order.
        int block = Column(0, 6);
        string[] names = Strings.Corners;
        for (int i = 0; i < 4; i++)
        {
            _corners[i] = Choice(names[i], "corner" + i);
            Place(grid, _corners[i], i < 2 ? 6 : 7, block + (i == 1 || i == 2 ? 0 : 3), 3);
        }

        _show.Click += delegate { Send(IsShown ? "hide" : "show"); };
        Place(grid, _show, 6, Column(6, 6), 6);

        _quit.Text = Strings.Quit;
        _quit.Click += delegate { ConfirmQuit(); };
        Place(grid, _quit, 7, Column(6, 6), 6);

        _tick.Interval = 150;
        _tick.Tick += delegate { RefreshWindow(); };
        RefreshWindow();
    }

    private string State { get { return _status == null ? "" : _status[1]; } }
    private bool IsShown { get { return _status != null && _status[6] == "1"; } }
    private bool IsOtherVersion { get { return _status != null && !SameProtocol(_status); } }
    private string Mode { get { return _status == null || _status.Length < 9 ? "down" : _status[8]; } }

    private bool IsConnected
    {
        get { return _status != null && _clock.ElapsedMilliseconds - Interlocked.Read(ref _lastAlive) < TimeoutMs; }
    }

    public static bool SameProtocol(string[] status) { return status.Length == StatusFields && status[7] == SlideTimer.ProtocolVersion; }

    // For the check window: what the timer is doing, or "" when it cannot be controlled.
    public string TimerState { get { return IsConnected && !IsOtherVersion ? State : ""; } }

    // Grid column in reading order: from the right in Persian, from the left in English.
    private static int Column(int column, int span) { return Strings.Persian ? 12 - column - span : column; }

    private static void Place(TableLayoutPanel grid, Control control, int row, int column, int span)
    {
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(3);
        grid.Controls.Add(control, column, row);
        grid.SetColumnSpan(control, span);
    }

    private RadioButton Choice(string text, string command)
    {
        RadioButton button = new RadioButton();
        button.Text = text;
        button.RightToLeft = Strings.Rtl;
        button.Appearance = Appearance.Button;
        button.AutoCheck = false; // pressed only once the timer reports the change
        button.TextAlign = ContentAlignment.MiddleCenter;
        if (command != null) button.Click += delegate { Send(command); };
        return button;
    }

    private void SendCustomMinutes() { Send(((int)_customBox.NumberBox.Value).ToString()); }

    private void ShowSettings()
    {
        using (SettingsForm form = new SettingsForm(Settings.Load(), Send))
        {
            form.ShowDialog(this);
            _settings = Settings.Load();
        }
    }

    private void ShowCheck()
    {
        using (CheckForm form = new CheckForm(this)) form.ShowDialog(this);
    }

    // Null if this computer may write where the commands and the settings go, else the reason. Can hang with the network.
    public string TestFolders()
    {
        foreach (string folder in new[] { _folder, AppDomain.CurrentDomain.BaseDirectory })
        {
            string file = Path.Combine(folder, "check-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllText(file, "");
                File.Delete(file);
            }
            catch (Exception ex) { if (!IsFileError(ex)) throw; return ex.Message; }
        }
        return null;
    }

    // Sends a number to the timer and waits for it in the status; ms is -1 without an answer. Null without a timer.
    public string[] Ping(out long ms)
    {
        ms = -1;
        if (!IsConnected) return null; // nobody would delete the file
        string id = DateTime.UtcNow.Ticks.ToString();
        Stopwatch watch = Stopwatch.StartNew();
        if (TrySend("ping" + id))
        {
            while (watch.ElapsedMilliseconds < TimeoutMs)
            {
                string[] status = TryReadStatus();
                if (status != null && status.Length == StatusFields && status[StatusFields - 1] == id)
                {
                    ms = watch.ElapsedMilliseconds;
                    return status;
                }
                Thread.Sleep(20);
            }
        }
        return IsConnected ? _status : null;
    }

    private void OnCustomKeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar != '\r') return;
        e.Handled = true;
        if (_custom.Enabled) SendCustomMinutes();
    }

    private void ShowAbout()
    {
        using (AboutForm about = new AboutForm()) about.ShowDialog(this);
    }

    private void ConfirmQuit()
    {
        DialogResult answer = MessageBox.Show(this,
            Strings.QuitConfirm, Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2,
            Strings.Persian ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0);
        if (answer == DialogResult.Yes) Send("quit");
    }

    public void Send(string command)
    {
        _sendFailed = false;
        _outbox.Enqueue(Tuple.Create(_clock.ElapsedMilliseconds, command));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Small or zoomed screens: shrink to the space above the taskbar; the rows are percentages, so all of it scales.
        Rectangle work = Screen.FromControl(this).WorkingArea;
        if (Height > work.Height)
        {
            MinimumSize = new Size(MinimumSize.Width, Math.Min(MinimumSize.Height, work.Height));
            SetBounds(Left, work.Top, Width, work.Height);
        }
        // A lost network can block file calls for many seconds, so they stay off the window's thread.
        Thread network = new Thread(NetworkLoop);
        network.IsBackground = true;
        network.Start();
        _tick.Start();
    }

    private void NetworkLoop()
    {
        string lastBeat = null;
        while (true)
        {
            Tuple<long, string> item;
            while (_outbox.TryDequeue(out item))
            {
                // A command that waited out a lost connection must not fire late.
                if (_clock.ElapsedMilliseconds - item.Item1 > TimeoutMs || !TrySend(item.Item2)) _sendFailed = true;
            }

            string[] status = TryReadStatus();
            if (status != null && status[0] != lastBeat)
            {
                // The first read may be a file left by a timer that is gone; wait for it to change.
                if (lastBeat != null)
                {
                    _status = status;
                    Interlocked.Exchange(ref _lastAlive, _clock.ElapsedMilliseconds);
                }
                lastBeat = status[0];
            }
            Thread.Sleep(150);
        }
    }

    private static bool IsFileError(Exception ex) { return ex is IOException || ex is UnauthorizedAccessException; }

    private bool TrySend(string command)
    {
        string name = Path.Combine(_folder, DateTime.UtcNow.Ticks.ToString("D19") + "-" + Guid.NewGuid().ToString("N"));
        try
        {
            // Renamed when complete, so the timer never reads a half-written command.
            File.WriteAllText(name + ".tmp", command);
            File.Move(name + ".tmp", name + ".req");
            return true;
        }
        catch (Exception ex) { if (!IsFileError(ex)) throw; return false; }
    }

    private string[] TryReadStatus()
    {
        try
        {
            using (FileStream stream = new FileStream(Path.Combine(_folder, "status.txt"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                string[] parts = reader.ReadToEnd().Split('|');
                // Seven fields come from a version 1 timer, nine from 2.0 and 2.1; more than ours from a newer one.
                return (parts.Length == 7 || parts.Length == 9 || parts.Length >= StatusFields) && parts[6].Length == 1 ? parts : null;
            }
        }
        catch (Exception ex) { if (!IsFileError(ex)) throw; return null; }
    }

    private void RefreshWindow()
    {
        bool connected = IsConnected;
        string[] status = _status;
        string state = State;
        bool running = state == "running";
        int level = connected ? int.Parse(status[3]) : 0;
        if (connected && status.Length == 7 && level == 2) level = TimerView.Overtime;
        bool overtime = level == TimerView.Overtime;
        Stage colors = _settings.GetStage(level);

        _time.Text = connected ? status[2] : "--:--";
        _time.BackColor = colors.Back;
        _time.ForeColor = colors.Fore;

        bool problem = !connected || _sendFailed || IsOtherVersion;
        _state.Text = !connected ? Strings.Disconnected
            : _sendFailed ? Strings.SendFailed
            : IsOtherVersion ? Strings.OtherVersion
            : running ? (overtime ? Strings.Overtime : Strings.Running)
            : state == "paused" ? Strings.Paused
            : state == "demo" ? Strings.Demo
            : Strings.Ready;
        bool same = connected && !IsOtherVersion;
        if (!problem && status[9] != "0") _state.Text += " · " + Strings.Added(status[9][0] == '-' ? "\u2212" + status[9].Substring(1) : "+" + status[9]);
        _add.Enabled = same && status[10].IndexOf('+') >= 0;
        _take.Enabled = same && status[10].IndexOf('-') >= 0;
        _state.BackColor = problem ? Color.Firebrick : SystemColors.Control;
        _state.ForeColor = problem ? Color.White : SystemColors.ControlText;

        // Locked while running: one stray click would wipe the speaker's time.
        foreach (RadioButton button in _minutes) button.Enabled = connected && !running;
        _custom.Enabled = _customBox.Enabled = _reset.Enabled = connected && !running;
        _stopwatch.Enabled = connected && !running && status.Length > 7;
        foreach (RadioButton button in _corners) button.Enabled = connected;
        _run.Enabled = connected;
        _show.Enabled = connected;
        _quit.Enabled = connected;

        _run.Text = running ? Strings.Pause : state == "paused" ? Strings.Resume : Strings.Start;
        _show.Text = connected && !IsShown ? Strings.Show : Strings.Hide;
        string mode = Mode;
        bool preset = false;
        for (int i = 0; i < 3; i++)
        {
            _minutes[i].Checked = connected && mode == "down" && status[4] == ((i + 1) * 5).ToString();
            preset |= _minutes[i].Checked;
        }
        _custom.Checked = connected && mode == "down" && !preset;
        _stopwatch.Checked = connected && mode == "up";
        for (int i = 0; i < 4; i++) _corners[i].Checked = connected && status[5] == i.ToString();
    }
}
