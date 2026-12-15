namespace DotMatrixDataSender
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            B_Start = new Button();
            TB_input1 = new TextBox();
            TB_input2 = new TextBox();
            T_change = new System.Windows.Forms.Timer(components);
            NUD_interval = new NumericUpDown();
            B_End = new Button();
            TB_input4 = new TextBox();
            TB_input3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)NUD_interval).BeginInit();
            SuspendLayout();
            // 
            // B_Start
            // 
            B_Start.Location = new Point(12, 177);
            B_Start.Name = "B_Start";
            B_Start.Size = new Size(94, 29);
            B_Start.TabIndex = 0;
            B_Start.Text = "Start";
            B_Start.UseVisualStyleBackColor = true;
            B_Start.Click += B_Start_Click;
            // 
            // TB_input1
            // 
            TB_input1.AllowDrop = true;
            TB_input1.Location = new Point(12, 12);
            TB_input1.Name = "TB_input1";
            TB_input1.Size = new Size(776, 27);
            TB_input1.TabIndex = 1;
            TB_input1.DragDrop += TB_input1_DragDrop;
            TB_input1.DragEnter += TB_input1_DragEnter;
            // 
            // TB_input2
            // 
            TB_input2.AllowDrop = true;
            TB_input2.Location = new Point(12, 45);
            TB_input2.Name = "TB_input2";
            TB_input2.Size = new Size(776, 27);
            TB_input2.TabIndex = 2;
            TB_input2.DragDrop += TB_input2_DragDrop;
            TB_input2.DragEnter += TB_input2_DragEnter;
            // 
            // T_change
            // 
            T_change.Tick += T_change_Tick;
            // 
            // NUD_interval
            // 
            NUD_interval.Location = new Point(12, 144);
            NUD_interval.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            NUD_interval.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NUD_interval.Name = "NUD_interval";
            NUD_interval.Size = new Size(103, 27);
            NUD_interval.TabIndex = 3;
            NUD_interval.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // B_End
            // 
            B_End.Location = new Point(112, 177);
            B_End.Name = "B_End";
            B_End.Size = new Size(94, 29);
            B_End.TabIndex = 4;
            B_End.Text = "End";
            B_End.UseVisualStyleBackColor = true;
            B_End.Click += B_End_Click;
            // 
            // TB_input4
            // 
            TB_input4.AllowDrop = true;
            TB_input4.Location = new Point(12, 111);
            TB_input4.Name = "TB_input4";
            TB_input4.Size = new Size(776, 27);
            TB_input4.TabIndex = 6;
            TB_input4.DragDrop += TB_input4_DragDrop;
            TB_input4.DragEnter += TB_input4_DragEnter;
            // 
            // TB_input3
            // 
            TB_input3.AllowDrop = true;
            TB_input3.Location = new Point(12, 78);
            TB_input3.Name = "TB_input3";
            TB_input3.Size = new Size(776, 27);
            TB_input3.TabIndex = 5;
            TB_input3.DragDrop += TB_input3_DragDrop;
            TB_input3.DragEnter += TB_input3_DragEnter;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TB_input4);
            Controls.Add(TB_input3);
            Controls.Add(B_End);
            Controls.Add(NUD_interval);
            Controls.Add(TB_input2);
            Controls.Add(TB_input1);
            Controls.Add(B_Start);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)NUD_interval).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button B_Start;
        private TextBox TB_input1;
        private TextBox TB_input2;
        private System.Windows.Forms.Timer T_change;
        private NumericUpDown NUD_interval;
        private Button B_End;
        private TextBox TB_input4;
        private TextBox TB_input3;
    }
}