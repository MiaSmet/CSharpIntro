namespace MS.SalesTax.UI
{
    partial class frmIntro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIntro));
            picCalculator = new PictureBox();
            lblIntroTitle = new Label();
            lblIntroDesc = new Label();
            lblContinue = new Label();
            btnCont = new Button();
            ((System.ComponentModel.ISupportInitialize)picCalculator).BeginInit();
            SuspendLayout();
            // 
            // picCalculator
            // 
            picCalculator.Image = (Image)resources.GetObject("picCalculator.Image");
            picCalculator.Location = new Point(82, 16);
            picCalculator.Margin = new Padding(3, 4, 3, 4);
            picCalculator.Name = "picCalculator";
            picCalculator.Size = new Size(344, 227);
            picCalculator.SizeMode = PictureBoxSizeMode.StretchImage;
            picCalculator.TabIndex = 0;
            picCalculator.TabStop = false;
            // 
            // lblIntroTitle
            // 
            lblIntroTitle.AutoSize = true;
            lblIntroTitle.Location = new Point(51, 267);
            lblIntroTitle.Name = "lblIntroTitle";
            lblIntroTitle.Size = new Size(139, 20);
            lblIntroTitle.TabIndex = 1;
            lblIntroTitle.Text = "Sales Tax Calculator";
            // 
            // lblIntroDesc
            // 
            lblIntroDesc.AutoSize = true;
            lblIntroDesc.Location = new Point(53, 307);
            lblIntroDesc.Name = "lblIntroDesc";
            lblIntroDesc.Size = new Size(481, 20);
            lblIntroDesc.TabIndex = 2;
            lblIntroDesc.Text = "You can use this program to calculate sales tax and final price on a sale.";
            // 
            // lblContinue
            // 
            lblContinue.AutoSize = true;
            lblContinue.Location = new Point(53, 360);
            lblContinue.Name = "lblContinue";
            lblContinue.Size = new Size(187, 20);
            lblContinue.TabIndex = 3;
            lblContinue.Text = "Please click OK to continue";
            // 
            // btnCont
            // 
            btnCont.Location = new Point(150, 436);
            btnCont.Margin = new Padding(3, 4, 3, 4);
            btnCont.Name = "btnCont";
            btnCont.Size = new Size(206, 79);
            btnCont.TabIndex = 4;
            btnCont.Text = "OK";
            btnCont.UseVisualStyleBackColor = true;
            btnCont.Click += btnCont_Click;
            // 
            // frmIntro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 600);
            Controls.Add(btnCont);
            Controls.Add(lblContinue);
            Controls.Add(lblIntroDesc);
            Controls.Add(lblIntroTitle);
            Controls.Add(picCalculator);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmIntro";
            Text = "Sales Tax Calculator";
            Shown += frmIntro_Shown;
            ((System.ComponentModel.ISupportInitialize)picCalculator).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picCalculator;
        private Label lblIntroTitle;
        private Label lblIntroDesc;
        private Label lblContinue;
        private Button btnCont;
    }
}