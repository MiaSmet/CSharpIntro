namespace MS.SalesTax.UI
{
    partial class frmAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAbout));
            picAbout = new PictureBox();
            lblTitle = new Label();
            lblVersion = new Label();
            lblName = new Label();
            lblDue = new Label();
            label1 = new Label();
            btnOK = new Button();
            ((System.ComponentModel.ISupportInitialize)picAbout).BeginInit();
            SuspendLayout();
            // 
            // picAbout
            // 
            picAbout.Image = (Image)resources.GetObject("picAbout.Image");
            picAbout.Location = new Point(12, 12);
            picAbout.Name = "picAbout";
            picAbout.Size = new Size(199, 399);
            picAbout.SizeMode = PictureBoxSizeMode.StretchImage;
            picAbout.TabIndex = 0;
            picAbout.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(345, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(244, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Assignment 10: Sales Tax";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVersion.Location = new Point(402, 42);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(132, 25);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "Version 1.0.0.0";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(430, 67);
            lblName.Name = "lblName";
            lblName.Size = new Size(76, 21);
            lblName.TabIndex = 3;
            lblName.Text = "Mia Smet";
            // 
            // lblDue
            // 
            lblDue.AutoSize = true;
            lblDue.Location = new Point(430, 88);
            lblDue.Name = "lblDue";
            lblDue.Size = new Size(77, 15);
            lblDue.TabIndex = 4;
            lblDue.Text = "Due 12/13/26";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(318, 229);
            label1.Name = "label1";
            label1.Size = new Size(340, 25);
            label1.TabIndex = 5;
            label1.Text = "This application calculates 5% sales tax";
            // 
            // btnOK
            // 
            btnOK.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOK.Location = new Point(603, 382);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(169, 52);
            btnOK.TabIndex = 6;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // About
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOK);
            Controls.Add(label1);
            Controls.Add(lblDue);
            Controls.Add(lblName);
            Controls.Add(lblVersion);
            Controls.Add(lblTitle);
            Controls.Add(picAbout);
            Name = "About";
            Text = "About";
            ((System.ComponentModel.ISupportInitialize)picAbout).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picAbout;
        private Label lblTitle;
        private Label lblVersion;
        private Label lblName;
        private Label lblDue;
        private Label label1;
        private Button btnOK;
    }
}