using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class AboutForm : Form
{
    public AboutForm()
    {
        Text = Strings.About;
        Font = new Font("Segoe UI", 10.5f);
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        TableLayoutPanel layout = new TableLayoutPanel();
        layout.AutoSize = true;
        layout.ColumnCount = 1;
        layout.Padding = new Padding(36, 24, 36, 20);
        layout.MinimumSize = new Size(380, 0);
        Controls.Add(layout);

        PictureBox logo = Picture(Program.LoadImage("timer.png"), 64);
        logo.Margin = new Padding(3, 3, 3, 10);
        Add(layout, logo);
        string version = "v" + typeof(Program).Assembly.GetName().Version.ToString(3);
        Add(layout, Line(Strings.AppName, 17f, FontStyle.Bold, Color.Black, 0));
        Add(layout, Line(Strings.Persian ? "Presentation Timer · " + version : version, 10f, FontStyle.Regular, Color.DimGray, 14));

        Panel rule = new Panel();
        rule.Height = 1;
        rule.Dock = DockStyle.Fill;
        rule.BackColor = Color.Gainsboro;
        rule.Margin = new Padding(0, 0, 0, 14);
        layout.Controls.Add(rule);

        if (Strings.Persian)
        {
            Add(layout, Line("طراحی و برنامه‌نویسی: دارا جوکار", 11f, FontStyle.Regular, Color.Black, 0));
            Add(layout, Line("Designed and developed by Dara Joukar", 10f, FontStyle.Regular, Color.DimGray, 18));
        }
        else Add(layout, Line("Designed and developed by Dara Joukar", 11f, FontStyle.Regular, Color.Black, 18));

        FlowLayoutPanel github = new FlowLayoutPanel();
        github.AutoSize = true;
        github.WrapContents = false;
        github.Margin = new Padding(3, 0, 3, 18);
        PictureBox mark = Picture(Program.LoadImage("github.png"), 20);
        mark.Margin = new Padding(0, 3, 6, 0);
        LinkLabel link = new LinkLabel();
        link.Text = Program.RepositoryUrl.Replace("https://", "");
        link.AutoSize = true;
        link.LinkBehavior = LinkBehavior.HoverUnderline;
        link.Margin = new Padding(0, 3, 0, 0);
        link.LinkClicked += delegate { OpenRepository(); };
        // The mark opens the page too, so the whole row works as one link.
        mark.Cursor = Cursors.Hand;
        mark.Click += delegate { OpenRepository(); };
        github.Controls.Add(mark);
        github.Controls.Add(link);
        Add(layout, github);

        Button close = new Button();
        close.Text = Strings.Close;
        close.Size = new Size(110, 34);
        close.DialogResult = DialogResult.OK;
        close.BackColor = SystemColors.Control;
        Add(layout, close);
        AcceptButton = CancelButton = close;
        ActiveControl = close;
    }

    private static void Add(TableLayoutPanel layout, Control control)
    {
        control.Anchor = AnchorStyles.None; // centered in its row
        layout.Controls.Add(control);
    }

    private static Label Line(string text, float size, FontStyle style, Color color, int gapBelow)
    {
        Label label = new Label();
        label.Text = text;
        label.AutoSize = true;
        label.Font = new Font("Segoe UI", size, style);
        label.ForeColor = color;
        label.Margin = new Padding(3, 2, 3, gapBelow);
        return label;
    }

    private PictureBox Picture(Image image, int logicalSize)
    {
        int size;
        using (Graphics screen = CreateGraphics()) size = (int)Math.Round(logicalSize * screen.DpiX / 96f);
        Bitmap scaled = new Bitmap(size, size);
        using (Graphics g = Graphics.FromImage(scaled))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(image, 0, 0, size, size);
        }
        image.Dispose();
        PictureBox box = new PictureBox();
        box.Image = scaled;
        box.Size = scaled.Size;
        return box;
    }

    private void OpenRepository()
    {
        try { Process.Start(Program.RepositoryUrl); }
        catch (Exception ex)
        {
            if (!(ex is System.ComponentModel.Win32Exception)) throw;
            MessageBox.Show(this, Strings.BrowserFailed + Program.RepositoryUrl, Text);
        }
    }
}
