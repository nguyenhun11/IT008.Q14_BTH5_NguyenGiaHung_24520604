using System.Drawing.Drawing2D;

namespace Bai11
{
    public partial class Form1 : Form
    {
        private bool isDrawing = false;
        private Point startPoint, endPoint;
        private Color penColor = Color.Black;
        private Bitmap textureImg;
        private Bitmap canvasBitmap;

        public Form1()
        {
            InitializeComponent();
            InitializeTexture();
            InitializeCanvas();
            SetDoubleBuffered(pictureBox1);
            this.Resize += Form1_Resize;
        }

        private void InitializeTexture()
        {
            UpdateTexture();
        }

        private void UpdateTexture()
        {
            if (textureImg != null)
            {
                textureImg.Dispose();
            }
            textureImg = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(textureImg))
            {
                g.Clear(Color.White);
                using (Brush brush = new SolidBrush(penColor))
                {
                    g.FillRectangle(brush, 0, 0, 10, 10);
                    g.FillRectangle(brush, 10, 10, 10, 10);
                }
            }
        }

        private Color GetComplementaryColor(Color color)
        {
            return Color.FromArgb(255 - color.R, 255 - color.G, 255 - color.B);
        }

        private void InitializeCanvas()
        {
            rbSolid.Checked = true;
            rbLine.Checked = true;
            txtWidth.Text = "2";
            UpdateColorPreview();
        }

        private void SetDoubleBuffered(Control control)
        {
            System.Reflection.PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(control, true, null);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateCanvasBitmap();
        }

        private void CreateCanvasBitmap()
        {
            if (pictureBox1.Width <= 0 || pictureBox1.Height <= 0) return;

            Bitmap oldBitmap = canvasBitmap;
            canvasBitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            
            using (Graphics g = Graphics.FromImage(canvasBitmap))
            {
                g.Clear(Color.White);
                
                if (oldBitmap != null)
                {
                    g.DrawImage(oldBitmap, 0, 0);
                    oldBitmap.Dispose();
                }
            }
            
            pictureBox1.Image = canvasBitmap;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = penColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    penColor = cd.Color;
                    UpdateColorPreview();
                    UpdateTexture();
                }
            }
        }

        private void UpdateColorPreview()
        {
            if (ColorPreview != null)
            {
                ColorPreview.BackColor = penColor;
            }
        }
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                startPoint = e.Location;
                endPoint = e.Location;
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                endPoint = e.Location;
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                isDrawing = false;
                endPoint = e.Location;
                DrawFinalShape();
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (canvasBitmap != null)
            {
                e.Graphics.DrawImage(canvasBitmap, 0, 0);
            }

            if (isDrawing)
            {
                DrawPreview(e.Graphics);
            }
        }
        private void DrawPreview(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int width = GetPenWidth();

            using (Pen p = new Pen(penColor, width))
            {
                if (!rbLine.Checked)
                {
                    p.DashStyle = DashStyle.Dot;
                }

                if (rbLine.Checked)
                {
                    g.DrawLine(p, startPoint, endPoint);
                }
                else
                {
                    Rectangle rect = GetRect(startPoint, endPoint);
                    if (rbRect.Checked)
                    {
                        g.DrawRectangle(p, rect);
                    }
                    else if (rbEllipse.Checked)
                    {
                        g.DrawEllipse(p, rect);
                    }
                }
            }
        }

        private void DrawFinalShape()
        {
            if (canvasBitmap == null) return;

            using (Graphics g = Graphics.FromImage(canvasBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                int width = GetPenWidth();

                if (rbLine.Checked)
                {
                    using (Pen p = new Pen(penColor, width))
                    {
                        g.DrawLine(p, startPoint, endPoint);
                    }
                }
                else
                {
                    Rectangle rect = GetRect(startPoint, endPoint);
                    if (rect.Width > 0 && rect.Height > 0)
                    {
                        using (Brush b = CreateSelectedBrush(rect))
                        {
                            if (rbRect.Checked)
                            {
                                g.FillRectangle(b, rect);
                            }
                            else if (rbEllipse.Checked)
                            {
                                g.FillEllipse(b, rect);
                            }
                        }
                    }
                }
            }
            pictureBox1.Invalidate();
        }
        private Brush CreateSelectedBrush(Rectangle rect)
        {
            if (rbSolid.Checked)
            {
                return new SolidBrush(penColor);
            }
            else if (rbHatch.Checked)
            {
                Color lighterColor = Color.FromArgb(
                    Math.Min(255, penColor.R + 50),
                    Math.Min(255, penColor.G + 50),
                    Math.Min(255, penColor.B + 50));
                return new HatchBrush(HatchStyle.Horizontal, penColor, lighterColor);
            }
            else if (rbTexture.Checked)
            {
                return new TextureBrush(textureImg);
            }
            else if (rbLinear.Checked)
            {
                Color complementaryColor = GetComplementaryColor(penColor);
                return new LinearGradientBrush(rect, penColor, complementaryColor, LinearGradientMode.Vertical);
            }
            return new SolidBrush(penColor);
        }

        private Rectangle GetRect(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p1.X - p2.X),
                Math.Abs(p1.Y - p2.Y)
            );
        }

        private int GetPenWidth()
        {
            if (int.TryParse(txtWidth.Text, out int width) && width > 0)
            {
                return width;
            }
            return 1;
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            if (canvasBitmap != null)
            {
                canvasBitmap.Dispose();
            }
            canvasBitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(canvasBitmap))
            {
                g.Clear(Color.White);
            }
            pictureBox1.Image = canvasBitmap;
            pictureBox1.Invalidate();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (pictureBox1.Width > 0 && pictureBox1.Height > 0)
                {
                    if (canvasBitmap == null || canvasBitmap.Width != pictureBox1.Width || canvasBitmap.Height != pictureBox1.Height)
                    {
                        CreateCanvasBitmap();
                    }
                }
            }));
        }

        private void pictureBox1_Resize(object sender, EventArgs e)
        {
            if (pictureBox1.Width > 0 && pictureBox1.Height > 0)
            {
                if (canvasBitmap == null || canvasBitmap.Width != pictureBox1.Width || canvasBitmap.Height != pictureBox1.Height)
                {
                    CreateCanvasBitmap();
                }
            }
        }

        private void CleanupResources()
        {
            textureImg?.Dispose();
            canvasBitmap?.Dispose();
        }
    }
}

