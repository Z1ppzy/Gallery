namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private int _currentIndex = 0;
        private Image[] _images = Array.Empty<Image>();
        private readonly Size _originalPictureSize = new Size(600, 400);

        private int Count => _images?.Length ?? 0;
        
        private static readonly string[] _supported =
            { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        public Form1()
        {
            InitializeComponent();
            
            this.KeyPreview = true;
            this.MinimumSize = new Size(720, 640);
            this.KeyDown += Form1_KeyDown;
            this.MouseWheel += Form1_MouseWheel;
            
            var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            LoadImagesFromDirectoryOrPlaceholders(imagesDir);

            ShowImage();
            CenterPictureAndButtons();
        }
        

        private void LoadImagesFromDirectoryOrPlaceholders(string directory)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
                {
                    var files = Directory
                        .EnumerateFiles(directory, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(p => _supported.Contains(Path.GetExtension(p).ToLowerInvariant()))
                        .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                        .ToArray();

                    if (files.Length > 0)
                    {
                        var list = files.Select(LoadImageUnlocked).Where(img => img != null).ToArray()!;
                        SetImages(list);
                        return;
                    }
                }
            }
            catch
            {
            }
            
            var placeholders = new[]
            {
                CreatePlaceholderImage("Нет файлов в /Images", Color.DimGray)
            };
            SetImages(placeholders);
        }
        
        private static Image LoadImageUnlocked(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var ms = new MemoryStream();
            fs.CopyTo(ms);
            ms.Position = 0;
            return Image.FromStream(ms);
        }

        private void SetImages(Image[] newImages)
        {
            pictureBox1.Image = null;

            if (_images != null)
            {
                foreach (var img in _images)
                    img?.Dispose();
            }

            _images = newImages ?? Array.Empty<Image>();
            _currentIndex = 0;

            ShowImage();
            CenterPictureAndButtons();
        }

        private static Image CreatePlaceholderImage(string text, Color color)
        {
            var bitmap = new Bitmap(600, 400);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(color);
                using var brush = new SolidBrush(Color.White);
                using var font = new Font("Arial", 20, FontStyle.Bold);
                var size = g.MeasureString(text, font);
                var x = (bitmap.Width - size.Width) / 2;
                var y = (bitmap.Height - size.Height) / 2;
                g.DrawString(text, font, brush, x, y);
            }
            return bitmap;
        }
        

        private void ShowImage()
        {
            if (Count > 0 && _currentIndex >= 0 && _currentIndex < Count && _images[_currentIndex] != null)
                pictureBox1.Image = _images[_currentIndex];
            else
                pictureBox1.Image = null;

            bool many = Count > 1;
            buttonBack.Enabled = many;
            buttonNext.Enabled = many;
        }
        

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (Count == 0) return;
            _currentIndex = (_currentIndex + 1) % Count;
            ShowImage();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            if (Count == 0) return;
            _currentIndex = (_currentIndex - 1 + Count) % Count;
            ShowImage();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (Count == 0) return;

            if (e.KeyCode == Keys.Right)
            {
                buttonNext_Click(sender, EventArgs.Empty);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Left)
            {
                buttonBack_Click(sender, EventArgs.Empty);
                e.Handled = true;
            }
        }

        private void Form1_MouseWheel(object sender, MouseEventArgs e)
        {
            if (Count == 0) return;

            if (e.Delta < 0)      buttonNext_Click(sender, EventArgs.Empty);
            else if (e.Delta > 0) buttonBack_Click(sender, EventArgs.Empty);
        }
        

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterPictureAndButtons();
        }

        private void CenterPictureAndButtons()
        {
            int marginHorizontal = 50;
            int marginVertical = 80; 

            int availW = Math.Max(100, this.ClientSize.Width - marginHorizontal * 2);
            int availH = Math.Max(100, this.ClientSize.Height - marginVertical - 40);

            double scale = Math.Min(
                (double)availW / _originalPictureSize.Width,
                (double)availH / _originalPictureSize.Height
            );
            if (scale <= 0) scale = 1.0;

            int newW = (int)Math.Round(_originalPictureSize.Width * scale);
            int newH = (int)Math.Round(_originalPictureSize.Height * scale);

            pictureBox1.Size = new Size(newW, newH);

            int topY = Math.Max(10, (this.ClientSize.Height - newH - 20 - 60) / 2);
            pictureBox1.Location = new Point((this.ClientSize.Width - newW) / 2, topY);

            int spacing = 40;
            int buttonsWidth = buttonBack.Width + spacing + buttonNext.Width;
            int startX = (this.ClientSize.Width - buttonsWidth) / 2;

            int buttonsY = Math.Min(pictureBox1.Bottom + 20, this.ClientSize.Height - buttonNext.Height - 10);
            buttonBack.Location = new Point(startX, buttonsY);
            buttonNext.Location = new Point(startX + buttonBack.Width + spacing, buttonsY);
        }
    }
}
