#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_Translator.UI;

/// <summary>
/// LinguaFlow Çok Dilli Sözlük ve Çeviri Stüdyosu koyu renk teması ve özel çizim kontrolleri.
/// </summary>
public static class LinguaTheme
{
    public static readonly Color StageBg = Color.FromArgb(11, 15, 26);       // #0B0F1A
    public static readonly Color RailBg = Color.FromArgb(17, 22, 34);        // #111622
    public static readonly Color CardBg = Color.FromArgb(21, 28, 44);        // #151C2C
    public static readonly Color CardBorder = Color.FromArgb(38, 51, 77);    // #26334D
    public static readonly Color InputBg = Color.FromArgb(14, 20, 34);       // #0E1422

    public static readonly Color Sky = Color.FromArgb(56, 189, 248);         // #38BDF8
    public static readonly Color SkySoft = Color.FromArgb(16, 58, 82);
    public static readonly Color Emerald = Color.FromArgb(16, 185, 129);     // #10B981
    public static readonly Color EmeraldSoft = Color.FromArgb(17, 68, 52);
    public static readonly Color Rose = Color.FromArgb(239, 68, 68);         // #EF4444
    public static readonly Color RoseSoft = Color.FromArgb(84, 24, 42);
    public static readonly Color Amber = Color.FromArgb(245, 158, 11);       // #F59E0B

    public static readonly Color TextBright = Color.FromArgb(248, 250, 252); // #F8FAFC
    public static readonly Color TextDim = Color.FromArgb(148, 163, 184);    // #94A3B8
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);  // #64748B

    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        GraphicsPath path = new();
        if (d <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public enum LinguaBtnVariant
{
    Sky,
    Emerald,
    Rose,
    Secondary,
    Ghost
}

public class LinguaButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public LinguaBtnVariant Variant { get; set; } = LinguaBtnVariant.Secondary;
    public float CornerRadius { get; set; } = 8f;

    public LinguaButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(120, 36);
        Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? LinguaTheme.StageBg);

        var (bg, hoverBg, border, fg) = Variant switch
        {
            LinguaBtnVariant.Sky => (LinguaTheme.Sky, Color.FromArgb(125, 211, 252), LinguaTheme.Sky, Color.FromArgb(9, 14, 24)),
            LinguaBtnVariant.Emerald => (LinguaTheme.Emerald, Color.FromArgb(52, 211, 153), LinguaTheme.Emerald, Color.FromArgb(9, 14, 24)),
            LinguaBtnVariant.Rose => (LinguaTheme.RoseSoft, Color.FromArgb(118, 30, 52), LinguaTheme.Rose, Color.FromArgb(254, 205, 211)),
            LinguaBtnVariant.Ghost => (LinguaTheme.InputBg, LinguaTheme.CardBg, LinguaTheme.CardBorder, LinguaTheme.TextDim),
            _ => (LinguaTheme.CardBg, Color.FromArgb(31, 41, 64), Color.FromArgb(56, 74, 108), LinguaTheme.TextBright)
        };

        Color actualBg = !Enabled ? Color.FromArgb(18, 22, 34) : _pressed ? bg : _hovered ? hoverBg : bg;
        Color actualBorder = !Enabled ? LinguaTheme.CardBorder : border;
        Color actualFg = !Enabled ? LinguaTheme.TextMuted : fg;

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = LinguaTheme.CreateRoundedRect(rect, CornerRadius);
        using SolidBrush fill = new(actualBg);
        using Pen pen = new(actualBorder, 1.1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, actualFg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

public class LinguaPanel : Panel
{
    public Color FillColor { get; set; } = LinguaTheme.CardBg;
    public Color BorderColor { get; set; } = LinguaTheme.CardBorder;
    public float CornerRadius { get; set; } = 10f;

    public LinguaPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = LinguaTheme.StageBg;
        Padding = new Padding(12);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? LinguaTheme.StageBg);

        RectangleF rect = new(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = LinguaTheme.CreateRoundedRect(rect, CornerRadius);
        using SolidBrush fill = new(FillColor);
        using Pen border = new(BorderColor, 1.1f);
        g.FillPath(fill, path);
        g.DrawPath(border, path);
    }
}
