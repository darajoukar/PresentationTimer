using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Slide Timer")]
[assembly: AssemblyProduct("Slide Timer")]
[assembly: AssemblyCompany("Dara Joukar")]
[assembly: AssemblyCopyright("Dara Joukar")]
[assembly: AssemblyVersion("1.1.0.0")]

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

    private static string SettingsFile { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini"); } }

    // settings.ini holds key=value lines next to the exe.
    public static string ReadSetting(string key)
    {
        try
        {
            foreach (string line in File.ReadAllLines(SettingsFile))
                if (line.StartsWith(key + "=", StringComparison.Ordinal)) return line.Substring(key.Length + 1).Trim();
        }
        catch (Exception ex) { if (!(ex is IOException || ex is UnauthorizedAccessException)) throw; }
        return null;
    }

    public static string[] SetSetting(string[] lines, string key, string value)
    {
        List<string> result = new List<string>();
        foreach (string line in lines)
            if (!line.StartsWith(key + "=", StringComparison.Ordinal)) result.Add(line);
        result.Add(key + "=" + value);
        return result.ToArray();
    }

    // Saves the other language and starts this program again with the same arguments.
    public static void SwitchLanguage(IWin32Window owner)
    {
        try
        {
            string[] lines = File.Exists(SettingsFile) ? File.ReadAllLines(SettingsFile) : new string[0];
            File.WriteAllLines(SettingsFile, SetSetting(lines, "language", Strings.Persian ? "en" : "fa"));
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
        return SlideTimer.FormatTime(900000) == "15:00"
            && SlideTimer.FormatTime(599001) == "10:00"
            && SlideTimer.FormatTime(599000) == "09:59"
            && SlideTimer.FormatTime(1) == "00:01"
            && SlideTimer.FormatTime(0) == "00:00"
            && SlideTimer.FormatTime(-999) == "00:00"
            && SlideTimer.FormatTime(-1000) == "-00:01"
            && SlideTimer.FormatTime(-61000) == "-01:01"
            && SlideTimer.Level(60001) == 0
            && SlideTimer.Level(60000) == 1
            && SlideTimer.Level(1) == 1
            && SlideTimer.Level(0) == 2
            && SlideTimer.DescribeState(false, 0) == "ready"
            && SlideTimer.DescribeState(true, 10) == "running"
            && SlideTimer.DescribeState(false, 10) == "paused"
            && Strings.ChoosePersian("fa", "en", false)
            && !Strings.ChoosePersian("en", "fa", true)
            && Strings.ChoosePersian(null, "fa", false)
            && Strings.ChoosePersian(null, "en", true)
            && !Strings.ChoosePersian(null, "en", false)
            && !Strings.ChoosePersian("xx", "en", false)
            && string.Join(",", SetSetting(new[] { "a=1", "language=fa", "b=2" }, "language", "en")) == "a=1,b=2,language=en"
            && string.Join(",", SetSetting(new string[0], "language", "fa")) == "language=fa";
    }
}
