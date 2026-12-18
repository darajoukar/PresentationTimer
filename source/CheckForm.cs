using System;
using System.Drawing;
using System.Windows.Forms;

// Checks before an event that the folder, the timer and the presentation computer are ready.
public class CheckForm : Form
{
    private const int SlowMs = 1000;

    private class Row
    {
        public readonly string Title;
        public readonly char Mark; // + fine, - a problem, ! worth a look, ? not checked
        public readonly string Text;
        public Row(string title, char mark, string text) { Title = title; Mark = mark; Text = text; }
    }

    private readonly SlideControl _control;
    private readonly TableLayoutPanel _table = new TableLayoutPanel();
    private readonly Button _again = new Button();
    private readonly Button _demo = new Button();
    private readonly Timer _tick = new Timer();

    public CheckForm(SlideControl control)
    {
        _control = control;
        Text = Strings.Check;
        Icon = Program.LoadIcon();
        Font = new Font("Segoe UI", 10f);
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(560, 560);
        MinimumSize = new Size(440, 360);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        RightToLeft = Strings.Rtl;
        RightToLeftLayout = Strings.Persian;

        _table.Dock = DockStyle.Fill;
        _table.AutoScroll = true;
        _table.Padding = new Padding(12);
        _table.ColumnCount = 2;
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(_table);

        FlowLayoutPanel buttons = new FlowLayoutPanel();
        buttons.Dock = DockStyle.Bottom;
        buttons.AutoSize = true;
        buttons.Padding = new Padding(10);
        AddButton(buttons, _again, Strings.CheckAgain);
        _again.Click += delegate { Run(); };
        AddButton(buttons, _demo, Strings.CheckDemo);
        _demo.Click += delegate { _control.Send("demo"); };
        Button close = new Button();
        AddButton(buttons, close, Strings.Close);
        close.DialogResult = DialogResult.Cancel;
        CancelButton = close;
        Controls.Add(buttons);

        _tick.Interval = 200;
        _tick.Tick += delegate { RefreshDemo(); };
        RefreshDemo();
    }

    private static void AddButton(FlowLayoutPanel panel, Button button, string text)
    {
        button.Text = text;
        button.AutoSize = true;
        button.MinimumSize = new Size(110, 36);
        panel.Controls.Add(button);
    }

    private void RefreshDemo()
    {
        string state = _control.TimerState;
        _demo.Enabled = state == "ready" || state == "paused";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Keep the dialog inside the space above the taskbar.
        Rectangle work = Screen.FromControl(this).WorkingArea;
        int width = Math.Min(Width, work.Width), height = Math.Min(Height, work.Height);
        SetBounds(Math.Max(work.Left, Math.Min(Left, work.Right - width)), Math.Max(work.Top, Math.Min(Top, work.Bottom - height)), width, height);
        _tick.Start();
        Run();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _tick.Stop();
        base.OnFormClosed(e);
    }

    // Off the window's thread: a lost network can block file calls for many seconds.
    private void Run()
    {
        _again.Enabled = false;
        ShowRows(new[] { new Row(Strings.CheckRunning, '?', "") });
        System.Threading.ThreadPool.QueueUserWorkItem(delegate
        {
            string folderError = _control.TestFolders();
            long ms;
            string[] status = _control.Ping(out ms);
            Row[] rows = Rows(folderError, status, ms);
            try { BeginInvoke(new Action(delegate { ShowRows(rows); _again.Enabled = true; })); }
            catch (InvalidOperationException) { } // the dialog was closed
        });
    }

