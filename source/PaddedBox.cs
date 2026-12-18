using System.Drawing;
using System.Windows.Forms;

// A text or number box is always as tall as its font. This frame can be any height, with the box
// (border removed) centered in it, so it lines up with the buttons around it.
public class PaddedBox : Panel
{
    public readonly Control Inner;

    public PaddedBox(Control inner)
    {
        Inner = inner;
        BackColor = SystemColors.Window;
        Controls.Add(inner);
        Click += delegate { inner.Focus(); };
        // The Persian keyboard types ۰-۹, which number boxes cannot parse.
        inner.KeyPress += delegate(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar)) e.KeyChar = (char)('0' + (int)char.GetNumericValue(e.KeyChar));
        };
    }

    public static PaddedBox Number(decimal min, decimal max, decimal value, int decimals)
    {
        NumericUpDown box = new NumericUpDown();
        box.Minimum = min;
        box.Maximum = max;
        box.DecimalPlaces = decimals;
        box.Increment = decimals > 0 ? 0.5m : 1m;
        box.Value = value;
        box.TextAlign = HorizontalAlignment.Center;
        box.BorderStyle = BorderStyle.None;
        return new PaddedBox(box);
    }

    public NumericUpDown NumberBox { get { return (NumericUpDown)Inner; } }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        Inner.SetBounds(2, (Height - Inner.Height) / 2, Width - 4, 0, BoundsSpecified.Location | BoundsSpecified.Width);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        ControlPaint.DrawBorder(e.Graphics, ClientRectangle, SystemColors.ControlDark, ButtonBorderStyle.Solid);
    }

    protected override void OnEnabledChanged(System.EventArgs e)
    {
        base.OnEnabledChanged(e);
        BackColor = Enabled ? SystemColors.Window : SystemColors.Control;
    }
}
