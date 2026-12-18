using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

// Advanced settings. Changes show in the preview at once and reach the timer on screen only with Apply.
public class SettingsForm : Form
{
    private readonly Settings _settings;
    private readonly List<Action> _loaders = new List<Action>(); // refill each field from _settings
    private readonly PreviewPanel _preview = new PreviewPanel();
    private readonly ComboBox _previewLevel = new ComboBox();
    private readonly Stopwatch _sinceLevel = Stopwatch.StartNew();
    private readonly Timer _animation = new Timer();
    private bool _loading;

    private class PreviewPanel : Panel
    {
        public PreviewPanel() { DoubleBuffered = true; ResizeRedraw = true; }
    }

    public SettingsForm(Settings settings)
    {
        _settings = settings;
        Text = Strings.AdvancedSettings;
        Icon = Program.LoadIcon();
        Font = new Font("Segoe UI", 10f);
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(900, 540);
        MinimumSize = new Size(780, 460);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        RightToLeft = Strings.Rtl;
        RightToLeftLayout = Strings.Persian;

        TableLayoutPanel layout = new TableLayoutPanel();
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(10);
        // Tabs first in reading order, preview beside them: keeps the dialog short enough for small screens.
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        Controls.Add(layout);

        TableLayoutPanel side = new TableLayoutPanel();
        side.Dock = DockStyle.Fill;
        side.Margin = new Padding(10, 0, 0, 0);
        side.ColumnCount = 1;
        side.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        side.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        side.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _preview.Dock = DockStyle.Fill;
        _preview.Paint += delegate(object sender, PaintEventArgs e) { DrawPreview(e.Graphics); };
        side.Controls.Add(_preview);

        FlowLayoutPanel levelRow = new FlowLayoutPanel();
        levelRow.Dock = DockStyle.Fill;
        Label levelLabel = new Label();
        levelLabel.Text = Strings.PreviewOf;
        levelLabel.AutoSize = true;
        levelLabel.Margin = new Padding(3, 8, 3, 3);
        levelRow.Controls.Add(levelLabel);
        _previewLevel.DropDownStyle = ComboBoxStyle.DropDownList;
        _previewLevel.Width = 220;
        _previewLevel.Items.Add(Strings.LevelNormal);
        for (int i = 1; i <= Settings.StageCount; i++) _previewLevel.Items.Add(Strings.Warning(i));
        _previewLevel.Items.Add(Strings.LevelOvertime);
        _previewLevel.SelectedIndex = 0;
        _previewLevel.SelectedIndexChanged += delegate { _sinceLevel.Restart(); _preview.Invalidate(); };
        levelRow.Controls.Add(_previewLevel);
        side.Controls.Add(levelRow);

        TabControl tabs = new TabControl();
        tabs.Dock = DockStyle.Fill;
        tabs.RightToLeftLayout = Strings.Persian;
        tabs.TabPages.Add(AppearancePage());
        tabs.TabPages.Add(StagesPage());
        tabs.TabPages.Add(HotKeysPage());
        layout.Controls.Add(tabs, 0, 0);
        layout.Controls.Add(side, 1, 0);

        FlowLayoutPanel buttons = new FlowLayoutPanel();
        buttons.Dock = DockStyle.Fill;
        buttons.Padding = new Padding(0, 8, 0, 0);
        Button apply = AddButton(buttons, Strings.Apply);
        apply.Font = new Font(Font, FontStyle.Bold);
        apply.Click += delegate { Apply(); };
        Button reset = AddButton(buttons, Strings.ResetDefaults);
        reset.Click += delegate { _settings.ResetToDefaults(); LoadFields(); };
        Button close = AddButton(buttons, Strings.Close);
        close.DialogResult = DialogResult.Cancel;
        CancelButton = close;
        layout.Controls.Add(buttons, 0, 1);
        layout.SetColumnSpan(buttons, 2);

        _animation.Interval = 40;
        _animation.Tick += delegate { _preview.Invalidate(); };
        _animation.Start();
        LoadFields();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // CenterParent can push a wide dialog past the screen edge; keep it inside the space above the taskbar.
        Rectangle work = Screen.FromControl(this).WorkingArea;
        int width = Math.Min(Width, work.Width), height = Math.Min(Height, work.Height);
        MinimumSize = new Size(Math.Min(MinimumSize.Width, width), Math.Min(MinimumSize.Height, height));
        SetBounds(Math.Max(work.Left, Math.Min(Left, work.Right - width)), Math.Max(work.Top, Math.Min(Top, work.Bottom - height)), width, height);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _animation.Stop();
        base.OnFormClosed(e);
    }

