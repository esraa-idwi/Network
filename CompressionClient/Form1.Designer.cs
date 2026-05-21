namespace CompressionClient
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
            btnChoose = new Button();
            btnSend = new Button();
            lblFile = new Label();
            progressBar1 = new ProgressBar();
            openFileDialog1 = new OpenFileDialog();
            SuspendLayout();
            // 
            // btnChoose
            // 
            btnChoose.Location = new Point(445, 203);
            btnChoose.Name = "btnChoose";
            btnChoose.Size = new Size(94, 29);
            btnChoose.TabIndex = 0;
            btnChoose.Text = "choose";
            btnChoose.UseVisualStyleBackColor = true;
            btnChoose.Click += button1_Click;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(173, 203);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 1;
            btnSend.Text = "send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // lblFile
            // 
            lblFile.AutoSize = true;
            lblFile.Location = new Point(202, 83);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(121, 20);
            lblFile.TabIndex = 2;
            lblFile.Text = " No file selected ";
            lblFile.Click += lblFile_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(202, 121);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(307, 16);
            progressBar1.TabIndex = 3;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(665, 450);
            Controls.Add(progressBar1);
            Controls.Add(lblFile);
            Controls.Add(btnSend);
            Controls.Add(btnChoose);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnChoose;
        private Button btnSend;
        private Label lblFile;
        private ProgressBar progressBar1;
        private OpenFileDialog openFileDialog1;
    }
}
