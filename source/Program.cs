using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Slide Timer")]
[assembly: AssemblyProduct("Slide Timer")]
[assembly: AssemblyCompany("Dara Joukar")]
[assembly: AssemblyCopyright("Dara Joukar")]
[assembly: AssemblyVersion("2.3.0.0")]

// Usage: SlideTimer.exe [timer [minutes] | control | test]; with no arguments it asks.
public static class Program
{
    public const string RepositoryUrl = "https://github.com/darajoukar/PresentationTimer";

    public static string Version { get { return typeof(Program).Assembly.GetName().Version.ToString(3); } }

    [STAThread]
    public static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        string mode = args.Length > 0 ? args[0] : AskMode();
        string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "remote");
        switch (mode)
        {
            case "timer":
                SlideTimer.Start(args.Length > 1 ? double.Parse(args[1], CultureInfo.InvariantCulture) : 10, folder);
                return 0;
            case "control":
                Application.Run(new SlideControl(folder));
                return 0;
            case "test":
                return SelfTest() ? 0 : 1;
            default:
                return 0;
        }
    }

    // Saves the other language and starts this program again with the same arguments.
    public static void SwitchLanguage(IWin32Window owner)
    {
        try
        {
            Settings settings = Settings.Load();
            settings.Set("language", Strings.Persian ? "en" : "fa");
            settings.Save();
        }
        catch (Exception ex)
        {
            if (!(ex is IOException || ex is UnauthorizedAccessException)) throw;
            MessageBox.Show(owner, Strings.SaveFailed + ex.Message, Strings.AppName);
            return;
        }
        Application.Restart();
    }

    public static Icon LoadIcon()
    {
        using (Stream stream = typeof(Program).Assembly.GetManifestResourceStream("timer.ico")) return new Icon(stream);
    }

    public static Image LoadImage(string name)
    {
        // Image.FromStream needs its stream open for the image's lifetime, so copy it to a bitmap.
        using (Stream stream = typeof(Program).Assembly.GetManifestResourceStream(name))
        using (Image image = Image.FromStream(stream)) return new Bitmap(image);
    }

    private static string AskMode()
    {
        string mode = "";
        using (Form form = new Form())
        {
            form.Text = Strings.AppName;
            form.Icon = LoadIcon();
            form.Font = new Font("Segoe UI", 12f);
            form.AutoScaleDimensions = new SizeF(96f, 96f);
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.ClientSize = new Size(340, 225);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = form.MinimizeBox = false;
            form.StartPosition = FormStartPosition.CenterScreen;
            string[] texts = { Strings.ChooseTimer, Strings.ChooseControl };
            string[] modes = { "timer", "control" };
            for (int i = 0; i < 2; i++)
            {
                string choice = modes[i];
                Button button = new Button();
                button.Text = texts[i];
                button.RightToLeft = Strings.Rtl;
                button.SetBounds(15, 15 + i * 85, 310, 75);
                button.Click += delegate { mode = choice; form.Close(); };
                form.Controls.Add(button);
            }
            LinkLabel language = new LinkLabel();
            language.Text = Strings.OtherLanguage;
            language.Font = new Font("Segoe UI", 10f);
            language.TextAlign = ContentAlignment.MiddleCenter;
            language.SetBounds(15, 190, 310, 28);
            language.LinkClicked += delegate { SwitchLanguage(form); };
            form.Controls.Add(language);
            Application.Run(form);
        }
        return mode;
    }

    private static bool SelfTest()
    {
        Settings d = Settings.Parse(new string[0]);
        Settings stages = Settings.Parse(new[] { "stage2_on=1", "stage2_at=5", "stage3_on=1", "stage3_at=20", "stage3_unit=percent" });
        Settings bad = Settings.Parse(new[] { "size=abc", "opacity=500", "normal_bg=red", "format=xx", "stage1_speed=10" });
        Settings language = Settings.Parse(new[] { "language=en", "size=9" });
        language.ResetToDefaults();
        Settings keys = Settings.Parse(new[] { "key_start=Ctrl+Alt+R", "web=1", "web_key=abcdefghijkmnpqrst2" });
        Settings noKey = new Settings();
        noKey.Set("key_start", "");
        HttpCall call = HttpCall.Parse("POST /preview?level=2&k=a%20b HTTP/1.1\r\nHost: x\r\ncontent-length: 12");
        bool[,] qr = QrCode.Encode("http://192.168.1.20:8080/?k=abcdefghijkmnpqrst2");
        int qrHash = 0; // of a code checked with a real QR reader
        foreach (bool dark in qr) qrHash = unchecked(qrHash * 31 + (dark ? 1 : 0));
        Rectangle screen = new Rectangle(100, 0, 1920, 1080);
        Settings bar = Settings.Parse(new[] { "display=bar", "bar_edge=left", "bar_size=2", "bar_length=50" });
        Settings badBar = Settings.Parse(new[] { "display=x", "bar_edge=x", "bar_size=9" });
        int filled = TimerView.BarFill(new Rectangle(0, 0, 200, 10), d, 0.25).Width;
        Settings dim = Settings.Parse(new[] { "dim_on=1", "dim=25", "opacity=85" });
        string[] good = { "1", "ready", "10:00", "0", "10", "0", "1", SlideTimer.ProtocolVersion, "down", "0", "", Version, "2", "1", "Online", "7" };
        string[] old = { "1", "ready", "10:00", "0", "10", "0", "1", "2", "down" };
        string[] other = { "1", "ready", "10:00", "0", "10", "0", "1", SlideTimer.ProtocolVersion, "down", "0", "", "9.9.9", "1", "0", "Offline", "7" };
        string app = @"v2.33|Action=Allow|Active=TRUE|Dir=In|Protocol=6|Profile=Private|App=C:\t.exe|Name=x|";
        Settings blink = Settings.Parse(new[] { "stage1_pulse=blink", "stage1_for=1" });
        return TimerView.FormatTime(900000, "mmss") == "15:00"
            && TimerView.FormatTime(599001, "mmss") == "10:00"
            && TimerView.FormatTime(599000, "mmss") == "09:59"
            && TimerView.FormatTime(1, "mmss") == "00:01"
            && TimerView.FormatTime(0, "mmss") == "00:00"
            && TimerView.FormatTime(-999, "mmss") == "00:00"
            && TimerView.FormatTime(-1000, "mmss") == "-00:01"
            && TimerView.FormatTime(-61000, "mmss") == "-01:01"
            && TimerView.FormatTime(3661000, "hmmss") == "1:01:01"
            && TimerView.FormatTime(-1000, "hmmss") == "-0:00:01"
            && TimerView.FormatTime(900000, "m") == "15"
            && TimerView.FormatTime(60001, "m") == "2"
            && TimerView.FormatTime(59000, "m") == "00:59"
            && TimerView.FormatTime(-120000, "m") == "-2"
            && TimerView.Level(d, 60001, 600000) == 0
            && TimerView.Level(d, 60000, 600000) == 1
            && TimerView.Level(d, 1, 600000) == 1
            && TimerView.Level(d, 0, 600000) == TimerView.Overtime
            && TimerView.Level(stages, 400000, 600000) == 0
            && TimerView.Level(stages, 200000, 600000) == 2
            && TimerView.Level(stages, 100000, 600000) == 3
            && TimerView.Level(stages, 50000, 600000) == 1
            && TimerView.TimeInLevel(stages, 2, 200000, 600000) == 100000
            && TimerView.Place(new Rectangle(0, 0, 1920, 1080), d, 0) == new Rectangle(1715, 18, 187, 75)
            && TimerView.Place(new Rectangle(0, 0, 1920, 1080), d, 2) == new Rectangle(18, 987, 187, 75)
            && TimerView.PulseAlpha(d.GetStage(1), 500) == 1f
            && TimerView.PulseAlpha(blink.GetStage(1), 100) == 1f
            && TimerView.PulseAlpha(blink.GetStage(1), 600) == 0.25f
            && TimerView.PulseAlpha(blink.GetStage(1), 1600) == 1f
            && TimerView.QuietOpacity(d, 60000) == 0.85f && TimerView.QuietOpacity(dim, 5000) == 0.85f
            && Math.Abs(TimerView.QuietOpacity(dim, 5500) - 0.55f) < 0.001f && Math.Abs(TimerView.QuietOpacity(dim, 60000) - 0.25f) < 0.001f
            && string.Join(",", TimerView.DemoLevels(d)) == "0,1,4" && string.Join(",", TimerView.DemoLevels(stages)) == "0,2,3,1,4"
            && CheckForm.Marks(null, good, 80) == "++++++" && CheckForm.Marks("x", good, 80) == "-+++++"
            && CheckForm.Marks(null, null, -1) == "+-????" && CheckForm.Marks(null, good, 1500) == "+!++++"
            && CheckForm.Marks(null, old, -1) == "+--???" && CheckForm.Marks(null, other, 80) == "++-!!-"
            && WebControl.IsCommand("plus") && WebControl.IsCommand("minus") && !WebControl.IsCommand("demo") && !WebControl.IsCommand("ping1")
            && bad.SizePercent == 7 && bad.Opacity == 0.85f && bad.Color("normal_bg") == Color.FromArgb(255, 0, 0, 0)
            && bad.Format == "mmss" && bad.GetStage(1).Speed == 1
            && language.Get("language") == "en" && language.SizePercent == 7
            && Settings.Parse(stages.ToLines()).GetStage(3).Percent
            && Settings.ParseHotKey("Ctrl+Alt+1") == (Keys.Control | Keys.Alt | Keys.D1)
            && Settings.ParseHotKey("ctrl+shift+f5") == (Keys.Control | Keys.Shift | Keys.F5)
            && Settings.ParseHotKey("S") == Keys.None
            && Settings.ParseHotKey("Ctrl+Alt") == Keys.None
            && Settings.FormatHotKey(Keys.Control | Keys.Alt | Keys.D1) == "Ctrl+Alt+1"
            && Settings.FormatHotKey(Settings.ParseHotKey("Ctrl+Shift+F5")) == "Ctrl+Shift+F5"
            && d.DuplicateHotKey() == null && keys.DuplicateHotKey() == "Ctrl+Alt+R"
            && noKey.HotKey("start") == Keys.None && noKey.HotKey("reset") != Keys.None
            && !d.WebOn && d.WebPort == 8080 && keys.WebOn && !Settings.Parse(new[] { "web=1" }).WebOn
            && Settings.NewWebKey().Length == 19 && Settings.NewWebKey() != Settings.NewWebKey()
            && call.Method == "POST" && call.Path == "/preview" && call.Get("level") == "2" && call.Get("k") == "a b" && call.BodyLength == 12
            && HttpCall.Parse("GET / HTTP/1.1").Get("k") == ""
            && HttpCall.Parse("DELETE / HTTP/1.1") == null && HttpCall.Parse("nonsense") == null
            && HttpCall.Parse("POST /cmd HTTP/1.1\r\nContent-Length: -5") == null
            && WebServer.SameText("abc", "abc") && !WebServer.SameText("abd", "abc") && !WebServer.SameText("ab", "abc") && !WebServer.SameText("", "")
            && d.ShowsBox && !d.ShowsBar && !bar.ShowsBox && bar.ShowsBar && badBar.ShowsBox && !badBar.ShowsBar && badBar.BarSize == 1
            && TimerView.PlaceBar(screen, d) == new Rectangle(100, 1069, 1920, 11) && TimerView.PlaceBar(screen, bar) == new Rectangle(100, 270, 22, 540)
            && TimerView.BarFill(new Rectangle(0, 0, 22, 540), bar, 0.5) == new Rectangle(0, 270, 22, 270) && filled == 50
            && TimerView.Fraction(300000, 600000) == 0.5 && TimerView.Fraction(0, 600000) == 1 && TimerView.Fraction(-5, 600000) == 1 && TimerView.Fraction(5, 0) == 1
            && WebServer.CleanName("a|b,c=d ") == "a b c d"
            && WebControl.IsCommand("180") && WebControl.IsCommand("corner3") && !WebControl.IsCommand("181") && !WebControl.IsCommand("0") && !WebControl.IsCommand("format c:")
            && WebControl.Text("a\"<\n") == "\"a\\\"\\u003c\\u000a\""
            && QrCode.FormatBits(5) == 0x40CE && qr.GetLength(0) == 33 && qrHash == 1013798538 && QrCode.Encode(new string('a', 107)) == null
            && !Firewall.RulesAllow(new string[0], @"C:\t.exe", 8080, 2) && Firewall.RulesAllow(new string[0], @"C:\t.exe", 8080, 0)
            && Firewall.RulesAllow(new[] { app }, @"c:\T.exe", 8080, 2) && !Firewall.RulesAllow(new[] { app }, @"C:\t.exe", 8080, 6)
            && !Firewall.RulesAllow(new[] { app }, @"C:\other.exe", 8080, 2)
            && !Firewall.RulesAllow(new[] { app, app.Replace("Allow", "Block") }, @"C:\t.exe", 8080, 2)
            && !Firewall.RulesAllow(new[] { app.Replace("TRUE", "FALSE") }, @"C:\t.exe", 8080, 2) && !Firewall.RulesAllow(new[] { app.Replace("=6", "=17") }, @"C:\t.exe", 8080, 2)
            && Firewall.RulesAllow(new[] { "v2.33|Action=Allow|Active=TRUE|Dir=In|Protocol=6|LPort=80|LPort=8080|Name=x|" }, @"C:\t.exe", 8080, 6)
            && Firewall.RulesAllow(new[] { "v2.33|Action=Allow|Active=TRUE|Dir=In|Protocol=6|LPort2_10=8000-9000|Name=x|" }, @"C:\t.exe", 8080, 6)
            && !Firewall.RulesAllow(new[] { "v2.33|Action=Allow|Active=TRUE|Dir=In|Protocol=6|LPort=8080|Svc=x|Name=x|" }, @"C:\t.exe", 8080, 2)
            && !WebControl.IsCommand("firewall")
            && SlideTimer.DescribeState(false, 0) == "ready"
            && SlideTimer.DescribeState(true, 10) == "running"
            && SlideTimer.DescribeState(false, 10) == "paused"
            && Strings.ChoosePersian("fa", "en", false)
            && !Strings.ChoosePersian("en", "fa", true)
            && Strings.ChoosePersian(null, "fa", false)
            && Strings.ChoosePersian(null, "en", true)
            && !Strings.ChoosePersian(null, "en", false)
            && !Strings.ChoosePersian("xx", "en", false);
    }
}
