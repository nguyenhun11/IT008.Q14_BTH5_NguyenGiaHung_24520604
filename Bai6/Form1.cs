namespace Bai6
{
    public partial class Form1 : Form
    {
        private List<string> allFonts = new List<string>();
        private string selectedFontName = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAllFonts();
            FontLB.DrawMode = DrawMode.OwnerDrawFixed;
            FontLB.ItemHeight = 32;
        }

        private void LoadAllFonts()
        {
            allFonts.Clear();
            FontLB.Items.Clear();

            foreach (FontFamily fontFamily in System.Drawing.FontFamily.Families)
            {
                allFonts.Add(fontFamily.Name);
                FontLB.Items.Add(fontFamily.Name);
            }
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            string searchText = SearchTextBox.Text.ToLower();
            FontLB.Items.Clear();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                foreach (string font in allFonts)
                {
                    FontLB.Items.Add(font);
                }
            }
            else
            {
                foreach (string font in allFonts)
                {
                    if (font.ToLower().Contains(searchText))
                    {
                        FontLB.Items.Add(font);
                    }
                }
            }

            if (FontLB.Items.Count > 0)
            {
                FontLB.SelectedIndex = 0;
            }
        }

        private void FontLB_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color backColor = isSelected ? Color.FromArgb(0, 120, 215) : Color.White;
            Color foreColor = isSelected ? Color.White : Color.Black;

            using (SolidBrush backBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }

            string fontName = FontLB.Items[e.Index].ToString();
            Font font;
            try
            {
                font = new Font(fontName, 11, FontStyle.Regular);
            }
            catch
            {
                font = new Font("Segoe UI", 11, FontStyle.Regular);
            }

            Rectangle textBounds = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 2, e.Bounds.Width - 10, e.Bounds.Height - 4);
            using (SolidBrush textBrush = new SolidBrush(foreColor))
            {
                e.Graphics.DrawString(fontName, font, textBrush, textBounds);
            }

            if (font.Name != "Segoe UI")
            {
                font.Dispose();
            }

            e.DrawFocusRectangle();
        }

        private void FontLB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FontLB.SelectedIndex >= 0)
            {
                selectedFontName = FontLB.SelectedItem.ToString();
                PreviewPanel.Invalidate();
            }
        }

        private void PreviewPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle panelBounds = PreviewPanel.ClientRectangle;
            g.FillRectangle(Brushes.White, panelBounds);

            if (string.IsNullOrEmpty(selectedFontName))
            {
                using (Font defaultFont = new Font("Segoe UI", 10))
                {
                    StringFormat format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("Select a font to preview", defaultFont, Brushes.Gray, panelBounds, format);
                }
                return;
            }

            try
            {
                float fontSize = Math.Min(24, panelBounds.Width / 8);
                using (Font previewFont = new Font(selectedFontName, fontSize, FontStyle.Regular))
                {
                    string previewText = "AaBbCc123";
                    SizeF textSize = g.MeasureString(previewText, previewFont);
                    
                    float x = (panelBounds.Width - textSize.Width) / 2;
                    float y = panelBounds.Height / 3;

                    g.DrawString(previewText, previewFont, Brushes.Black, x, y);
                }

                using (Font nameFont = new Font("Segoe UI", 9, FontStyle.Regular))
                {
                    StringFormat format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    Rectangle nameRect = new Rectangle(5, panelBounds.Height - 60, panelBounds.Width - 10, 55);
                    g.DrawString(selectedFontName, nameFont, Brushes.DarkGray, nameRect, format);
                }
            }
            catch
            {
                using (Font errorFont = new Font("Segoe UI", 10))
                {
                    StringFormat format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("Cannot load font", errorFont, Brushes.Red, panelBounds, format);
                }
            }
        }

        private void FontLB_Resize(object sender, EventArgs e)
        {
            FontLB.Invalidate();
        }

        private void PreviewPanel_Resize(object sender, EventArgs e)
        {
            PreviewPanel.Invalidate();
        }
    }
}
