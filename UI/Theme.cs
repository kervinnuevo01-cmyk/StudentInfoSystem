using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace StudentInfoSystem;

public static class Theme
{
    public static readonly Color Primary = Color.FromArgb(0, 105, 92);
    public static readonly Color PrimaryDark = Color.FromArgb(0, 77, 64);
    public static readonly Color Background = Color.FromArgb(241, 245, 245);
    public static readonly Color Surface = Color.White;
    public static readonly Color Border = Color.FromArgb(214, 222, 224);
    public static readonly Color Text = Color.FromArgb(33, 37, 41);
    public static readonly Color Muted = Color.FromArgb(110, 117, 125);
    public static readonly Color Danger = Color.FromArgb(192, 57, 43);

    public static readonly Font Title = new("Segoe UI", 16F, FontStyle.Bold);
    public static readonly Font Heading = new("Segoe UI Semibold", 10F);
    public static readonly Font Body = new("Segoe UI", 9.5F);
    public static readonly Font Big = new("Segoe UI", 26F, FontStyle.Bold);
}

// Segoe MDL2 Assets glyphs (built into Windows 10 and 11).
public static class Icons
{
    public const string Login = "\uE73E";
    public const string Exit = "\uE711";
    public const string Add = "\uE710";
    public const string Update = "\uE70F";
    public const string Delete = "\uE74D";
    public const string Search = "\uE721";
    public const string Clear = "\uE894";
    public const string Back = "\uE72B";
    public const string Logout = "\uE7E8";
    public const string Records = "\uE8F1";
    public const string Users = "\uE77B";
    public const string AuditLog = "\uE81C";
}

public static class Ui
{
    public static Bitmap Glyph(string glyph, Color color, int size)
    {
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        using var font = new Font("Segoe MDL2 Assets", size * 0.8f, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(color);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(glyph, font, brush, new RectangleF(0, 0, size, size), format);
        return bmp;
    }

    // Call after InitializeComponent. Colors and layout come from the Designer; this adds the icon and flat look.
    public static void StyleButton(Button b, string glyph, Color back, Color fore)
    {
        b.BackColor = back;
        b.ForeColor = fore;
        b.FlatStyle = FlatStyle.Flat;
        b.Font = Theme.Body;
        b.Cursor = Cursors.Hand;
        b.TextImageRelation = TextImageRelation.ImageBeforeText;
        b.ImageAlign = ContentAlignment.MiddleLeft;
        b.TextAlign = ContentAlignment.MiddleLeft;
        b.Padding = new Padding(10, 0, 8, 0);
        b.Image = Glyph(glyph, fore, 16);
        b.FlatAppearance.BorderSize = 1;
        b.FlatAppearance.BorderColor = back == Theme.Surface ? Theme.Border : back;
        b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(back, 0.08f);
        b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.14f);
    }

    public static void MakeCircular(PictureBox pic)
    {
        pic.BackColor = Theme.Surface;
        pic.SizeMode = PictureBoxSizeMode.Zoom;
        UpdateCircularRegion(pic);
        pic.SizeChanged += (_, _) => UpdateCircularRegion(pic);
    }

    private static void UpdateCircularRegion(PictureBox pic)
    {
        if (pic.Width <= 0 || pic.Height <= 0) return;
        using var path = new GraphicsPath();
        path.AddEllipse(0, 0, pic.Width - 1, pic.Height - 1);
        pic.Region?.Dispose();
        pic.Region = new Region(path);
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Theme.Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Theme.Border;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 34;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = Theme.Heading;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 250);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(178, 223, 219);
        grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
        grid.RowTemplate.Height = 30;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static bool Confirm(string message) =>
        MessageBox.Show(message, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Warn(string message) =>
        MessageBox.Show(message, "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Info(string message) =>
        MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
