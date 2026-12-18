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
[assembly: AssemblyVersion("2.0.0.0")]

// Usage: SlideTimer.exe [timer [minutes] | control | test]; with no arguments it asks.
public static class Program
{
    public const string RepositoryUrl = "https://github.com/darajoukar/PresentationTimer";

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
