namespace Bai9
{
    public partial class Form1 : Form
    {
        private const float PieStartAngle = 0f;
        private const float PieSweepAngle = 270f;
        private const int MinShapeSize = 50;
        private const int MaxShapeSize = 500;
        private const float MinPenWidth = 1f;
        private const float MaxPenWidth = 20f;

        private string selectedShape = string.Empty;
        private Color fillColor = Color.FromArgb(70, 130, 180);
        private Color borderColor = Color.FromArgb(45, 45, 45);
        private float penWidth = 2f;
        private int shapeSize = 250;
        private int ellipseWidth = 250;
        private int ellipseHeight = 180;

        public Form1()
        {
            InitializeComponent();
            InitializeDefaultValues();
        }

        private void InitializeDefaultValues()
        {
            fillColorButton.BackColor = fillColor;
            borderColorButton.BackColor = borderColor;
            penWidthNumeric.Value = (decimal)penWidth;
            shapeSizeNumeric.Value = shapeSize;
            ellipseWidthNumeric.Value = ellipseWidth;
            ellipseHeightNumeric.Value = ellipseHeight;
        }

        private void ShapeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (shapeComboBox.SelectedItem != null)
            {
                selectedShape = shapeComboBox.SelectedItem.ToString() ?? string.Empty;
                UpdateShapeSizeControls();
                drawingPanel.Invalidate();
            }
        }

        private void UpdateShapeSizeControls()
        {
            bool isEllipseShape = selectedShape.Contains("Ellipse") || selectedShape == "Pie" || selectedShape == "Filled Pie";
            ellipseWidthLabel.Visible = isEllipseShape;
            ellipseWidthNumeric.Visible = isEllipseShape;
            ellipseHeightLabel.Visible = isEllipseShape;
            ellipseHeightNumeric.Visible = isEllipseShape;
        }

        private void FillColorButton_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = fillColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    fillColor = colorDialog.Color;
                    fillColorButton.BackColor = fillColor;
                    drawingPanel.Invalidate();
                }
            }
        }

        private void BorderColorButton_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = borderColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    borderColor = colorDialog.Color;
                    borderColorButton.BackColor = borderColor;
                    drawingPanel.Invalidate();
                }
            }
        }

        private void PenWidthNumeric_ValueChanged(object sender, EventArgs e)
        {
            penWidth = (float)penWidthNumeric.Value;
            drawingPanel.Invalidate();
        }

        private void ShapeSizeNumeric_ValueChanged(object sender, EventArgs e)
        {
            shapeSize = (int)shapeSizeNumeric.Value;
            drawingPanel.Invalidate();
        }

        private void EllipseWidthNumeric_ValueChanged(object sender, EventArgs e)
        {
            ellipseWidth = (int)ellipseWidthNumeric.Value;
            drawingPanel.Invalidate();
        }

        private void EllipseHeightNumeric_ValueChanged(object sender, EventArgs e)
        {
            ellipseHeight = (int)ellipseHeightNumeric.Value;
            drawingPanel.Invalidate();
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedShape))
            {
                return;
            }

            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int centerX = drawingPanel.Width / 2;
            int centerY = drawingPanel.Height / 2;

            Rectangle ellipseRect = new Rectangle(
                centerX - ellipseWidth / 2,
                centerY - ellipseHeight / 2,
                ellipseWidth,
                ellipseHeight);

            Rectangle squareRect = new Rectangle(
                centerX - shapeSize / 2,
                centerY - shapeSize / 2,
                shapeSize,
                shapeSize);

            DrawShape(graphics, selectedShape, ellipseRect, squareRect);
        }

        private void DrawShape(Graphics graphics, string shapeType, Rectangle ellipseRect, Rectangle squareRect)
        {
            Pen pen = new Pen(borderColor, penWidth);
            Brush fillBrush = new SolidBrush(fillColor);

            switch (shapeType)
            {
                case "Circle":
                    graphics.DrawEllipse(pen, squareRect);
                    break;
                case "Square":
                    graphics.DrawRectangle(pen, squareRect);
                    break;
                case "Ellipse":
                    graphics.DrawEllipse(pen, ellipseRect);
                    break;
                case "Pie":
                    graphics.DrawPie(pen, ellipseRect, PieStartAngle, PieSweepAngle);
                    break;
                case "Filled Circle":
                    graphics.FillEllipse(fillBrush, squareRect);
                    graphics.DrawEllipse(pen, squareRect);
                    break;
                case "Filled Square":
                    graphics.FillRectangle(fillBrush, squareRect);
                    graphics.DrawRectangle(pen, squareRect);
                    break;
                case "Filled Ellipse":
                    graphics.FillEllipse(fillBrush, ellipseRect);
                    graphics.DrawEllipse(pen, ellipseRect);
                    break;
                case "Filled Pie":
                    graphics.FillPie(fillBrush, ellipseRect, PieStartAngle, PieSweepAngle);
                    graphics.DrawPie(pen, ellipseRect, PieStartAngle, PieSweepAngle);
                    break;
            }

            pen.Dispose();
            fillBrush.Dispose();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            drawingPanel.Invalidate();
        }
    }
}
