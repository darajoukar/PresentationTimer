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

    private readonly TextBox _webKey = new TextBox();
    private readonly Label _webState = new Label();
    private readonly Label _webTitle = new Label();
    private readonly ComboBox _webUrls = new ComboBox();
    private readonly PreviewPanel _webQr = new PreviewPanel();
    private readonly Button _webCopy = new Button();
    private readonly Timer _webCheck = new Timer();
    private string _webReport;
    private string _webShown = "";
    private bool _webReading;
    private readonly Action<string> _send;
    private readonly FlowLayoutPanel _firewall = new FlowLayoutPanel();
    private readonly Label _firewallText = new Label();
    private readonly Button _firewallAllow = new Button();

    private readonly TextBox _webUrl = new TextBox();
    private readonly Label _webHint = new Label();

    private class WebAddress
    {
        public readonly string Url, Label;
        public WebAddress(string url, string label) { Url = url; Label = label; }
        public override string ToString() { return Label; }
    }

    private class PreviewPanel : Panel
    {
        public PreviewPanel() { DoubleBuffered = true; ResizeRedraw = true; }
    }

    // send: passes a command to the timer, like the control window's buttons.
    public SettingsForm(Settings settings, Action<string> send)
    {
        _send = send;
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
        _previewLevel.Items.AddRange(SettingsSchema.LevelNames());
        _previewLevel.SelectedIndex = 0;
        _previewLevel.SelectedIndexChanged += delegate { _sinceLevel.Restart(); _preview.Invalidate(); };
        levelRow.Controls.Add(_previewLevel);
        side.Controls.Add(levelRow);

        TabControl tabs = new TabControl();
        tabs.Dock = DockStyle.Fill;
        tabs.RightToLeftLayout = Strings.Persian;
        foreach (SettingsPage page in SettingsSchema.Pages()) tabs.TabPages.Add(BuildPage(page));
        tabs.TabPages.Add(WebTab());
        layout.Controls.Add(tabs, 0, 0);
        Panel right = new Panel(); // the preview, or the address and QR code on the browser tab
        right.Dock = DockStyle.Fill;
        right.Margin = side.Margin;
        side.Margin = Padding.Empty;
        TableLayoutPanel webSide = WebSide();
        right.Controls.Add(side);
        right.Controls.Add(webSide);
        tabs.SelectedIndexChanged += delegate
        {
            bool web = tabs.SelectedIndex == tabs.TabCount - 1;
            side.Visible = !web;
            webSide.Visible = web;
        };
        layout.Controls.Add(right, 1, 0);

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
        _webCheck.Stop();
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
        string duplicate = _settings.DuplicateHotKey();
        if (duplicate != null)
        {
            Warn(Strings.DuplicateHotKey + duplicate);
            return;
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
        TimerView.DrawPreview(g, _preview.ClientRectangle, _settings, Math.Max(0, _previewLevel.SelectedIndex), _sinceLevel.ElapsedMilliseconds);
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

    private TabPage BuildPage(SettingsPage spec)
    {
        TableLayoutPanel t;
        TabPage page = Page(spec.Title, out t);
        foreach (Field field in spec.Fields)
        {
            switch (field.Kind)
            {
                case "heading": AddHeading(t, field.Label); break;
                case "help": AddHelp(t, field.Label); break;
                case "number": AddNumber(t, field.Label, field.Key, field.Min, field.Max, field.Decimals); break;
                case "choice": AddChoice(t, field.Label, field.Key, field.Values, field.Texts); break;
                case "check": AddCheck(t, field.Label, field.Key); break;
                case "color": AddColor(t, field.Label, field.Key); break;
                case "font": AddFont(t, field.Label, field.Key); break;
                case "hotkey": AddHotKey(t, field.Label, field.Key); break;
            }
        }
        return page;
    }

    private static void AddHelp(TableLayoutPanel table, string text)
    {
        Label help = new Label();
        help.Text = text;
        help.AutoSize = true;
        help.MaximumSize = new Size(480, 0);
        help.Margin = new Padding(3, 6, 3, 10);
        table.Controls.Add(help);
        table.SetColumnSpan(help, 2);
    }

    // ----- Browser control -----

    private TabPage WebTab()
    {
        TableLayoutPanel t;
        TabPage page = Page(Strings.TabWeb, out t);
        AddHelp(t, Strings.WebHelp);

        CheckBox on = new CheckBox();
        on.AutoSize = true;
        _loaders.Add(delegate { on.Checked = _settings.Flag("web"); });
        on.CheckedChanged += delegate
        {
            if (_loading) return;
            _settings.Set("web", on.Checked);
            if (on.Checked && _settings.Get("web_key").Length == 0) _settings.Set("web_key", Settings.NewWebKey());
            ShowWebKey();
        };
        AddRow(t, Strings.WebOn, on);
        AddNumber(t, Strings.WebPortLabel, "web_port", 1024, 65535, 0);

        TableLayoutPanel keyRow = new TableLayoutPanel();
        keyRow.ColumnCount = 2;
        keyRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        keyRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        keyRow.Height = 38;
        _webKey.ReadOnly = true;
        _webKey.RightToLeft = RightToLeft.No;
        _webKey.AccessibleName = Strings.WebKeyLabel;
        _webKey.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _loaders.Add(ShowWebKey);
        Button newKey = new Button();
        newKey.Text = Strings.WebNewKey;
        newKey.AutoSize = true;
        newKey.Click += delegate { _settings.Set("web_key", Settings.NewWebKey()); ShowWebKey(); };
        keyRow.Controls.Add(_webKey);
        keyRow.Controls.Add(newKey);
        AddRow(t, Strings.WebKeyLabel, keyRow);

        _webState.AutoSize = true;
        _webState.MaximumSize = new Size(480, 0);
        _webState.Margin = new Padding(3, 14, 3, 4);
        _webState.Font = new Font(Font, FontStyle.Bold);
        t.Controls.Add(_webState);
        t.SetColumnSpan(_webState, 2);

        _firewall.FlowDirection = FlowDirection.TopDown;
        _firewall.WrapContents = false;
        _firewall.AutoSize = true;
        _firewall.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _firewall.Margin = new Padding(3, 12, 3, 4);
        _firewall.Padding = new Padding(10);
        _firewall.ForeColor = Color.Black;
        _firewallText.AutoSize = true;
        _firewallText.MaximumSize = new Size(460, 0);
        _firewallText.Margin = new Padding(3);
        _firewall.Controls.Add(_firewallText);
        _firewallAllow.Text = Strings.FirewallAllow;
        _firewallAllow.AutoSize = true;
        _firewallAllow.MinimumSize = new Size(110, 38);
        _firewallAllow.Margin = new Padding(3, 8, 3, 3);
        _firewallAllow.BackColor = SystemColors.Control;
        _firewallAllow.UseVisualStyleBackColor = true;
        _firewallAllow.Font = new Font(Font, FontStyle.Bold);
        _firewallAllow.Click += delegate { _send("firewall"); };
        _firewall.Controls.Add(_firewallAllow);
        t.Controls.Add(_firewall);
        t.SetColumnSpan(_firewall, 2);

        _webCheck.Interval = 1000;
        _webCheck.Tick += delegate { CheckWeb(); };
        _webCheck.Start();
        ShowWeb(null);
        return page;
    }

    private TableLayoutPanel WebSide()
    {
        TableLayoutPanel panel = new TableLayoutPanel();
        panel.Dock = DockStyle.Fill;
        panel.Visible = false;
        panel.ColumnCount = 1;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // the QR code takes what the rest leaves
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _webTitle.AutoSize = true;
        _webTitle.Font = new Font(Font, FontStyle.Bold);
        _webTitle.Margin = new Padding(3, 3, 3, 3);
        panel.Controls.Add(_webTitle, 0, 0);
        _webHint.AutoSize = true;
        _webHint.MaximumSize = new Size(300, 0);
        _webHint.Margin = new Padding(3, 0, 3, 3);
        panel.Controls.Add(_webHint, 0, 1);
        _webQr.Dock = DockStyle.Fill;
        _webQr.AccessibleName = Strings.WebAddress;
        _webQr.Paint += delegate(object sender, PaintEventArgs e) { DrawQr(e.Graphics); };
        panel.Controls.Add(_webQr, 0, 3);
        _webUrls.DropDownStyle = ComboBoxStyle.DropDownList;
        _webUrls.RightToLeft = RightToLeft.No;
        _webUrls.AccessibleName = Strings.WebAddress;
        _webUrls.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _webUrls.SelectedIndexChanged += delegate { ShowAddress(); };
        panel.Controls.Add(_webUrls, 0, 2);
        _webUrl.ReadOnly = true;
        _webUrl.RightToLeft = RightToLeft.No;
        _webUrl.AccessibleName = Strings.WebAddress;
        _webUrl.Font = new Font("Segoe UI", 8.5f);
        _webUrl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        panel.Controls.Add(_webUrl, 0, 4);
        _webCopy.Text = Strings.WebCopy;
        _webCopy.AutoSize = true;
        _webCopy.MinimumSize = new Size(110, 34);
        _webCopy.Click += delegate { if (_webUrl.TextLength > 0) Clipboard.SetText(_webUrl.Text); };
        panel.Controls.Add(_webCopy, 0, 5);
        return panel;
    }

    private void ShowAddress()
    {
        WebAddress address = _webUrls.SelectedItem as WebAddress;
        _webUrl.Text = address == null ? "" : address.Url;
        _webTitle.Text = Strings.WebAddressOf(_webUrls.SelectedIndex + 1, _webUrls.Items.Count);
        _webQr.Invalidate();
    }

    private void ShowWebKey() { _webKey.Text = _settings.Get("web_key"); ShowWeb(_webReport); }

    // Reads what the timer reports in web.txt, off the UI thread: the network folder may hang.
    private void CheckWeb()
    {
        if (_webReading) return;
        _webReading = true;
        System.Threading.ThreadPool.QueueUserWorkItem(delegate
        {
            string report = null;
            try { report = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "remote", "web.txt")); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            try { BeginInvoke(new Action(delegate { _webReading = false; _webReport = report; ShowWeb(report); })); }
            catch (InvalidOperationException) { } // the dialog was closed
        });
    }

    private void ShowWeb(string report)
    {
        string[] parts = (report ?? "").Split('|');
        string wanted = _settings.WebOn ? _settings.WebPort + "|" + _settings.Get("web_key") : "";
        string live = parts[0] == "on" && parts.Length == 5 ? parts[1] + "|" + parts[2] : "";
        List<WebAddress> urls = new List<WebAddress>();
        string state;
        if (parts[0] == "error" && parts.Length >= 3 && _settings.WebOn && parts[1] == _settings.WebPort.ToString()) state = Strings.WebFailed(_settings.WebPort) + parts[2];
        else if (wanted != live && report != null) state = Strings.WebPressApply;
        else if (wanted.Length == 0) state = Strings.WebOff;
        else if (report == null) state = Strings.WebWaiting;
        else
        {
            foreach (string address in parts[3].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) 
            {
                string[] pair = address.Split('='); // address, network adapter
                urls.Add(new WebAddress("http://" + pair[0] + ":" + parts[1] + "/?k=" + parts[2], (pair.Length > 1 ? pair[1] + "  \u2013  " : "") + pair[0]));
            }
            state = urls.Count == 0 ? Strings.WebNoNetwork : "";
        }
        ShowFirewall(urls.Count > 0 ? parts[4] : "");
        _webState.Text = state;
        _webState.Visible = state.Length > 0;
        _webTitle.Visible = _webUrls.Visible = _webQr.Visible = _webUrl.Visible = _webCopy.Visible = urls.Count > 0;
        _webHint.Visible = urls.Count > 1;
        _webHint.Text = Strings.WebManyAddresses(urls.Count);
        string shown = "";
        foreach (WebAddress address in urls) shown += address.Url + " " + address.Label + "\n";
        if (shown == _webShown) return;
        _webShown = shown;
        // A network that comes or goes must not move the QR code away from the chosen address.
        string chosen = _webUrl.Text;
        _webUrls.Items.Clear();
        _webUrls.Items.AddRange(urls.ToArray());
        if (urls.Count > 0) _webUrls.SelectedIndex = Math.Max(0, urls.FindIndex(delegate(WebAddress address) { return address.Url == chosen; }));
        ShowAddress();
    }

    private void ShowFirewall(string state)
    {
        bool blocked = state == "blocked", asking = state == "asking";
        _firewall.Visible = blocked || asking || state == "allowed";
        _firewallAllow.Visible = blocked;
        _firewallText.Font = blocked || asking ? _webState.Font : Font;
        _firewallText.Text = blocked ? Strings.FirewallBlocked : asking ? Strings.FirewallAsking : Strings.FirewallAllowed;
        _firewall.BackColor = blocked ? Color.FromArgb(255, 205, 200) : asking ? Color.FromArgb(255, 236, 170) : Color.FromArgb(214, 240, 214);
    }

    private void DrawQr(Graphics g)
    {
        g.Clear(Color.White);
        bool[,] modules = _webUrl.TextLength == 0 ? null : QrCode.Encode(_webUrl.Text);
        if (modules == null) return;
        int size = modules.GetLength(0);
        int scale = Math.Min(_webQr.Width, _webQr.Height) / (size + 8); // 4 light modules around it, as scanners expect
        int left = (_webQr.Width - size * scale) / 2, top = (_webQr.Height - size * scale) / 2;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                if (modules[y, x]) g.FillRectangle(Brushes.Black, left + x * scale, top + y * scale, scale, scale);
    }
}
