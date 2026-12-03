using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UNO_ProgrammedInterphase
{
    /// <summary>
    /// Custom GDI+ painted UNO Card control ("Feel free to be fancy").
    /// Renders authentic rounded UNO cards with white inner ovals, corner pips,
    /// 4-color Wild emblems, playable glow borders, hover lift, hint highlight,
    /// and a stylized UNO card-back mode for the Draw Deck.
    /// </summary>
    public class UnoCardControl : Control
    {
        private bool isHovered = false;

        public UnoCard Card { get; set; }
        public bool IsCardBack { get; set; }
        public bool IsPlayable { get; set; }
        public bool IsHintHighlighted { get; set; }
        public bool DimUnplayable { get; set; }
        public string BackSubText { get; set; }
        public UnoColor? WildActiveTint { get; set; }

        public UnoCardControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);

            Size = new Size(96, 142);
            BackColor = Color.Transparent;
            DimUnplayable = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int lift = (isHovered && (IsPlayable || IsCardBack)) ? 0 : 6;
            Rectangle cardRect = new Rectangle(4, 4 + lift, Width - 9, Height - 14);
            if (cardRect.Width <= 10 || cardRect.Height <= 10) return;

            // Soft drop shadow
            Rectangle shadowRect = new Rectangle(cardRect.X + 3, cardRect.Y + 4, cardRect.Width, cardRect.Height);
            using (GraphicsPath shadowPath = CreateRoundedRect(shadowRect, 14))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(95, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            // Outer highlight ring for playable or hinted cards
            if (IsHintHighlighted)
            {
                Rectangle glowRect = Rectangle.Inflate(cardRect, 3, 3);
                using (GraphicsPath glowPath = CreateRoundedRect(glowRect, 16))
                using (Pen glowPen = new Pen(Color.FromArgb(255, 220, 60), 4f))
                {
                    g.DrawPath(glowPen, glowPath);
                }
            }
            else if (IsPlayable)
            {
                Rectangle glowRect = Rectangle.Inflate(cardRect, 2, 2);
                using (GraphicsPath glowPath = CreateRoundedRect(glowRect, 15))
                using (Pen glowPen = new Pen(isHovered ? Color.FromArgb(255, 255, 110) : Color.FromArgb(195, 255, 70), isHovered ? 3.5f : 2.5f))
                {
                    g.DrawPath(glowPen, glowPath);
                }
            }

            // Crisp white outer card body
            using (GraphicsPath outerPath = CreateRoundedRect(cardRect, 13))
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            using (Pen borderPen = new Pen(Color.FromArgb(40, 40, 40), 1f))
            {
                g.FillPath(whiteBrush, outerPath);
                g.DrawPath(borderPen, outerPath);
            }

            Rectangle innerRect = Rectangle.Inflate(cardRect, -5, -5);

            if (IsCardBack || Card == null)
            {
                DrawCardBack(g, innerRect);
                return;
            }

            DrawCardFace(g, innerRect);

            // Subtle dim veil for unplayable cards in player's hand
            if (!IsPlayable && DimUnplayable)
            {
                using (GraphicsPath veilPath = CreateRoundedRect(cardRect, 13))
                using (SolidBrush veilBrush = new SolidBrush(Color.FromArgb(95, 10, 18, 16)))
                {
                    g.FillPath(veilBrush, veilPath);
                }
            }
        }

        private void DrawCardBack(Graphics g, Rectangle innerRect)
        {
            using (GraphicsPath innerPath = CreateRoundedRect(innerRect, 10))
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                innerRect,
                Color.FromArgb(26, 28, 36),
                Color.FromArgb(12, 13, 18),
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(bgBrush, innerPath);
            }

            // Classic red tilted UNO oval
            GraphicsState state = g.Save();
            g.TranslateTransform(innerRect.X + innerRect.Width / 2f, innerRect.Y + innerRect.Height / 2f);
            g.RotateTransform(-24f);

            float ovalW = innerRect.Width * 0.92f;
            float ovalH = innerRect.Height * 0.56f;
            RectangleF ovalRect = new RectangleF(-ovalW / 2f, -ovalH / 2f, ovalW, ovalH);
            using (SolidBrush redOval = new SolidBrush(Color.FromArgb(215, 38, 38)))
            using (Pen goldTrim = new Pen(Color.FromArgb(245, 200, 45), 2f))
            {
                g.FillEllipse(redOval, ovalRect);
                g.DrawEllipse(goldTrim, ovalRect);
            }

            using (Font unoFont = new Font("Arial", Math.Max(14f, innerRect.Width * 0.22f), FontStyle.Bold | FontStyle.Italic))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                using (SolidBrush shadow = new SolidBrush(Color.Black))
                using (SolidBrush yellowText = new SolidBrush(Color.FromArgb(250, 212, 42)))
                {
                    g.DrawString("UNO", unoFont, shadow, new PointF(2, 2), sf);
                    g.DrawString("UNO", unoFont, yellowText, new PointF(0, 0), sf);
                }
            }

            g.Restore(state);

            if (!string.IsNullOrEmpty(BackSubText))
            {
                Rectangle badgeRect = new Rectangle(innerRect.X + 6, innerRect.Bottom - 26, innerRect.Width - 12, 20);
                using (GraphicsPath badgePath = CreateRoundedRect(badgeRect, 6))
                using (SolidBrush badgeBg = new SolidBrush(Color.FromArgb(200, 15, 32, 27)))
                using (Font subFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(217, 255, 67)))
                {
                    g.FillPath(badgeBg, badgePath);
                    g.DrawString(BackSubText, subFont, textBrush, badgeRect, sf);
                }
            }
        }

        private void DrawCardFace(Graphics g, Rectangle innerRect)
        {
            Color baseColor = Card.DisplayColor;
            Color darkShade = ControlPaint.Dark(baseColor, 0.14f);

            using (GraphicsPath innerPath = CreateRoundedRect(innerRect, 10))
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(innerRect, baseColor, darkShade, LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(bgBrush, innerPath);
            }

            // If Wild is on top of discard pile, draw a subtle active color frame inside
            if (Card.IsWild && WildActiveTint.HasValue && WildActiveTint.Value != UnoColor.Wild)
            {
                using (GraphicsPath tintPath = CreateRoundedRect(Rectangle.Inflate(innerRect, -2, -2), 8))
                using (Pen tintPen = new Pen(UnoCard.GetDisplayColor(WildActiveTint.Value), 3f))
                {
                    g.DrawPath(tintPen, tintPath);
                }
            }

            // Tilted inner white oval
            GraphicsState state = g.Save();
            g.TranslateTransform(innerRect.X + innerRect.Width / 2f, innerRect.Y + innerRect.Height / 2f);
            g.RotateTransform(-24f);

            float ovalW = innerRect.Width * 0.88f;
            float ovalH = innerRect.Height * 0.54f;
            RectangleF ovalRect = new RectangleF(-ovalW / 2f, -ovalH / 2f, ovalW, ovalH);

            if (Card.IsWild)
            {
                // Draw 4-color UNO Wild quadrant oval
                DrawWildQuadrants(g, ovalRect);
            }
            else
            {
                using (SolidBrush ovalBrush = new SolidBrush(Color.FromArgb(245, 255, 255, 255)))
                {
                    g.FillEllipse(ovalBrush, ovalRect);
                }
            }

            g.Restore(state);

            // Corner pips (top-left & bottom-right)
            string corner = Card.ShortLabel;
            using (Font cornerFont = new Font("Segoe UI", Math.Max(9f, innerRect.Width * 0.14f), FontStyle.Bold))
            using (SolidBrush cornerBrush = new SolidBrush(Card.TextColor))
            {
                g.DrawString(corner, cornerFont, cornerBrush, innerRect.X + 5, innerRect.Y + 3);

                SizeF sz = g.MeasureString(corner, cornerFont);
                g.DrawString(corner, cornerFont, cornerBrush, innerRect.Right - sz.Width - 3, innerRect.Bottom - sz.Height - 1);
            }

            // Center bold symbol
            string centerText = GetCenterSymbol(Card.Value);
            float centerFontSize = centerText.Length > 2
                ? Math.Max(13f, innerRect.Width * 0.19f)
                : Math.Max(22f, innerRect.Width * 0.34f);

            Color centerColor = Card.IsWild ? Color.White : Card.DisplayColor;
            if (Card.Color == UnoColor.Yellow) centerColor = Color.FromArgb(196, 146, 0);

            using (Font centerFont = new Font("Segoe UI", centerFontSize, FontStyle.Bold))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                RectangleF centerRect = new RectangleF(innerRect.X, innerRect.Y, innerRect.Width, innerRect.Height);
                RectangleF shadowRect = new RectangleF(innerRect.X + 2, innerRect.Y + 2, innerRect.Width, innerRect.Height);

                using (SolidBrush shadowBrush = new SolidBrush(Card.IsWild ? Color.FromArgb(220, 0, 0, 0) : Color.FromArgb(55, 0, 0, 0)))
                using (SolidBrush fgBrush = new SolidBrush(centerColor))
                {
                    g.DrawString(centerText, centerFont, shadowBrush, shadowRect, sf);
                    g.DrawString(centerText, centerFont, fgBrush, centerRect, sf);
                }
            }
        }

        private static void DrawWildQuadrants(Graphics g, RectangleF ovalRect)
        {
            using (SolidBrush r = new SolidBrush(UnoCard.GetDisplayColor(UnoColor.Red)))
            using (SolidBrush b = new SolidBrush(UnoCard.GetDisplayColor(UnoColor.Blue)))
            using (SolidBrush y = new SolidBrush(UnoCard.GetDisplayColor(UnoColor.Yellow)))
            using (SolidBrush gr = new SolidBrush(UnoCard.GetDisplayColor(UnoColor.Green)))
            using (Pen whiteRim = new Pen(Color.White, 2f))
            {
                g.FillPie(r, ovalRect.X, ovalRect.Y, ovalRect.Width, ovalRect.Height, 180, 90);
                g.FillPie(b, ovalRect.X, ovalRect.Y, ovalRect.Width, ovalRect.Height, 270, 90);
                g.FillPie(y, ovalRect.X, ovalRect.Y, ovalRect.Width, ovalRect.Height, 90, 90);
                g.FillPie(gr, ovalRect.X, ovalRect.Y, ovalRect.Width, ovalRect.Height, 0, 90);
                g.DrawEllipse(whiteRim, ovalRect);
            }
        }

        private static string GetCenterSymbol(string val)
        {
            if (val == "Skip") return "Ø";
            if (val == "Reverse") return "⇄";
            if (val == "Wild") return "WILD";
            if (val == "Wild +4") return "+4";
            return val;
        }

        private static GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
