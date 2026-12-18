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
    private readonly NumericUpDown _customMinutes = new NumericUpDown();
    private readonly RadioButton[] _corners = new RadioButton[4];
    private readonly Button _run = new Button();
    private readonly Button _reset = new Button();
    private readonly Button _show = new Button();
    private readonly Button _quit = new Button();

    public SlideControl(string folder)
    {
        _folder = folder;
        Icon = Program.LoadIcon();
        Text = "کنترل تایمر";
        Font = new Font("Segoe UI", 11f);
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(380, 640);
        MinimumSize = new Size(340, 600);
        StartPosition = FormStartPosition.CenterScreen;

        TableLayoutPanel grid = new TableLayoutPanel();
        grid.Dock = DockStyle.Fill;
        grid.Padding = new Padding(10);
        grid.ColumnCount = 6;
        for (int i = 0; i < 6; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6));
        float[] rows = { 22, 8, 11, 11, 14, 10, 10, 10, 10 };
        foreach (float row in rows) grid.RowStyles.Add(new RowStyle(SizeType.Percent, row));
        Controls.Add(grid);

        MenuStrip menu = new MenuStrip();
        menu.RightToLeft = RightToLeft.Yes;
        menu.Items.Add("درباره برنامه", null, delegate { ShowAbout(); });
        Controls.Add(menu);
        MainMenuStrip = menu;

        _time.Font = new Font("Segoe UI Semibold", 44f);
        _time.TextAlign = ContentAlignment.MiddleCenter;
        _state.TextAlign = ContentAlignment.MiddleCenter;
        _state.RightToLeft = RightToLeft.Yes;
        Place(grid, _time, 0, 0, 6);
        Place(grid, _state, 1, 0, 6);

        for (int i = 0; i < 3; i++)
        {
            string minutes = ((i + 1) * 5).ToString();
            _minutes[i] = Choice(minutes + " دقیقه", minutes);
            Place(grid, _minutes[i], 2, 4 - i * 2, 2);
        }

        _custom = Choice("زمان دلخواه (دقیقه)", null);
        _custom.Click += delegate { SendCustomMinutes(); };
        Place(grid, _custom, 3, 2, 4);

        _customMinutes.Minimum = 1;
        _customMinutes.Maximum = SlideTimer.MaxMinutes;
        _customMinutes.Value = 20;
        _customMinutes.TextAlign = HorizontalAlignment.Center;
        _customMinutes.Font = new Font(Font.FontFamily, 15f);
        _customMinutes.AccessibleName = "تعداد دقیقه‌ی دلخواه";
        _customMinutes.KeyPress += OnCustomKeyPress;
        Place(grid, _customMinutes, 3, 0, 2);
        _customMinutes.Dock = DockStyle.None;
        _customMinutes.Anchor = AnchorStyles.Left | AnchorStyles.Right;

        _run.Font = new Font(Font.FontFamily, 14f, FontStyle.Bold);
        _run.Click += delegate { Send(State == "running" ? "pause" : "start"); };
        Place(grid, _run, 4, 0, 6);

        _reset.Text = "ریست تایمر";
        _reset.Click += delegate { Send("reset"); };
        Place(grid, _reset, 5, 0, 6);

        // Same numbering as the timer: 0 top right, 1 top left, 2 bottom left, 3 bottom right.
        string[] names = { "بالا راست", "بالا چپ", "پایین چپ", "پایین راست" };
        for (int i = 0; i < 4; i++)
        {
            _corners[i] = Choice(names[i], "corner" + i);
            Place(grid, _corners[i], i < 2 ? 6 : 7, i == 1 || i == 2 ? 0 : 3, 3);
        }

        _show.Click += delegate { Send(IsShown ? "hide" : "show"); };
        Place(grid, _show, 8, 3, 3);

        _quit.Text = "بستن تایمر";
        _quit.Click += delegate { ConfirmQuit(); };
        Place(grid, _quit, 8, 0, 3);

        _tick.Interval = 150;
        _tick.Tick += delegate { RefreshWindow(); };
        RefreshWindow();
    }

    private string State { get { return _status == null ? "" : _status[1]; } }
    private bool IsShown { get { return _status != null && _status[6] == "1"; } }

    private bool IsConnected
    {
        get { return _status != null && _clock.ElapsedMilliseconds - Interlocked.Read(ref _lastAlive) < TimeoutMs; }
    }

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
        button.RightToLeft = RightToLeft.Yes;
        button.Appearance = Appearance.Button;
        button.AutoCheck = false; // pressed only once the timer reports the change
        button.TextAlign = ContentAlignment.MiddleCenter;
        if (command != null) button.Click += delegate { Send(command); };
        return button;
    }

    private void SendCustomMinutes() { Send(((int)_customMinutes.Value).ToString()); }

    private void OnCustomKeyPress(object sender, KeyPressEventArgs e)
    {
        // The Persian keyboard types ۰-۹, which the number box cannot parse.
        if (char.IsDigit(e.KeyChar)) e.KeyChar = (char)('0' + (int)char.GetNumericValue(e.KeyChar));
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
            "تایمر بسته شود؟ اجرای دوباره فقط از روی سیستم ارائه‌دهنده ممکن است.", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        if (answer == DialogResult.Yes) Send("quit");
    }

    private void Send(string command)
    {
        _sendFailed = false;
        _outbox.Enqueue(Tuple.Create(_clock.ElapsedMilliseconds, command));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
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
                return parts.Length == 7 && parts[6].Length == 1 ? parts : null;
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
        bool warning = connected && status[3] == "1";
        bool overtime = connected && status[3] == "2";

        _time.Text = connected ? status[2] : "--:--";
        _time.BackColor = overtime ? Color.FromArgb(200, 0, 0) : warning ? Color.White : Color.Black;
        _time.ForeColor = warning ? Color.Black : Color.White;

        bool problem = !connected || _sendFailed;
        _state.Text = !connected ? "ارتباط با تایمر قطع است"
            : _sendFailed ? "دستور ارسال نشد؛ دوباره بزن"
            : running ? (overtime ? "وقت تمام شده؛ شمارش منفی" : "در حال اجرا")
            : state == "paused" ? "متوقف"
            : "آماده‌ی شروع";
        _state.BackColor = problem ? Color.Firebrick : SystemColors.Control;
        _state.ForeColor = problem ? Color.White : SystemColors.ControlText;

        // Locked while running: one stray click would wipe the speaker's time.
        foreach (RadioButton button in _minutes) button.Enabled = connected && !running;
        _custom.Enabled = _customMinutes.Enabled = _reset.Enabled = connected && !running;
        foreach (RadioButton button in _corners) button.Enabled = connected;
        _run.Enabled = connected;
        _show.Enabled = connected;
        _quit.Enabled = connected;

        _run.Text = running ? "توقف" : state == "paused" ? "ادامه" : "شروع";
        _show.Text = connected && !IsShown ? "نمایش تایمر" : "مخفی کردن";
        bool preset = false;
        for (int i = 0; i < 3; i++)
        {
            _minutes[i].Checked = connected && status[4] == ((i + 1) * 5).ToString();
            preset |= _minutes[i].Checked;
        }
        _custom.Checked = connected && !preset;
        for (int i = 0; i < 4; i++) _corners[i].Checked = connected && status[5] == i.ToString();
    }
}
