using System.Drawing.Drawing2D;

namespace YMH219_NotepadApp
{
    // Köşeleri yumuşak yuvarlatılmış buton (normal Button'dan miras alır)
    public class YuvarlakButon : Button
    {
        public int KoseYaricapi { get; set; } = 14;   // köşe yuvarlaklığı
        private bool fareUstunde = false;              // fare butonun üstünde mi?

        public YuvarlakButon()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            // Butonu tamamen kendimiz çizeceğiz
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            fareUstunde = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            fareUstunde = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        // Butonu yumuşak kenarlarla çizer
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;   // kenarları yumuşat

            // Köşelerde arka plan görünsün diye önce ebeveynin rengiyle boya
            g.Clear(Parent?.BackColor ?? Color.White);

            // Yuvarlak dikdörtgen yolu
            int d = KoseYaricapi * 2;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddArc(r.X, r.Y, d, d, 180, 90);
                yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                yol.CloseFigure();

                // Fare üstündeyse biraz daha açık renk
                Color renk = fareUstunde ? ControlPaint.Light(BackColor, 0.15f) : BackColor;
                using (Brush b = new SolidBrush(renk))
                {
                    g.FillPath(b, yol);
                }
            }

            // Yazıyı çiz (sola veya ortaya hizalı)
            TextFormatFlags hiza = TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak;
            hiza |= TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            Rectangle yaziAlani = new Rectangle(Padding.Left + 4, 0, Width - Padding.Horizontal - 8, Height);
            TextRenderer.DrawText(g, Text, Font, yaziAlani, ForeColor, hiza);
        }
    }
}