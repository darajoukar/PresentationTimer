using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// The progress bar along an edge of the slide show: a second window, moved and painted by the timer.
public class TimerBar : Form
{
    private Settings _settings;
    private int _level;
    private Rectangle _fill;

    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int w, int h, uint flags);

    public TimerBar()
    {
        Text = "SlideTimerBar";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        ShowInTaskbar = false;
        DoubleBuffered = true;
        Opacity = 0;
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= SlideTimer.OverlayStyle;
            return cp;
        }
    }

    // above: the box's window, which stays on top where the two overlap.
    public void Display(IntPtr above, Rectangle monitor, Settings settings, int level, double fraction, double opacity)
    {
        Rectangle bar = TimerView.PlaceBar(monitor, settings);
        SetWindowPos(Handle, above, bar.X, bar.Y, bar.Width, bar.Height, 0x10); // NOACTIVATE
        Rectangle fill = TimerView.BarFill(new Rectangle(Point.Empty, bar.Size), settings, fraction);
        if (settings != _settings || level != _level || fill != _fill)
        {
            _settings = settings;
            _level = level;
            _fill = fill;
            Invalidate();
        }
        SlideTimer.SetOpacity(this, opacity);
        if (!Visible) Visible = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_settings != null) TimerView.DrawBar(e.Graphics, ClientRectangle, _fill, _settings, _level, 1f);
    }
}
