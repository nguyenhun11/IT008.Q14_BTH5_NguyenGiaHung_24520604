namespace Bai6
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
            FontLB = new ListBox();
            SearchTextBox = new TextBox();
            TitleLabel = new Label();
            SearchLabel = new Label();
            PreviewLabel = new Label();
            PreviewPanel = new Panel();
            PreviewPanel.SuspendLayout();
            SuspendLayout();
            // 
            // FontLB
            // 
            FontLB.BorderStyle = BorderStyle.FixedSingle;
            FontLB.Dock = DockStyle.Left;
            FontLB.Font = new Font("Segoe UI", 11F);
            FontLB.FormattingEnabled = true;
            FontLB.ItemHeight = 25;
            FontLB.Location = new Point(10, 119);
            FontLB.Margin = new Padding(10);
            FontLB.Name = "FontLB";
            FontLB.Size = new Size(400, 424);
            FontLB.TabIndex = 3;
            FontLB.DrawItem += FontLB_DrawItem;
            FontLB.SelectedIndexChanged += FontLB_SelectedIndexChanged;
            FontLB.Resize += FontLB_Resize;
            // 
            // SearchTextBox
            // 
            SearchTextBox.Dock = DockStyle.Top;
            SearchTextBox.Font = new Font("Segoe UI", 11F);
            SearchTextBox.Location = new Point(10, 87);
            SearchTextBox.Name = "SearchTextBox";
            SearchTextBox.Size = new Size(667, 32);
            SearchTextBox.TabIndex = 2;
            SearchTextBox.TextChanged += SearchTextBox_TextChanged;
            // 
            // TitleLabel
            // 
            TitleLabel.Dock = DockStyle.Top;
            TitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            TitleLabel.Location = new Point(10, 10);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(667, 54);
            TitleLabel.TabIndex = 0;
            TitleLabel.Text = "Font Browser";
            TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SearchLabel
            // 
            SearchLabel.AutoSize = true;
            SearchLabel.Dock = DockStyle.Top;
            SearchLabel.Font = new Font("Segoe UI", 10F);
            SearchLabel.Location = new Point(10, 64);
            SearchLabel.Name = "SearchLabel";
            SearchLabel.Size = new Size(65, 23);
            SearchLabel.TabIndex = 1;
            SearchLabel.Text = "Search:";
            // 
            // PreviewLabel
            // 
            PreviewLabel.AutoSize = true;
            PreviewLabel.Dock = DockStyle.Top;
            PreviewLabel.Font = new Font("Segoe UI", 12F);
            PreviewLabel.Location = new Point(0, 0);
            PreviewLabel.Name = "PreviewLabel";
            PreviewLabel.Size = new Size(217, 28);
            PreviewLabel.TabIndex = 6;
            PreviewLabel.Text = "Select a font to preview";
            // 
            // PreviewPanel
            // 
            PreviewPanel.BackColor = Color.White;
            PreviewPanel.BorderStyle = BorderStyle.FixedSingle;
            PreviewPanel.Controls.Add(PreviewLabel);
            PreviewPanel.Dock = DockStyle.Right;
            PreviewPanel.Location = new Point(422, 119);
            PreviewPanel.Margin = new Padding(10);
            PreviewPanel.Name = "PreviewPanel";
            PreviewPanel.Size = new Size(255, 424);
            PreviewPanel.TabIndex = 5;
            PreviewPanel.Paint += PreviewPanel_Paint;
            PreviewPanel.Resize += PreviewPanel_Resize;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(687, 553);
            Controls.Add(PreviewPanel);
            Controls.Add(FontLB);
            Controls.Add(SearchTextBox);
            Controls.Add(SearchLabel);
            Controls.Add(TitleLabel);
            Name = "Form1";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Font Browser";
            Load += Form1_Load;
            PreviewPanel.ResumeLayout(false);
            PreviewPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox FontLB;
        private TextBox SearchTextBox;
        private Label TitleLabel;
        private Label SearchLabel;
        private Label PreviewLabel;
        private Panel PreviewPanel;
    }
}
