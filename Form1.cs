using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace WindowsForms_Praktika_12_V3
{
    public partial class Form1 : Form
    {
        private Bitmap originalBitmap;

        private Bitmap currentBitmap;

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            labelInfo.Text = "СТАТУС:\n• Ожидание загрузки изображения\n• Выберите радиус эффекта\n• Нажмите кнопку для применения фильтра";
        }


        private void buttonOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Все изображения (*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG)|*.bmp;*.jpg;*.jpeg;*.gif;*.png|" +
                          "JPEG файлы (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                          "PNG файлы (*.png)|*.png|" +
                          "GIF файлы (*.gif)|*.gif|" +
                          "BMP файлы (*.bmp)|*.bmp";
            dialog.Title = "Выберите изображение для редактирования";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    originalBitmap = new Bitmap(dialog.FileName);
                    currentBitmap = new Bitmap(originalBitmap);

                    pictureBox1.Image = currentBitmap;
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    pictureBox1.BorderStyle = BorderStyle.FixedSingle;

                    string fileName = Path.GetFileName(dialog.FileName);
                    labelInfo.Text = $"СТАТУС:\n• Файл: {fileName}\n• Размер: {originalBitmap.Width} x {originalBitmap.Height} пикс.\n• Формат: {Path.GetExtension(fileName).ToUpper()}\n• Готов к редактированию!";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось загрузить изображение!\n\nОшибка: {ex.Message}",
                                   "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("Нет изображения для сохранения!\n\nСначала загрузите картинку.",
                               "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "JPEG изображение (*.jpg)|*.jpg|PNG изображение (*.png)|*.png|BMP изображение (*.bmp)|*.bmp";
            saveDialog.Title = "Сохранить результат";
            saveDialog.DefaultExt = "jpg";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string fileName = saveDialog.FileName;
                    string ext = Path.GetExtension(fileName).ToLower();

                    switch (ext)
                    {
                        case ".jpg":
                        case ".jpeg":
                            currentBitmap.Save(fileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                            break;
                        case ".png":
                            currentBitmap.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
                            break;
                        case ".bmp":
                            currentBitmap.Save(fileName, System.Drawing.Imaging.ImageFormat.Bmp);
                            break;
                        default:
                            currentBitmap.Save(fileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                            break;
                    }

                    MessageBox.Show($"Изображение успешно сохранено!\n {Path.GetFileName(fileName)}",
                                   "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении!\n\n{ex.Message}",
                                   "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void buttonReset_Click(object sender, EventArgs e)
        {
            if (originalBitmap == null)
            {
                MessageBox.Show("Сначала загрузите изображение!",
                               "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentBitmap = new Bitmap(originalBitmap);
            pictureBox1.Image = currentBitmap;
            labelInfo.Text = "СТАТУС:\n• Изображение сброшено\n• Все эффекты удалены\n• Можете применять новые фильтры";
        }


        private bool IsInsideEllipse(PointF center, float radiusX, float radiusY, int x, int y)
        {
            float dx = (x - center.X) / radiusX;
            float dy = (y - center.Y) / radiusY;
            return (dx * dx + dy * dy) <= 1.0f;
        }


        private Color ConvertToSepia(Color color)
        {
            int r = color.R;
            int g = color.G;
            int b = color.B;

            int newR = (int)(r * 0.393 + g * 0.769 + b * 0.189);
            int newG = (int)(r * 0.349 + g * 0.686 + b * 0.168);
            int newB = (int)(r * 0.272 + g * 0.534 + b * 0.131);

            return Color.FromArgb(color.A,
                                 Math.Min(newR, 255),
                                 Math.Min(newG, 255),
                                 Math.Min(newB, 255));
        }

        private Color ConvertToNegative(Color color)
        {
            return Color.FromArgb(color.A, 255 - color.R, 255 - color.G, 255 - color.B);
        }

        private Color ConvertToGrayscale(Color color)
        {
            int gray = (int)(color.R * 0.299 + color.G * 0.587 + color.B * 0.114);
            return Color.FromArgb(color.A, gray, gray, gray);
        }

        private void ApplyEffectInsideEllipse(Bitmap bmp, PointF center, float radiusX, float radiusY, Func<Color, Color> effect)
        {
            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    if (IsInsideEllipse(center, radiusX, radiusY, x, y))
                    {
                        Color originalColor = bmp.GetPixel(x, y);
                        Color newColor = effect(originalColor);
                        bmp.SetPixel(x, y, newColor);
                    }
                }
            }
        }

        private void DrawEllipseBorder(Bitmap bmp, PointF center, float radiusX, float radiusY, Color borderColor, int thickness)
        {
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen pen = new Pen(borderColor, thickness))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Center;
                g.DrawEllipse(pen, center.X - radiusX, center.Y - radiusY, radiusX * 2, radiusY * 2);
            }
        }

        private void buttonGrayCircle_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("Сначала загрузите изображение для редактирования!",
                               "Нет изображения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bitmap newBitmap = new Bitmap(currentBitmap);
            PointF center = new PointF(newBitmap.Width / 2f, newBitmap.Height / 2f);
            float radius = (float)numEllipseRadius.Value;

            ApplyEffectInsideEllipse(newBitmap, center, radius, radius, ConvertToGrayscale);

            currentBitmap = newBitmap;
            pictureBox1.Image = currentBitmap;

            labelInfo.Text = $"СТАТУС:\n• Применен эффект: серый эллипс\n• Радиус: {radius:F0} пикс.\n• Центр: ({center.X:F0}, {center.Y:F0})\n• Область внутри круга обесцвечена";
        }

        private void buttonDrawRed_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("Сначала загрузите изображение для редактирования!",
                               "Нет изображения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bitmap newBitmap = new Bitmap(currentBitmap);
            PointF center = new PointF(newBitmap.Width / 2f, newBitmap.Height / 2f);
            float radius = (float)numEllipseRadius.Value;

            DrawEllipseBorder(newBitmap, center, radius, radius, Color.Crimson, 4);

            currentBitmap = newBitmap;
            pictureBox1.Image = currentBitmap;

            labelInfo.Text = $"СТАТУС:\n• Применен эффект: красный контур\n• Радиус: {radius:F0} пикс.\n• Центр: ({center.X:F0}, {center.Y:F0})\n• Толщина линии: 4 пикс.\n• Цвет: Малиновый";
        }
        private void buttonSepia_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("Сначала загрузите изображение для редактирования!",
                               "Нет изображения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bitmap newBitmap = new Bitmap(currentBitmap);
            PointF center = new PointF(newBitmap.Width / 2f, newBitmap.Height / 2f);
            float radius = (float)numEllipseRadius.Value;

            ApplyEffectInsideEllipse(newBitmap, center, radius, radius, ConvertToSepia);

            currentBitmap = newBitmap;
            pictureBox1.Image = currentBitmap;

            labelInfo.Text = $"СТАТУС:\n• Применен эффект: СТАРИННАЯ СЕПИЯ\n• Радиус: {radius:F0} пикс.\n• Центр: ({center.X:F0}, {center.Y:F0})\n• Область внутри круга имеет теплый оттенок";
        }
        private void buttonNegative_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("Сначала загрузите изображение для редактирования!",
                               "Нет изображения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bitmap newBitmap = new Bitmap(currentBitmap);
            PointF center = new PointF(newBitmap.Width / 2f, newBitmap.Height / 2f);
            float radius = (float)numEllipseRadius.Value;

            ApplyEffectInsideEllipse(newBitmap, center, radius, radius, ConvertToNegative);

            currentBitmap = newBitmap;
            pictureBox1.Image = currentBitmap;

            labelInfo.Text = $"СТАТУС:\n• Применен эффект: ФОТОНЕГАТИВ\n• Радиус: {radius:F0} пикс.\n• Центр: ({center.X:F0}, {center.Y:F0})\n• Цвета внутри круга инвертированы";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            numEllipseRadius.Minimum = 10;
            numEllipseRadius.Maximum = 500;
            numEllipseRadius.Value = 100;
            numEllipseRadius.Increment = 5;
        }

        private void labelInfo_Click(object sender, EventArgs e)
        {

        }
    }
}