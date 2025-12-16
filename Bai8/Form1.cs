using System.Drawing.Drawing2D;

namespace Bai8
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer clockTimer;
        private DateTime currentTime;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 100;
            clockTimer.Tick += ClockTimer_Tick;
            clockTimer.Start();
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            currentTime = DateTime.Now;
            UpdateDigitalTime();
            this.Invalidate();
        }

        private void UpdateDigitalTime()
        {
            DigitalTimeLabel.Text = currentTime.ToString("HH:mm:ss");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            int width = this.ClientSize.Width;
            int height = this.ClientSize.Height;

            int titleHeight = TitleLabel.Height + 24;
            int digitalHeight = DigitalTimeLabel.Height + 24;
            int availableHeight = height - titleHeight - digitalHeight;

            int cx = width / 2;
            int cy = titleHeight + availableHeight / 2;

            int maxRadius = Math.Min(width, availableHeight) / 2 - 40;
            int radius = Math.Max(100, maxRadius);

            g.TranslateTransform(cx, cy);

            DrawClockFace(g, radius);
            DrawHands(g, radius);

            g.ResetTransform();
        }

        private void DrawClockFace(Graphics g, int radius)
        {
            using (Pen circlePen = new Pen(Color.FromArgb(100, 255, 255, 255), 2))
            {
                g.DrawEllipse(circlePen, -radius, -radius, radius * 2, radius * 2);
            }

            using (Brush whiteBrush = new SolidBrush(Color.White))
            {
                for (int i = 0; i < 60; i++)
                {
                    GraphicsState state = g.Save();
                    g.RotateTransform(6 * i);

                    if (i % 5 == 0)
                    {
                        g.FillEllipse(whiteBrush, -5, -radius, 10, 10);
                        
                        if (i % 15 == 0)
                        {
                            g.FillEllipse(new SolidBrush(Color.FromArgb(200, 100, 150, 255)), -7, -radius, 14, 14);
                        }
                    }
                    else
                    {
                        g.FillEllipse(whiteBrush, -2, -radius, 4, 4);
                    }

                    g.Restore(state);
                }
            }

            using (Font hourFont = new Font("Segoe UI", radius / 15, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.White))
            {
                for (int i = 1; i <= 12; i++)
                {
                    float angle = (i * 30 - 90) * (float)Math.PI / 180;
                    float textRadius = radius * 0.75f;
                    float x = (float)(Math.Cos(angle) * textRadius);
                    float y = (float)(Math.Sin(angle) * textRadius);
                    
                    string hourText = i.ToString();
                    SizeF textSize = g.MeasureString(hourText, hourFont);
                    g.DrawString(hourText, hourFont, textBrush, x - textSize.Width / 2, y - textSize.Height / 2);
                }
            }

            using (Brush centerBrush = new SolidBrush(Color.White))
            {
                g.FillEllipse(centerBrush, -8, -8, 16, 16);
            }
        }

        private void DrawHands(Graphics g, int radius)
        {
            DateTime now = currentTime;

            float hourAngle = (now.Hour % 12 + now.Minute / 60.0f) * 30 - 90;
            float minuteAngle = (now.Minute + now.Second / 60.0f) * 6 - 90;
            float secondAngle = now.Second * 6 - 90;

            using (Pen hourPen = new Pen(Color.White, radius / 25))
            {
                DrawHand(g, hourPen, hourAngle, radius * 0.5f, radius / 20);
            }

            using (Pen minutePen = new Pen(Color.White, radius / 35))
            {
                DrawHand(g, minutePen, minuteAngle, radius * 0.7f, radius / 30);
            }

            using (Pen secondPen = new Pen(Color.FromArgb(255, 100, 150, 255), radius / 50))
            {
                GraphicsState secState = g.Save();
                g.RotateTransform(secondAngle + 90);
                g.DrawLine(secondPen, 0, radius / 10, 0, -(radius * 0.8f));
                g.Restore(secState);
            }

            using (Brush centerBrush = new SolidBrush(Color.FromArgb(255, 100, 150, 255)))
            {
                g.FillEllipse(centerBrush, -6, -6, 12, 12);
            }
        }

        private void DrawHand(Graphics g, Pen pen, float angle, float length, float width)
        {
            GraphicsState state = g.Save();
            g.RotateTransform(angle + 90);

            PointF[] handPoints = new PointF[]
            {
                new PointF(0, length / 8),
                new PointF(-width, 0),
                new PointF(0, -length),
                new PointF(width, 0)
            };

            using (Brush handBrush = new SolidBrush(pen.Color))
            {
                g.FillPolygon(handBrush, handPoints);
            }
            g.DrawPolygon(pen, handPoints);

            g.Restore(state);
        }
    }
}
