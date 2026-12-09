namespace MS.SalesTax.UI
{
    partial class frmTax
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
            lblPrice = new Label();
            txtPrice = new TextBox();
            btnCalc = new Button();
            lblTax = new Label();
            lblTaxCalc = new Label();
            lblPriceCalc = new Label();
            lblTotal = new Label();
            btnClear = new Button();
            btnExit = new Button();
            btnAbout = new Button();
            SuspendLayout();
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrice.Location = new Point(25, 43);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(102, 25);
            lblPrice.TabIndex = 0;
            lblPrice.Text = "Sales Price";
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(152, 35);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(196, 33);
            txtPrice.TabIndex = 1;
            txtPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // btnCalc
            // 
            btnCalc.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalc.Location = new Point(152, 88);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(196, 62);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "Calculate";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTax.Location = new Point(26, 183);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(87, 25);
            lblTax.TabIndex = 3;
            lblTax.Text = "Sales Tax";
            // 
            // lblTaxCalc
            // 
            lblTaxCalc.BorderStyle = BorderStyle.Fixed3D;
            lblTaxCalc.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTaxCalc.Location = new Point(152, 183);
            lblTaxCalc.Name = "lblTaxCalc";
            lblTaxCalc.RightToLeft = RightToLeft.Yes;
            lblTaxCalc.Size = new Size(196, 25);
            lblTaxCalc.TabIndex = 4;
            // 
            // lblPriceCalc
            // 
            lblPriceCalc.BorderStyle = BorderStyle.Fixed3D;
            lblPriceCalc.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPriceCalc.Location = new Point(152, 256);
            lblPriceCalc.Name = "lblPriceCalc";
            lblPriceCalc.RightToLeft = RightToLeft.Yes;
            lblPriceCalc.Size = new Size(196, 25);
            lblPriceCalc.TabIndex = 6;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(26, 256);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(99, 25);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total Price";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(399, 30);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(141, 38);
            btnClear.TabIndex = 7;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(399, 103);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(141, 38);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(399, 256);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(141, 25);
            btnAbout.TabIndex = 9;
            btnAbout.Text = "&About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // frmTax
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 334);
            Controls.Add(btnAbout);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(lblPriceCalc);
            Controls.Add(lblTotal);
            Controls.Add(lblTaxCalc);
            Controls.Add(lblTax);
            Controls.Add(btnCalc);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Name = "frmTax";
            Text = "Sales Tax Calculator";
            Load += frmTax_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrice;
        private TextBox txtPrice;
        private Button btnCalc;
        private Label lblTax;
        private Label lblTaxCalc;
        private Label lblPriceCalc;
        private Label lblTotal;
        private Button btnClear;
        private Button btnExit;
        private Button btnAbout;
    }
}