    private static Button AddButton(FlowLayoutPanel panel, string text)
    {
        Button button = new Button();
        button.Text = text;
        button.AutoSize = true;
        button.MinimumSize = new Size(110, 36);
        panel.Controls.Add(button);
        return button;
    }

    private void LoadFields()
    {
        _loading = true;
        foreach (Action load in _loaders) load();
        _loading = false;
        _preview.Invalidate();
    }

    private void Changed() { if (!_loading) _preview.Invalidate(); }

    private void Apply()
    {
        // Two actions on one key would leave one of them dead.
        HashSet<string> keys = new HashSet<string>();
        foreach (string action in Settings.HotKeyActions)
        {
            string key = Settings.FormatHotKey(_settings.HotKey(action));
            if (key.Length > 0 && !keys.Add(key))
            {
                Warn(Strings.DuplicateHotKey + key);
                return;
            }
        }
        try { _settings.Save(); }
        catch (Exception ex)
        {
            if (!(ex is IOException || ex is UnauthorizedAccessException)) throw;
            Warn(Strings.SaveSettingsFailed + ex.Message);
        }
    }

    private void Warn(string text)
    {
        MessageBox.Show(this, text, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1,
            Strings.Persian ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : 0);
    }

    // ----- Preview -----

    private void DrawPreview(Graphics g)
    {
        // The top right corner of a slide three times the preview's height, so the box is big enough to judge.
        Rectangle area = _preview.ClientRectangle;
        int height = area.Height * 3;
        int width = height * 16 / 9;
        Rectangle slide = new Rectangle(area.Right - width, area.Top, width, height);
        using (Brush back = new System.Drawing.Drawing2D.LinearGradientBrush(slide, Color.FromArgb(240, 244, 250), Color.FromArgb(200, 212, 230), 90f))
            g.FillRectangle(back, area);
        using (Brush line = new SolidBrush(Color.FromArgb(150, 160, 180)))
        {
            g.FillRectangle(line, area.Left + area.Width / 12, area.Top + area.Height * 2 / 5, area.Width * 5 / 10, area.Height / 9);
            g.FillRectangle(line, area.Left + area.Width / 12, area.Top + area.Height * 2 / 3, area.Width * 4 / 10, area.Height / 14);
        }
        g.DrawRectangle(SystemPens.ControlDark, area.Left, area.Top, area.Width - 1, area.Height - 1);

        int level = _previewLevel.SelectedIndex < 0 ? 0 : _previewLevel.SelectedIndex;
        Stage stage = _settings.GetStage(level);
        long inLevel = _sinceLevel.ElapsedMilliseconds;
        long remaining = level == 0 ? 754000 : level == TimerView.Overtime ? -inLevel - 1000 : Math.Max(1000, stage.ThresholdMs(600000) - inLevel);
        float alpha = level == 0 ? 1f : TimerView.PulseAlpha(stage, inLevel);
        Rectangle box = TimerView.Place(slide, _settings, 0);
        g.SetClip(area);
        TimerView.Draw(g, box, _settings, stage, TimerView.FormatTime(remaining, _settings.Format), _settings.Opacity * alpha);
        g.ResetClip();
    }

    // ----- Pages and fields -----

    private static TabPage Page(string title, out TableLayoutPanel table)
    {
        TabPage page = new TabPage(title);
        page.AutoScroll = true;
        page.Padding = new Padding(8);
        table = new TableLayoutPanel();
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        table.Dock = DockStyle.Top;
        table.AutoSize = true;
        page.Controls.Add(table);
        return page;
    }

