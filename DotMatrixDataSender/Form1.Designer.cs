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
            ((System.ComponentModel.ISupportInitialize)PB).BeginInit();
            SuspendLayout();
            // 
            // B_Send
            // 
            B_Send.Location = new Point(713, 415);
            B_Send.Name = "B_Send";
            B_Send.Size = new Size(75, 23);
            B_Send.TabIndex = 0;
            B_Send.Text = "Send";
            B_Send.UseVisualStyleBackColor = true;
            B_Send.Click += B_Send_Click;
            // 
            // PB
            // 
            PB.BackgroundImageLayout = ImageLayout.Zoom;
            PB.Location = new Point(0, 0);
            PB.Name = "PB";
            PB.Size = new Size(800, 400);
            PB.TabIndex = 1;
            PB.TabStop = false;
            // 
            // B_LoadImg
            // 
            B_LoadImg.Location = new Point(313, 415);
            B_LoadImg.Name = "B_LoadImg";
            B_LoadImg.Size = new Size(75, 23);
            B_LoadImg.TabIndex = 2;
            B_LoadImg.Text = "Load";
            B_LoadImg.UseVisualStyleBackColor = true;
            B_LoadImg.Click += B_LoadImg_Click;
            // 
            // L_1
            // 
            L_1.AutoSize = true;
            L_1.Location = new Point(12, 419);
            L_1.Name = "L_1";
            L_1.Size = new Size(42, 15);
            L_1.TabIndex = 3;
            L_1.Text = "Image:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(412, 419);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 4;
            label1.Text = "DotData:";
            // 
            // TB_img
            // 
            TB_img.AllowDrop = true;
            TB_img.Location = new Point(60, 415);
            TB_img.Name = "TB_img";
            TB_img.Size = new Size(247, 23);
            TB_img.TabIndex = 5;
            TB_img.DragDrop += TB_img_DragDrop;
            TB_img.DragEnter += TB_img_DragEnter;
            // 
            // TB_data
            // 
            TB_data.AllowDrop = true;
            TB_data.Location = new Point(471, 415);
            TB_data.Name = "TB_data";
            TB_data.Size = new Size(236, 23);
            TB_data.TabIndex = 6;
            TB_data.DragDrop += TB_data_DragDrop;
            TB_data.DragEnter += TB_data_DragEnter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TB_data);
            Controls.Add(TB_img);
            Controls.Add(label1);
            Controls.Add(L_1);
            Controls.Add(B_LoadImg);
            Controls.Add(PB);
            Controls.Add(B_Send);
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
    }
}
