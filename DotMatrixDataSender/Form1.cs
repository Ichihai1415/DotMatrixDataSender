using System.Drawing.Imaging;
using System.IO.Ports;
using System.Text.Json.Nodes;

namespace DotMatrixDataSender
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            new Form2().Show();
        }

        const string PORT = "COM3";

        const int PANEL_WIDTH = 128;
        const int PANEL_HEIGHT = 32;

        static byte[] CreateFrame(string imagePath)
        {
            using Bitmap original = new Bitmap(imagePath);

            // 24bit RGBに変換
            using Bitmap bmp = new Bitmap(original.Width, original.Height, PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawImageUnscaled(original, 0, 0);
            }

            byte[] frame = new byte[2 + PANEL_WIDTH * PANEL_HEIGHT * 2];

            frame[0] = 0x55;
            frame[1] = 0xAA;

            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);

            BitmapData data = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            try
            {
                int stride = data.Stride;
                IntPtr scan0 = data.Scan0;

                int pos = 2;

                for (int y = 0; y < PANEL_HEIGHT; y++)
                {
                    for (int x = 0; x < PANEL_WIDTH; x++)
                    {
                        ushort color = 0;

                        if (x < bmp.Width && y < bmp.Height)
                        {
                            unsafe
                            {
                                byte* row = (byte*)scan0 + y * stride;

                                byte* pixel = row + x * 3;

                                byte b = pixel[0];
                                byte g = pixel[1];
                                byte r = pixel[2];

                                ushort r5 = (ushort)(r >> 3);
                                ushort g5 = (ushort)(g >> 3);
                                ushort b5 = (ushort)(b >> 3);

                                color = (ushort)(r5 | (g5 << 5) | (b5 << 10));
                            }
                        }

                        frame[pos++] = (byte)(color & 0xFF);
                        frame[pos++] = (byte)(color >> 8);
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(data);
            }

            return frame;
        }


        private void B_Send_Click(object sender, EventArgs e)
        {
            var frame = File.ReadAllBytes(TB_data.Text);
            Send(frame);
        }

        internal static void Send(byte[] frame)
        {
            using var serial = new SerialPort(PORT, 921600);
            serial.Open();
            serial.Write(frame, 0, frame.Length);
        }

        private void B_LoadImg_Click(object sender, EventArgs e)
        {
            var imagePath = TB_img.Text;

            // 既存の画像を解放
            var oldImage = PB.BackgroundImage;
            PB.BackgroundImage = null;
            oldImage?.Dispose();

            // Image.FromFileのファイルロックを回避するため、Bitmapにコピーする
            using (var loadedImage = Image.FromFile(imagePath))
            {
                PB.BackgroundImage = new Bitmap(loadedImage);
            }

            byte[] frame = CreateFrame(imagePath);

            var binPath = Path.ChangeExtension(imagePath, ".bin");
            TB_data.Text = binPath;

            File.WriteAllBytes(binPath, frame);
        }

        private void TB_img_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void TB_img_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                TB_img.Text = files[0];
            }
        }

        private void TB_data_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void TB_data_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                TB_data.Text = files[0];
            }
        }


        private static bool IsHalfWidth(char c)
        {
            // ASCII文字または半角カタカナ
            return c <= 0x007F ||
                   (c >= 0xFF61 && c <= 0xFF9F);
        }

        private void B_Draw_Click(object sender, EventArgs e)
        {
            const int fullWidth = 16;
            const int halfWidth = 8;
            const int cellHeight = 16;

            var img = new Bitmap(PANEL_WIDTH, PANEL_HEIGHT);

            var colorVs = TB_textC.Text.Split(',');
            var color = Color.FromArgb(
                int.Parse(colorVs[0]),
                int.Parse(colorVs[1]),
                int.Parse(colorVs[2]));

            using (var g = Graphics.FromImage(img))
            using (var font = new Font(
                "MS Gothic",
                cellHeight,
                FontStyle.Regular,
                GraphicsUnit.Pixel))
            using (var brush = new SolidBrush(color))
            using (var format = new StringFormat(StringFormat.GenericTypographic))
            {
                g.Clear(Color.Black);

                string text = TB_text.Text.Replace("\\n", "\n");

                int x = 0;
                int y = 0;

                foreach (char c in text)
                {
                    if (c == '\n')
                    {
                        x = 0;
                        y += cellHeight;
                        continue;
                    }

                    int charWidth = IsHalfWidth(c)
                        ? halfWidth
                        : fullWidth;

                    // 次の文字が収まらない場合は改行
                    if (x + charWidth > PANEL_WIDTH)
                    {
                        x = 0;
                        y += cellHeight;
                    }

                    if (y + cellHeight > PANEL_HEIGHT)
                    {
                        break;
                    }

                    g.DrawString(
                        c.ToString(),
                        font,
                        brush,
                        new RectangleF(x, y, charWidth, cellHeight),
                        format);

                    x += charWidth;
                }
            }

            Directory.CreateDirectory("imageGenerator");

            var imgPath =
                "imageGenerator\\" + DateTime.Now.ToString("yyyyMMddHHmmss-") + TB_text.Text.Replace("\\n", "_") + ".png";

            img.Save(imgPath, ImageFormat.Png);

            TB_img.Text = imgPath;
            B_LoadImg_Click(null, null);
        }
    }
}