    private static void AddRow(TableLayoutPanel table, string label, Control control)
    {
        Label text = new Label();
        text.Text = label;
        text.AutoSize = true;
        text.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        text.Margin = new Padding(3, 6, 3, 6);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(3, 4, 3, 4);
        table.Controls.Add(text);
        table.Controls.Add(control);
    }

    private static void AddHeading(TableLayoutPanel table, string text)
    {
        Label heading = new Label();
        heading.Text = text;
        heading.AutoSize = true;
        heading.Font = new Font(table.Font, FontStyle.Bold);
        heading.Margin = new Padding(3, 14, 3, 4);
        table.Controls.Add(heading);
        table.SetColumnSpan(heading, 2);
    }

    private void AddNumber(TableLayoutPanel table, string label, string key, float min, float max, int decimals)
    {
        PaddedBox box = PaddedBox.Number((decimal)min, (decimal)max, (decimal)min, decimals);
        box.Height = 32;
        NumericUpDown number = box.NumberBox;
        _loaders.Add(delegate { number.Value = (decimal)_settings.Number(key, min, max); });
        number.ValueChanged += delegate { if (!_loading) { _settings.Set(key, (float)number.Value); Changed(); } };
        AddRow(table, label, box);
    }

    private void AddChoice(TableLayoutPanel table, string label, string key, string[] values, string[] texts)
    {
        ComboBox combo = new ComboBox();
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.Items.AddRange(texts);
        _loaders.Add(delegate { combo.SelectedIndex = Math.Max(0, Array.IndexOf(values, _settings.Get(key))); });
        combo.SelectedIndexChanged += delegate { if (!_loading) { _settings.Set(key, values[combo.SelectedIndex]); Changed(); } };
        AddRow(table, label, combo);
    }

    private void AddCheck(TableLayoutPanel table, string label, string key)
    {
        CheckBox check = new CheckBox();
        check.AutoSize = true;
        _loaders.Add(delegate { check.Checked = _settings.Flag(key); });
        check.CheckedChanged += delegate { if (!_loading) { _settings.Set(key, check.Checked); Changed(); } };
        AddRow(table, label, check);
    }

