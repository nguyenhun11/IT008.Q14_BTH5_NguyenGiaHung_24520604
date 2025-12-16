namespace Bai9
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            shapeComboBox = new ComboBox();
            titleLabel = new Label();
            instructionLabel = new Label();
            controlPanel = new Panel();
            fillColorLabel = new Label();
            fillColorButton = new Button();
            borderColorLabel = new Label();
            borderColorButton = new Button();
            penWidthLabel = new Label();
            penWidthNumeric = new NumericUpDown();
            shapeSizeLabel = new Label();
            shapeSizeNumeric = new NumericUpDown();
            ellipseWidthLabel = new Label();
            ellipseWidthNumeric = new NumericUpDown();
            ellipseHeightLabel = new Label();
            ellipseHeightNumeric = new NumericUpDown();
            drawingPanel = new Panel();
            controlPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)penWidthNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)shapeSizeNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ellipseWidthNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ellipseHeightNumeric).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(45, 45, 45);
            titleLabel.Location = new Point(12, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(250, 37);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Shape Drawing Tool";
            // 
            // instructionLabel
            // 
            instructionLabel.AutoSize = true;
            instructionLabel.Font = new Font("Segoe UI", 10F);
            instructionLabel.ForeColor = Color.FromArgb(100, 100, 100);
            instructionLabel.Location = new Point(12, 46);
            instructionLabel.Name = "instructionLabel";
            instructionLabel.Size = new Size(180, 23);
            instructionLabel.TabIndex = 1;
            instructionLabel.Text = "Select a shape to draw:";
            // 
            // shapeComboBox
            // 
            shapeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            shapeComboBox.Font = new Font("Segoe UI", 10F);
            shapeComboBox.FormattingEnabled = true;
            shapeComboBox.Items.AddRange(new object[] { "Circle", "Square", "Ellipse", "Pie", "Filled Circle", "Filled Square", "Filled Ellipse", "Filled Pie" });
            shapeComboBox.Location = new Point(12, 72);
            shapeComboBox.Name = "shapeComboBox";
            shapeComboBox.Size = new Size(250, 31);
            shapeComboBox.TabIndex = 2;
            shapeComboBox.SelectedIndexChanged += ShapeComboBox_SelectedIndexChanged;
            // 
            // controlPanel
            // 
            controlPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            controlPanel.BackColor = Color.FromArgb(240, 240, 240);
            controlPanel.BorderStyle = BorderStyle.FixedSingle;
            controlPanel.Controls.Add(ellipseHeightNumeric);
            controlPanel.Controls.Add(ellipseHeightLabel);
            controlPanel.Controls.Add(ellipseWidthNumeric);
            controlPanel.Controls.Add(ellipseWidthLabel);
            controlPanel.Controls.Add(shapeSizeNumeric);
            controlPanel.Controls.Add(shapeSizeLabel);
            controlPanel.Controls.Add(penWidthNumeric);
            controlPanel.Controls.Add(penWidthLabel);
            controlPanel.Controls.Add(borderColorButton);
            controlPanel.Controls.Add(borderColorLabel);
            controlPanel.Controls.Add(fillColorButton);
            controlPanel.Controls.Add(fillColorLabel);
            controlPanel.Controls.Add(shapeComboBox);
            controlPanel.Controls.Add(instructionLabel);
            controlPanel.Controls.Add(titleLabel);
            controlPanel.Location = new Point(0, 0);
            controlPanel.Name = "controlPanel";
            controlPanel.Size = new Size(280, 600);
            controlPanel.TabIndex = 3;
            // 
            // fillColorLabel
            // 
            fillColorLabel.AutoSize = true;
            fillColorLabel.Font = new Font("Segoe UI", 9F);
            fillColorLabel.ForeColor = Color.FromArgb(60, 60, 60);
            fillColorLabel.Location = new Point(12, 120);
            fillColorLabel.Name = "fillColorLabel";
            fillColorLabel.Size = new Size(70, 20);
            fillColorLabel.TabIndex = 3;
            fillColorLabel.Text = "Fill Color:";
            // 
            // fillColorButton
            // 
            fillColorButton.BackColor = Color.FromArgb(70, 130, 180);
            fillColorButton.FlatStyle = FlatStyle.Flat;
            fillColorButton.Location = new Point(12, 143);
            fillColorButton.Name = "fillColorButton";
            fillColorButton.Size = new Size(120, 35);
            fillColorButton.TabIndex = 4;
            fillColorButton.UseVisualStyleBackColor = false;
            fillColorButton.Click += FillColorButton_Click;
            // 
            // borderColorLabel
            // 
            borderColorLabel.AutoSize = true;
            borderColorLabel.Font = new Font("Segoe UI", 9F);
            borderColorLabel.ForeColor = Color.FromArgb(60, 60, 60);
            borderColorLabel.Location = new Point(142, 120);
            borderColorLabel.Name = "borderColorLabel";
            borderColorLabel.Size = new Size(95, 20);
            borderColorLabel.TabIndex = 5;
            borderColorLabel.Text = "Border Color:";
            // 
            // borderColorButton
            // 
            borderColorButton.BackColor = Color.FromArgb(45, 45, 45);
            borderColorButton.FlatStyle = FlatStyle.Flat;
            borderColorButton.Location = new Point(142, 143);
            borderColorButton.Name = "borderColorButton";
            borderColorButton.Size = new Size(120, 35);
            borderColorButton.TabIndex = 6;
            borderColorButton.UseVisualStyleBackColor = false;
            borderColorButton.Click += BorderColorButton_Click;
            // 
            // penWidthLabel
            // 
            penWidthLabel.AutoSize = true;
            penWidthLabel.Font = new Font("Segoe UI", 9F);
            penWidthLabel.ForeColor = Color.FromArgb(60, 60, 60);
            penWidthLabel.Location = new Point(12, 195);
            penWidthLabel.Name = "penWidthLabel";
            penWidthLabel.Size = new Size(85, 20);
            penWidthLabel.TabIndex = 7;
            penWidthLabel.Text = "Pen Width:";
            // 
            // penWidthNumeric
            // 
            penWidthNumeric.DecimalPlaces = 1;
            penWidthNumeric.Font = new Font("Segoe UI", 9F);
            penWidthNumeric.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            penWidthNumeric.Location = new Point(12, 218);
            penWidthNumeric.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            penWidthNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            penWidthNumeric.Name = "penWidthNumeric";
            penWidthNumeric.Size = new Size(250, 27);
            penWidthNumeric.TabIndex = 8;
            penWidthNumeric.Value = new decimal(new int[] { 2, 0, 0, 0 });
            penWidthNumeric.ValueChanged += PenWidthNumeric_ValueChanged;
            // 
            // shapeSizeLabel
            // 
            shapeSizeLabel.AutoSize = true;
            shapeSizeLabel.Font = new Font("Segoe UI", 9F);
            shapeSizeLabel.ForeColor = Color.FromArgb(60, 60, 60);
            shapeSizeLabel.Location = new Point(12, 260);
            shapeSizeLabel.Name = "shapeSizeLabel";
            shapeSizeLabel.Size = new Size(88, 20);
            shapeSizeLabel.TabIndex = 9;
            shapeSizeLabel.Text = "Shape Size:";
            // 
            // shapeSizeNumeric
            // 
            shapeSizeNumeric.Font = new Font("Segoe UI", 9F);
            shapeSizeNumeric.Location = new Point(12, 283);
            shapeSizeNumeric.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            shapeSizeNumeric.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            shapeSizeNumeric.Name = "shapeSizeNumeric";
            shapeSizeNumeric.Size = new Size(250, 27);
            shapeSizeNumeric.TabIndex = 10;
            shapeSizeNumeric.Value = new decimal(new int[] { 250, 0, 0, 0 });
            shapeSizeNumeric.ValueChanged += ShapeSizeNumeric_ValueChanged;
            // 
            // ellipseWidthLabel
            // 
            ellipseWidthLabel.AutoSize = true;
            ellipseWidthLabel.Font = new Font("Segoe UI", 9F);
            ellipseWidthLabel.ForeColor = Color.FromArgb(60, 60, 60);
            ellipseWidthLabel.Location = new Point(12, 325);
            ellipseWidthLabel.Name = "ellipseWidthLabel";
            ellipseWidthLabel.Size = new Size(100, 20);
            ellipseWidthLabel.TabIndex = 11;
            ellipseWidthLabel.Text = "Ellipse Width:";
            ellipseWidthLabel.Visible = false;
            // 
            // ellipseWidthNumeric
            // 
            ellipseWidthNumeric.Font = new Font("Segoe UI", 9F);
            ellipseWidthNumeric.Location = new Point(12, 348);
            ellipseWidthNumeric.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            ellipseWidthNumeric.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            ellipseWidthNumeric.Name = "ellipseWidthNumeric";
            ellipseWidthNumeric.Size = new Size(250, 27);
            ellipseWidthNumeric.TabIndex = 12;
            ellipseWidthNumeric.Value = new decimal(new int[] { 250, 0, 0, 0 });
            ellipseWidthNumeric.Visible = false;
            ellipseWidthNumeric.ValueChanged += EllipseWidthNumeric_ValueChanged;
            // 
            // ellipseHeightLabel
            // 
            ellipseHeightLabel.AutoSize = true;
            ellipseHeightLabel.Font = new Font("Segoe UI", 9F);
            ellipseHeightLabel.ForeColor = Color.FromArgb(60, 60, 60);
            ellipseHeightLabel.Location = new Point(12, 390);
            ellipseHeightLabel.Name = "ellipseHeightLabel";
            ellipseHeightLabel.Size = new Size(105, 20);
            ellipseHeightLabel.TabIndex = 13;
            ellipseHeightLabel.Text = "Ellipse Height:";
            ellipseHeightLabel.Visible = false;
            // 
            // ellipseHeightNumeric
            // 
            ellipseHeightNumeric.Font = new Font("Segoe UI", 9F);
            ellipseHeightNumeric.Location = new Point(12, 413);
            ellipseHeightNumeric.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            ellipseHeightNumeric.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            ellipseHeightNumeric.Name = "ellipseHeightNumeric";
            ellipseHeightNumeric.Size = new Size(250, 27);
            ellipseHeightNumeric.TabIndex = 14;
            ellipseHeightNumeric.Value = new decimal(new int[] { 180, 0, 0, 0 });
            ellipseHeightNumeric.Visible = false;
            ellipseHeightNumeric.ValueChanged += EllipseHeightNumeric_ValueChanged;
            // 
            // drawingPanel
            // 
            drawingPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            drawingPanel.BackColor = Color.White;
            drawingPanel.BorderStyle = BorderStyle.FixedSingle;
            drawingPanel.Location = new Point(280, 0);
            drawingPanel.Name = "drawingPanel";
            drawingPanel.Size = new Size(520, 600);
            drawingPanel.TabIndex = 4;
            drawingPanel.Paint += DrawingPanel_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 250, 250);
            ClientSize = new Size(800, 600);
            Controls.Add(drawingPanel);
            Controls.Add(controlPanel);
            MinimumSize = new Size(600, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Shape Drawing Application";
            Resize += Form1_Resize;
            controlPanel.ResumeLayout(false);
            controlPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)penWidthNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)shapeSizeNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)ellipseWidthNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)ellipseHeightNumeric).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox shapeComboBox;
        private Label titleLabel;
        private Label instructionLabel;
        private Panel controlPanel;
        private Label fillColorLabel;
        private Button fillColorButton;
        private Label borderColorLabel;
        private Button borderColorButton;
        private Label penWidthLabel;
        private NumericUpDown penWidthNumeric;
        private Label shapeSizeLabel;
        private NumericUpDown shapeSizeNumeric;
        private Label ellipseWidthLabel;
        private NumericUpDown ellipseWidthNumeric;
        private Label ellipseHeightLabel;
        private NumericUpDown ellipseHeightNumeric;
        private Panel drawingPanel;
    }
}
