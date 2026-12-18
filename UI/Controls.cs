using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace StudentInfoSystem;

public class SectionBox : Panel
{
    private const int HeaderHeight = 34;
    private string _title = "Section";

    public SectionBox()
    {
        DoubleBuffered = true;
        BackColor = Theme.Surface;
    }

    [Category("Appearance")]
    [Browsable(true)]
    [DefaultValue("Section")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Title
    {
        get => _title;
        set
        {
            if (_title == value) return;
            _title = value;
            Invalidate();
        }
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 2 || Height < 2) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using var headerBrush = new SolidBrush(Theme.Primary);
        g.FillRectangle(headerBrush, 1, 1, Width - 2, HeaderHeight - 1);

        using var accentBrush = new SolidBrush(Theme.PrimaryDark);
        g.FillRectangle(accentBrush, 1, 1, 4, HeaderHeight - 1);

        using var borderPen = new Pen(Theme.Border);
        g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

        using var format = new StringFormat
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        g.DrawString(Title, Theme.Heading, Brushes.White, new RectangleF(14, 1, Width - 24, HeaderHeight - 1), format);
    }
}

public class CardButton : Panel
{
    private bool _hover;
    private bool _pressed;
    private string _glyph = Icons.Records;
    private string _title = "Card title";
    private string _subtitle = "Card subtitle";

    public CardButton()
    {
        DoubleBuffered = true;
        BackColor = Theme.Surface;
        Cursor = Cursors.Hand;
        Size = new Size(280, 130);
    }

    [Category("Appearance")]
    [Browsable(true)]
    [DefaultValue(Icons.Records)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Glyph
    {
        get => _glyph;
        set
        {
            if (_glyph == value) return;
            _glyph = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [Browsable(true)]
    [DefaultValue("Card title")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Title
    {
        get => _title;
        set
        {
            if (_title == value) return;
            _title = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [Browsable(true)]
    [DefaultValue("Card subtitle")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Subtitle
    {
        get => _subtitle;
        set
        {
            if (_subtitle == value) return;
            _subtitle = value;
            Invalidate();
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (_pressed)
        {
            _pressed = false;
            Invalidate();
        }
        base.OnMouseUp(e);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 4 || Height < 4) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        Color fill = _pressed
            ? Color.FromArgb(214, 236, 233)
            : _hover
                ? Color.FromArgb(232, 244, 242)
                : Theme.Surface;

        using var bg = new SolidBrush(fill);
        g.FillRectangle(bg, 1, 1, Width - 2, Height - 2);

        using var accent = new SolidBrush(_hover ? Theme.Primary : Color.FromArgb(178, 223, 219));
        g.FillRectangle(accent, 1, 1, Width - 2, 4);

        using var pen = new Pen(_hover ? Theme.Primary : Theme.Border, _hover ? 2 : 1);
        g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

        using var iconBg = new SolidBrush(_hover ? Color.White : Color.FromArgb(236, 245, 243));
        g.FillEllipse(iconBg, 18, 18, 42, 42);

        using var icon = Ui.Glyph(Glyph, Theme.Primary, 24);
        g.DrawImage(icon, 27, 27);

        using var textBrush = new SolidBrush(Theme.Text);
        using var subBrush = new SolidBrush(Theme.Muted);
        g.DrawString(Title, Theme.Heading, textBrush, 18, 68);
        g.DrawString(Subtitle, Theme.Body, subBrush, new RectangleF(18, 90, Width - 36, 36));
    }
}
