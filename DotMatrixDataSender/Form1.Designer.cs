namespace DotMatrixDataSender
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
            B_Send = new Button();
            PB = new PictureBox();
            B_LoadImg = new Button();
            L_1 = new Label();
            label1 = new Label();
            TB_img = new TextBox();
            TB_data = new TextBox();
            TB_text = new TextBox();
            label2 = new Label();
            B_Draw = new Button();
            TB_textC = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)PB).BeginInit();
            SuspendLayout();
            // 
            // B_Send
            // 
            B_Send.Location = new Point(815, 553);
            B_Send.Margin = new Padding(3, 4, 3, 4);
            B_Send.Name = "B_Send";
            B_Send.Size = new Size(86, 31);
            B_Send.TabIndex = 0;
            B_Send.Text = "Send";
            B_Send.UseVisualStyleBackColor = true;
            B_Send.Click += B_Send_Click;
            // 
            // PB
            // 
            PB.BackgroundImageLayout = ImageLayout.Zoom;
            PB.Location = new Point(0, 0);
            PB.Margin = new Padding(3, 4, 3, 4);
            PB.Name = "PB";
            PB.Size = new Size(914, 533);
            PB.TabIndex = 1;
            PB.TabStop = false;
            // 
            // B_LoadImg
            // 
            B_LoadImg.Location = new Point(358, 553);
            B_LoadImg.Margin = new Padding(3, 4, 3, 4);
            B_LoadImg.Name = "B_LoadImg";
            B_LoadImg.Size = new Size(86, 31);
            B_LoadImg.TabIndex = 2;
            B_LoadImg.Text = "Load";
            B_LoadImg.UseVisualStyleBackColor = true;
            B_LoadImg.Click += B_LoadImg_Click;
            // 
            // L_1
            // 
            L_1.AutoSize = true;
            L_1.Location = new Point(14, 559);
            L_1.Name = "L_1";
            L_1.Size = new Size(54, 20);
            L_1.TabIndex = 3;
            L_1.Text = "Image:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(471, 559);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 4;
            label1.Text = "DotData:";
            // 
            // TB_img
            // 
            TB_img.AllowDrop = true;
            TB_img.Location = new Point(69, 553);
            TB_img.Margin = new Padding(3, 4, 3, 4);
            TB_img.Name = "TB_img";
            TB_img.Size = new Size(282, 27);
            TB_img.TabIndex = 5;
            TB_img.DragDrop += TB_img_DragDrop;
            TB_img.DragEnter += TB_img_DragEnter;
            // 
            // TB_data
            // 
            TB_data.AllowDrop = true;
            TB_data.Location = new Point(538, 553);
            TB_data.Margin = new Padding(3, 4, 3, 4);
            TB_data.Name = "TB_data";
            TB_data.Size = new Size(269, 27);
            TB_data.TabIndex = 6;
            TB_data.DragDrop += TB_data_DragDrop;
            TB_data.DragEnter += TB_data_DragEnter;
            // 
            // TB_text
            // 
            TB_text.AllowDrop = true;
            TB_text.Location = new Point(58, 593);
            TB_text.Margin = new Padding(3, 4, 3, 4);
            TB_text.Name = "TB_text";
            TB_text.Size = new Size(563, 27);
            TB_text.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 600);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 8;
            label2.Text = "Text:";
            // 
            // B_Draw
            // 
            B_Draw.Location = new Point(815, 589);
            B_Draw.Margin = new Padding(3, 4, 3, 4);
            B_Draw.Name = "B_Draw";
            B_Draw.Size = new Size(86, 31);
            B_Draw.TabIndex = 9;
            B_Draw.Text = "Draw";
            B_Draw.UseVisualStyleBackColor = true;
            B_Draw.Click += B_Draw_Click;
            // 
            // TB_textC
            // 
            TB_textC.AllowDrop = true;
            TB_textC.Location = new Point(707, 593);
            TB_textC.Margin = new Padding(3, 4, 3, 4);
            TB_textC.Name = "TB_textC";
            TB_textC.Size = new Size(100, 27);
            TB_textC.TabIndex = 10;
            TB_textC.Text = "255,255,255";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(627, 596);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 11;
            label3.Text = "TextColor:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 650);
            Controls.Add(label3);
            Controls.Add(TB_textC);
            Controls.Add(B_Draw);
            Controls.Add(label2);
            Controls.Add(TB_text);
            Controls.Add(TB_data);
            Controls.Add(TB_img);
            Controls.Add(label1);
            Controls.Add(L_1);
            Controls.Add(B_LoadImg);
            Controls.Add(PB);
            Controls.Add(B_Send);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "DotMatrixDataSender";
            ((System.ComponentModel.ISupportInitialize)PB).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button B_Send;
        private PictureBox PB;
        private Button B_LoadImg;
        private Label L_1;
        private Label label1;
        private TextBox TB_img;
        private TextBox TB_data;
        private TextBox TB_text;
        private Label label2;
        private Button B_Draw;
        private TextBox TB_textC;
        private Label label3;
    }
}