    // status: the timer's last status, or null without a timer; ms: how long it took to answer, or -1.
    private static Row[] Rows(string folderError, string[] status, long ms)
    {
        bool known = status != null && SlideControl.SameProtocol(status);
        bool same = known && status[11] == Program.Version;
        return new[]
        {
            folderError == null ? new Row(Strings.CheckFolder, '+', Strings.CheckFolderOk)
                : new Row(Strings.CheckFolder, '-', Strings.CheckFolderFix + folderError),
            ms < 0 ? new Row(Strings.CheckTimer, '-', Strings.CheckTimerFix)
                : ms > SlowMs ? new Row(Strings.CheckTimer, '!', Strings.CheckTimerSlow(ms))
                : new Row(Strings.CheckTimer, '+', Strings.CheckTimerOk(ms)),
            status == null ? new Row(Strings.CheckVersion, '?', Strings.CheckSkipped)
                : same ? new Row(Strings.CheckVersion, '+', Strings.CheckVersionOk(Program.Version))
                : new Row(Strings.CheckVersion, '-', Strings.CheckVersionFix),
            !known ? new Row(Strings.CheckScreens, '?', Strings.CheckSkipped)
                : status[12] == "1" ? new Row(Strings.CheckScreens, '!', Strings.CheckScreensOne)
                : new Row(Strings.CheckScreens, '+', Strings.CheckScreensOk(status[12])),
            !known ? new Row(Strings.CheckShow, '?', Strings.CheckSkipped)
                : status[13] == "1" ? new Row(Strings.CheckShow, '+', Strings.CheckShowOk)
                : new Row(Strings.CheckShow, '!', Strings.CheckShowFix),
            !known ? new Row(Strings.CheckPower, '?', Strings.CheckSkipped)
                : status[14] == "Online" ? new Row(Strings.CheckPower, '+', Strings.CheckPowerOk)
                : status[14] == "Offline" ? new Row(Strings.CheckPower, '-', Strings.CheckPowerFix)
                : new Row(Strings.CheckPower, '?', Strings.CheckPowerUnknown)
        };
    }

    // The marks alone, for the self-test.
    public static string Marks(string folderError, string[] status, long ms)
    {
        string marks = "";
        foreach (Row row in Rows(folderError, status, ms)) marks += row.Mark;
        return marks;
    }

    private void ShowRows(Row[] rows)
    {
        _table.SuspendLayout();
        while (_table.Controls.Count > 0) _table.Controls[0].Dispose();
        foreach (Row row in rows)
        {
            Label mark = new Label();
            mark.Text = row.Mark == '+' ? "\u2713" : row.Mark == '-' ? "\u2717" : row.Mark == '!' ? "!" : "\u2013";
            mark.ForeColor = row.Mark == '+' ? Color.Green : row.Mark == '-' ? Color.Firebrick : row.Mark == '!' ? Color.FromArgb(176, 96, 0) : SystemColors.GrayText;
            mark.Font = new Font("Segoe UI Symbol", 14f, FontStyle.Bold);
            mark.AutoSize = true;
            _table.Controls.Add(mark);

            FlowLayoutPanel cell = new FlowLayoutPanel();
            cell.FlowDirection = FlowDirection.TopDown;
            cell.WrapContents = false;
            cell.AutoSize = true;
            cell.Margin = new Padding(0, 4, 0, 6);
            AddText(cell, row.Title, true);
            if (row.Text.Length > 0) AddText(cell, row.Text, false);
            _table.Controls.Add(cell);
        }
        Label help = new Label();
        help.Text = Strings.CheckDemoHelp;
        help.AutoSize = true;
        help.MaximumSize = new Size(_table.ClientSize.Width - 50, 0);
        help.Margin = new Padding(3, 10, 3, 3);
        _table.Controls.Add(help);
        _table.SetColumnSpan(help, 2);
        _table.ResumeLayout();
    }

    private void AddText(FlowLayoutPanel cell, string text, bool bold)
    {
        Label label = new Label();
        label.Text = text;
        label.AutoSize = true;
        label.MaximumSize = new Size(_table.ClientSize.Width - 100, 0);
        if (bold) label.Font = new Font(Font, FontStyle.Bold);
        cell.Controls.Add(label);
    }
}