    private void AddColor(TableLayoutPanel table, string label, string key)
    {
        Button button = new Button();
        button.Height = 32;
        button.FlatStyle = FlatStyle.Flat;
        button.AccessibleName = label;
        _loaders.Add(delegate { button.BackColor = _settings.Color(key); });
        button.Click += delegate
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = _settings.Color(key);
                dialog.FullOpen = true;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                _settings.Set(key, dialog.Color);
                button.BackColor = _settings.Color(key);
                Changed();
            }
        };
        AddRow(table, label, button);
    }

    private void AddFont(TableLayoutPanel table, string label, string key)
    {
        ComboBox combo = new ComboBox();
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        foreach (FontFamily family in FontFamily.Families) combo.Items.Add(family.Name);
        _loaders.Add(delegate
        {
            int index = combo.Items.IndexOf(_settings.Get(key));
            combo.SelectedIndex = index >= 0 ? index : combo.Items.IndexOf("Segoe UI");
        });
        combo.SelectedIndexChanged += delegate { if (!_loading) { _settings.Set(key, (string)combo.SelectedItem); Changed(); } };
        AddRow(table, label, combo);
    }

    private void AddHotKey(TableLayoutPanel table, string label, string key)
    {
        TextBox box = new TextBox();
        box.ShortcutsEnabled = false;
        box.TextAlign = HorizontalAlignment.Center;
        box.RightToLeft = RightToLeft.No;
        _loaders.Add(delegate { box.Text = Settings.FormatHotKey(Settings.ParseHotKey(_settings.Get(key))); });
        box.KeyDown += delegate(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete) box.Text = ""; // no key for this action
            else
            {
                Keys keys = Settings.ParseHotKey(Settings.FormatHotKey(e.KeyData));
                if (keys == Keys.None) return; // a key alone, or without Ctrl or Alt
                box.Text = Settings.FormatHotKey(keys);
            }
            _settings.Set(key, box.Text);
        };
        AddRow(table, label, box);
    }

    private TabPage AppearancePage()
    {
        TableLayoutPanel t;
        TabPage page = Page(Strings.TabAppearance, out t);
        AddHeading(t, Strings.HeadingBox);
        AddNumber(t, Strings.BoxSize, "size", 2, 40, 1);
        AddNumber(t, Strings.BoxRatio, "ratio", 1, 6, 1);
        AddNumber(t, Strings.MarginX, "margin_x", 0, 500, 0);
        AddNumber(t, Strings.MarginY, "margin_y", 0, 500, 0);
        AddNumber(t, Strings.Radius, "radius", 0, 50, 0);
        AddNumber(t, Strings.BorderWidth, "border", 0, 20, 0);
        AddColor(t, Strings.BorderColor, "border_color");
        AddNumber(t, Strings.OpacityLabel, "opacity", 20, 100, 0);
        AddHeading(t, Strings.HeadingText);
        AddFont(t, Strings.FontLabel, "font");
        AddCheck(t, Strings.Bold, "bold");
        AddNumber(t, Strings.TextSize, "text", 20, 95, 0);
        AddChoice(t, Strings.FormatLabel, "format", new[] { "mmss", "hmmss", "m" }, Strings.Formats);
        AddHeading(t, Strings.HeadingScreen);
        List<string> values = new List<string> { "auto", "primary" };
        List<string> texts = new List<string> { Strings.MonitorAuto, Strings.MonitorPrimary };
        // Numbered as Windows numbers the presentation computer's monitors, which this computer cannot see.
        for (int i = 1; i <= 3; i++)
        {
            values.Add(i.ToString());
            texts.Add(Strings.MonitorNumber(i));
        }
        AddChoice(t, Strings.MonitorLabel, "monitor", values.ToArray(), texts.ToArray());
        AddHeading(t, Strings.LevelNormal);
        AddColor(t, Strings.TextColor, "normal_fg");
        AddColor(t, Strings.BackColorLabel, "normal_bg");
        return page;
    }

    private void AddPulse(TableLayoutPanel t, string name)
    {
        AddColor(t, Strings.TextColor, name + "_fg");
        AddColor(t, Strings.BackColorLabel, name + "_bg");
        AddChoice(t, Strings.PulseLabel, name + "_pulse", new[] { "none", "blink", "fade" }, Strings.Pulses);
        AddNumber(t, Strings.PulseSpeed, name + "_speed", 0.2f, 3f, 1);
        AddNumber(t, Strings.PulseFor, name + "_for", 0, 3600, 0);
    }

    private TabPage StagesPage()
    {
        TableLayoutPanel t;
        TabPage page = Page(Strings.TabStages, out t);
        for (int i = 1; i <= Settings.StageCount; i++)
        {
            string name = "stage" + i;
            AddHeading(t, Strings.Warning(i));
            AddCheck(t, Strings.StageOn, name + "_on");
            AddNumber(t, Strings.StageAt, name + "_at", 0.1f, 180, 1);
            AddChoice(t, Strings.StageUnit, name + "_unit", new[] { "min", "percent" }, Strings.Units);
            AddPulse(t, name);
        }
        AddHeading(t, Strings.LevelOvertime);
        AddPulse(t, "overtime");
        return page;
    }

    private TabPage HotKeysPage()
    {
        TableLayoutPanel t;
        TabPage page = Page(Strings.TabHotKeys, out t);
        Label help = new Label();
        help.Text = Strings.HotKeyHelp;
        help.AutoSize = true;
        help.MaximumSize = new Size(480, 0);
        help.Margin = new Padding(3, 6, 3, 10);
        t.Controls.Add(help);
        t.SetColumnSpan(help, 2);
        for (int i = 0; i < Settings.HotKeyActions.Length; i++)
            AddHotKey(t, Strings.HotKeyNames[i], "key_" + Settings.HotKeyActions[i]);
        return page;
    }
}
