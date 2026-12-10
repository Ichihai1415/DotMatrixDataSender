using System.Drawing.Imaging;
using System.IO.Ports;

namespace DotMatrixDataSender
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        const string PORT = "COM7";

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
            using SerialPort serial = new SerialPort(PORT, 921600);
            serial.Open();
            serial.Write(frame, 0, frame.Length);
        }

        private void B_LoadImg_Click(object sender, EventArgs e)
        {
            var imagePath = TB_img.Text;
            PB.BackgroundImage = Image.FromFile(imagePath);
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
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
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
    }
}
