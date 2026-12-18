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
[assembly: AssemblyVersion("1.0.0.0")]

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
            form.Text = "تایمر ارائه";
            form.Icon = LoadIcon();
            form.Font = new Font("Segoe UI", 12f);
            form.AutoScaleDimensions = new SizeF(96f, 96f);
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.ClientSize = new Size(340, 190);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = form.MinimizeBox = false;
            form.StartPosition = FormStartPosition.CenterScreen;
            string[] texts = { "تایمر\n(روی سیستم ارائه‌دهنده)", "پنجره‌ی کنترل\n(روی سیستم کنترل‌کننده)" };
            string[] modes = { "timer", "control" };
            for (int i = 0; i < 2; i++)
            {
                string choice = modes[i];
                Button button = new Button();
                button.Text = texts[i];
                button.RightToLeft = RightToLeft.Yes;
                button.SetBounds(15, 15 + i * 85, 310, 75);
                button.Click += delegate { mode = choice; form.Close(); };
                form.Controls.Add(button);
            }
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
            && SlideTimer.DescribeState(false, 10) == "paused";
    }
}
