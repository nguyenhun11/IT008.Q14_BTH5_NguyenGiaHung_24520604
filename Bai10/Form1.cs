using System.Drawing.Drawing2D;

namespace Bai10
{
    public partial class Form1 : Form
    {
        private Color currentColor = Color.Red;
        private bool isDrawing = false;
        private Point lastPoint;
        private List<List<Point>> drawingPaths = new List<List<Point>>();
        private List<Color> pathColors = new List<Color>();
        private List<float> pathWidths = new List<float>();
        private List<DashStyle> pathDashStyles = new List<DashStyle>();
        private DrawingMode currentMode = DrawingMode.FreeDraw;
        private bool showSampleShapes = false;

        public Form1()
        {
            InitializeComponent();
            InitializeDrawingSurface();
            LoadOptions();
            UpdateButtonStates();
            SetDoubleBuffered(DrawPanel);
        }

        private void SetDoubleBuffered(Control control)
        {
            System.Reflection.PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(control, true, null);
        }

        private void InitializeDrawingSurface()
        {
            DrawPanel.MouseDown += DrawPanel_MouseDown;
            DrawPanel.MouseMove += DrawPanel_MouseMove;
            DrawPanel.MouseUp += DrawPanel_MouseUp;
            DrawPanel.MouseLeave += DrawPanel_MouseLeave;
        }

        private void DrawPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (currentMode == DrawingMode.FreeDraw)
            {
                isDrawing = true;
                lastPoint = e.Location;
                drawingPaths.Add(new List<Point> { e.Location });
                pathColors.Add(currentColor);
                pathWidths.Add(GetPenWidth());
                pathDashStyles.Add(GetDashStyle());
            }
        }

