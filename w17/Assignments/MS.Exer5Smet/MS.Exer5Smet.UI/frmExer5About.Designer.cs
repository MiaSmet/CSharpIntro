namespace MS.Exer5Smet.UI
{
    partial class frmExer5About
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmExer5About));
            lblName = new Label();
            lblVersion = new Label();
            lblDate = new Label();
            pictureBox1 = new PictureBox();
            lblWritten = new Label();
            btnOK = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(28, 25);
            lblName.Name = "lblName";
            lblName.Size = new Size(226, 28);
            lblName.TabIndex = 0;
            lblName.Text = "Developed by: Mia Smet";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVersion.Location = new Point(28, 62);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(122, 28);
            lblVersion.TabIndex = 1;
            lblVersion.Text = "Version 2.0.0";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(28, 215);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(181, 28);
            lblDate.TabIndex = 2;
            lblDate.Text = "December 16, 2026";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(397, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(350, 124);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // lblWritten
            // 
            lblWritten.AutoSize = true;
            lblWritten.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWritten.Location = new Point(233, 281);
            lblWritten.Name = "lblWritten";
            lblWritten.Size = new Size(229, 28);
            lblWritten.TabIndex = 4;
            lblWritten.Text = "Written for C# Intro class";
            // 
            // btnOK
            // 
            btnOK.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOK.Location = new Point(597, 233);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(182, 100);
            btnOK.TabIndex = 5;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // frmExer5About
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOK);
            Controls.Add(lblWritten);
            Controls.Add(pictureBox1);
            Controls.Add(lblDate);
            Controls.Add(lblVersion);
            Controls.Add(lblName);
            Name = "frmExer5About";
            Text = "About - Miles per Gallon";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblVersion;
        private Label lblDate;
        private PictureBox pictureBox1;
        private Label lblWritten;
        private Button btnOK;
    }
}