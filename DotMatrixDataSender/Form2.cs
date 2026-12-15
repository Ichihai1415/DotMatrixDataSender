namespace DotMatrixDataSender
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        int displayNum = 1;

        private void T_change_Tick(object sender, EventArgs e)
        {
            var file = "";
            while (file == "")
            {
                file = displayNum switch
                {
                    1 => TB_input1.Text,
                    2 => TB_input2.Text,
                    3 => TB_input3.Text,
                    4 => TB_input4.Text,
                    _ => throw new Exception("Invalid displayNum")
                };
                displayNum++;
                if (displayNum > 4)
                    displayNum = 1;
            }
            Form1.Send(File.ReadAllBytes(file));
        }

        private void B_Start_Click(object sender, EventArgs e)
        {
            displayNum = 1;
            T_change.Interval = (int)NUD_interval.Value;
            T_change.Enabled = true;
            T_change.Start();
        }

        private void B_End_Click(object sender, EventArgs e)
        {
            T_change.Stop();
            T_change.Enabled = false;
        }


        private void TB_input1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void TB_input1_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
                TB_input1.Text = files[0];
        }

        private void TB_input2_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void TB_input2_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
                TB_input2.Text = files[0];
        }

        private void TB_input3_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void TB_input3_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
                TB_input3.Text = files[0];
        }

        private void TB_input4_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void TB_input4_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
                TB_input4.Text = files[0];
        }
    }
}