        private void DrawPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && currentMode == DrawingMode.FreeDraw && drawingPaths.Count > 0)
            {
                drawingPaths[drawingPaths.Count - 1].Add(e.Location);
                DrawPanel.Invalidate();
            }
        }

        private void DrawPanel_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
        }

        private void DrawPanel_MouseLeave(object sender, EventArgs e)
        {
            isDrawing = false;
        }

        private void AnyValueChanged(object sender, EventArgs e)
        {
            DrawPanel.Invalidate();
        }

        private void LoadOptions()
        {
            DashStyleCb.DataSource = Enum.GetValues(typeof(DashStyle));
            LineJoinCb.DataSource = Enum.GetValues(typeof(LineJoin));
            DashCapCb.DataSource = Enum.GetValues(typeof(DashCap));
            StartCapCb.DataSource = Enum.GetValues(typeof(LineCap));
            EndCapCb.DataSource = Enum.GetValues(typeof(LineCap));

            WidthCb.Items.AddRange(new object[] { 1, 2, 4, 6, 8, 10, 15, 20, 25, 30 });

            WidthCb.SelectedItem = 8;
            DashStyleCb.SelectedItem = DashStyle.Solid;
            LineJoinCb.SelectedItem = LineJoin.Round;
            DashCapCb.SelectedItem = DashCap.Triangle;
            StartCapCb.SelectedItem = LineCap.Round;
            EndCapCb.SelectedItem = LineCap.Round;

            DashStyleCb.SelectedIndexChanged += DashStyleCb_SelectedIndexChanged;
            LineJoinCb.SelectedIndexChanged += AnyValueChanged;
            DashCapCb.SelectedIndexChanged += AnyValueChanged;
            StartCapCb.SelectedIndexChanged += AnyValueChanged;
            EndCapCb.SelectedIndexChanged += AnyValueChanged;
            WidthCb.SelectedIndexChanged += AnyValueChanged;

            ColorBtn.Click += ColorBtn_Click;
            ClearBtn.Click += ClearBtn_Click;
            SampleBtn.Click += SampleBtn_Click;
            FreeDrawBtn.Click += FreeDrawBtn_Click;
        }

        private void ColorBtn_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = currentColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    currentColor = colorDialog.Color;
                    ColorPreview.BackColor = currentColor;
                    DrawPanel.Invalidate();
                }
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            drawingPaths.Clear();
            pathColors.Clear();
            pathWidths.Clear();
            pathDashStyles.Clear();
            showSampleShapes = false;
            currentMode = DrawingMode.FreeDraw;
            UpdateButtonStates();
            DrawPanel.Invalidate();
        }

        private void SampleBtn_Click(object sender, EventArgs e)
        {
            currentMode = DrawingMode.Sample;
            showSampleShapes = true;
            UpdateButtonStates();
            DrawPanel.Invalidate();
        }

        private void FreeDrawBtn_Click(object sender, EventArgs e)
        {
            currentMode = DrawingMode.FreeDraw;
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            FreeDrawBtn.BackColor = currentMode == DrawingMode.FreeDraw 
                ? Color.FromArgb(23, 162, 184) 
                : Color.FromArgb(108, 117, 125);
            
            SampleBtn.BackColor = currentMode == DrawingMode.Sample 
                ? Color.FromArgb(40, 167, 69) 
                : Color.FromArgb(108, 117, 125);
        }

        private void DashStyleCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DashStyleCb.SelectedItem == null) return;

            DashStyle selectedStyle = (DashStyle)DashStyleCb.SelectedItem;

            switch (selectedStyle)
            {
                case DashStyle.Solid:
                    DashCapCb.Enabled = false;
                    break;
                default:
                    DashCapCb.Enabled = true;
                    break;
            }

            DrawPanel.Invalidate();
        }

        private Pen CreatePen()
        {
            float penWidth = GetPenWidth();
            Pen pen = new Pen(currentColor, penWidth);

            DashStyle dashStyle = GetDashStyle();
            pen.DashStyle = dashStyle;

            if (dashStyle == DashStyle.Custom)
            {
                pen.DashPattern = new float[] { 3, 1, 1, 1 };
            }

            pen.LineJoin = (LineJoin)LineJoinCb.SelectedItem;

            if (dashStyle != DashStyle.Solid)
            {
                pen.DashCap = (DashCap)DashCapCb.SelectedItem;
            }

            pen.StartCap = (LineCap)StartCapCb.SelectedItem;
            pen.EndCap = (LineCap)EndCapCb.SelectedItem;

            return pen;
        }

        private float GetPenWidth()
        {
            if (WidthCb.SelectedItem == null) return 8;
            return Convert.ToSingle(WidthCb.SelectedItem);
        }

        private DashStyle GetDashStyle()
        {
            if (DashStyleCb.SelectedItem == null) return DashStyle.Solid;
            return (DashStyle)DashStyleCb.SelectedItem;
        }

        private void DrawPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            if (showSampleShapes && currentMode == DrawingMode.Sample)
            {
                DrawSampleShapes(g);
            }
            
            DrawFreeDrawPaths(g);
        }

        private void DrawSampleShapes(Graphics g)
        {
            if (WidthCb.SelectedItem == null || DashStyleCb.SelectedItem == null) return;

            using (Pen pen = CreatePen())
            {
                Point p1_Start = new Point(20, 20);
                Point p1_End = new Point(150, 150);
                g.DrawLine(pen, p1_Start, p1_End);

                Point[] vShapePoints = {
                    new Point(100, 250),
                    new Point(200, 350),
                    new Point(300, 230)
                };
                g.DrawLines(pen, vShapePoints);
            }
        }

        private void DrawFreeDrawPaths(Graphics g)
        {
            for (int i = 0; i < drawingPaths.Count; i++)
            {
                if (drawingPaths[i].Count < 2) continue;

                using (Pen pen = new Pen(pathColors[i], pathWidths[i]))
                {
                    pen.DashStyle = pathDashStyles[i];
                    
                    if (LineJoinCb.SelectedItem != null)
                    {
                        pen.LineJoin = (LineJoin)LineJoinCb.SelectedItem;
                    }
                    
                    if (StartCapCb.SelectedItem != null)
                    {
                        pen.StartCap = (LineCap)StartCapCb.SelectedItem;
                    }
                    
                    if (EndCapCb.SelectedItem != null)
                    {
                        pen.EndCap = (LineCap)EndCapCb.SelectedItem;
                    }

                    if (pathDashStyles[i] == DashStyle.Custom)
                    {
                        pen.DashPattern = new float[] { 3, 1, 1, 1 };
                    }
                    else if (pathDashStyles[i] != DashStyle.Solid && DashCapCb.SelectedItem != null)
                    {
                        pen.DashCap = (DashCap)DashCapCb.SelectedItem;
                    }

                    g.DrawLines(pen, drawingPaths[i].ToArray());
                }
            }

            if (isDrawing && drawingPaths.Count > 0 && drawingPaths[drawingPaths.Count - 1].Count > 1)
            {
                using (Pen pen = CreatePen())
                {
                    var currentPath = drawingPaths[drawingPaths.Count - 1];
                    g.DrawLines(pen, currentPath.ToArray());
                }
            }
        }
    }

    public enum DrawingMode
    {
        FreeDraw,
        Sample
    }
}