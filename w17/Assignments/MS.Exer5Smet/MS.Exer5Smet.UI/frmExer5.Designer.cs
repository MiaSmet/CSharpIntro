namespace MS.Exer5Smet.UI
{
    partial class frmExer5Form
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
            lblDriven = new Label();
            lblUsed = new Label();
            txtMiles = new TextBox();
            txtGallons = new TextBox();
            btnCalc = new Button();
            btnClear = new Button();
            btnExit = new Button();
            lblMPG = new Label();
            lblOutput = new Label();
            btnAbout = new Button();
            SuspendLayout();
            // 
            // lblDriven
            // 
            lblDriven.AutoSize = true;
            lblDriven.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDriven.Location = new Point(56, 45);
            lblDriven.Name = "lblDriven";
            lblDriven.Size = new Size(141, 31);
            lblDriven.TabIndex = 0;
            lblDriven.Text = "Miles Driven";
            // 
            // lblUsed
            // 
            lblUsed.AutoSize = true;
            lblUsed.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsed.Location = new Point(56, 102);
            lblUsed.Name = "lblUsed";
            lblUsed.Size = new Size(148, 31);
            lblUsed.TabIndex = 1;
            lblUsed.Text = "Gallons Used";
            // 
            // txtMiles
            // 
            txtMiles.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiles.Location = new Point(234, 45);
            txtMiles.Name = "txtMiles";
            txtMiles.Size = new Size(184, 34);
            txtMiles.TabIndex = 2;
            txtMiles.TextAlign = HorizontalAlignment.Right;
            txtMiles.TextChanged += txtMiles_TextChanged;
            // 
            // txtGallons
            // 
            txtGallons.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGallons.Location = new Point(234, 99);
            txtGallons.Name = "txtGallons";
            txtGallons.Size = new Size(184, 34);
            txtGallons.TabIndex = 3;
            txtGallons.TextAlign = HorizontalAlignment.Right;
            txtGallons.TextChanged += txtGallons_TextChanged;
            // 
            // btnCalc
            // 
            btnCalc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalc.Location = new Point(120, 177);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(155, 74);
            btnCalc.TabIndex = 4;
            btnCalc.Text = "Calculate";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(301, 177);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(155, 74);
            btnClear.TabIndex = 5;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(490, 177);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(155, 74);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblMPG
            // 
            lblMPG.AutoSize = true;
            lblMPG.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMPG.Location = new Point(188, 300);
            lblMPG.Name = "lblMPG";
            lblMPG.Size = new Size(159, 28);
            lblMPG.TabIndex = 7;
            lblMPG.Text = "Miles Per Gallon";
            // 
            // lblOutput
            // 
            lblOutput.BorderStyle = BorderStyle.Fixed3D;
            lblOutput.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOutput.Location = new Point(413, 299);
            lblOutput.Name = "lblOutput";
            lblOutput.RightToLeft = RightToLeft.Yes;
            lblOutput.Size = new Size(171, 28);
            lblOutput.TabIndex = 8;
            // 
            // btnAbout
            // 
            btnAbout.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAbout.Location = new Point(632, 314);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(152, 85);
            btnAbout.TabIndex = 9;
            btnAbout.Text = "&About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // frmExer5Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAbout);
            Controls.Add(lblOutput);
            Controls.Add(lblMPG);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalc);
            Controls.Add(txtGallons);
            Controls.Add(txtMiles);
            Controls.Add(lblUsed);
            Controls.Add(lblDriven);
            Name = "frmExer5Form";
            Text = "Exercise 5 - Miles per Gallon 2.0";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDriven;
        private Label lblUsed;
        private TextBox txtMiles;
        private TextBox txtGallons;
        private Button btnCalc;
        private Button btnClear;
        private Button btnExit;
        private Label lblMPG;
        private Label lblOutput;
        private Button btnAbout;
    }
}
