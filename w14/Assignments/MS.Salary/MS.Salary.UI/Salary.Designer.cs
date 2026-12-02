namespace MS.Salary.UI
{
    partial class Salary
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
            lblNumDaysWorked = new Label();
            txtDays = new TextBox();
            lstOutput = new ListBox();
            lblEarned = new Label();
            lblTotal = new Label();
            btnCalc = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblNumDaysWorked
            // 
            lblNumDaysWorked.AutoSize = true;
            lblNumDaysWorked.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumDaysWorked.Location = new Point(97, 48);
            lblNumDaysWorked.Margin = new Padding(5, 0, 5, 0);
            lblNumDaysWorked.Name = "lblNumDaysWorked";
            lblNumDaysWorked.Size = new Size(218, 25);
            lblNumDaysWorked.TabIndex = 0;
            lblNumDaysWorked.Text = "Number of Days Worked";
            // 
            // txtDays
            // 
            txtDays.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDays.Location = new Point(464, 43);
            txtDays.Margin = new Padding(5);
            txtDays.Name = "txtDays";
            txtDays.Size = new Size(249, 33);
            txtDays.TabIndex = 1;
            txtDays.TextAlign = HorizontalAlignment.Right;
            // 
            // lstOutput
            // 
            lstOutput.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(76, 86);
            lstOutput.Margin = new Padding(5);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(716, 479);
            lstOutput.TabIndex = 2;
            // 
            // lblEarned
            // 
            lblEarned.AutoSize = true;
            lblEarned.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEarned.Location = new Point(130, 597);
            lblEarned.Margin = new Padding(5, 0, 5, 0);
            lblEarned.Name = "lblEarned";
            lblEarned.Size = new Size(150, 25);
            lblEarned.TabIndex = 3;
            lblEarned.Text = "Total Pay Earned";
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.White;
            lblTotal.BorderStyle = BorderStyle.Fixed3D;
            lblTotal.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(391, 596);
            lblTotal.Margin = new Padding(5, 0, 5, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(322, 43);
            lblTotal.TabIndex = 4;
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(76, 687);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(226, 91);
            btnCalc.TabIndex = 5;
            btnCalc.Text = "Calculate";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(321, 687);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(226, 91);
            btnClear.TabIndex = 6;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(566, 687);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(226, 91);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Salary
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 992);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalc);
            Controls.Add(lblTotal);
            Controls.Add(lblEarned);
            Controls.Add(lstOutput);
            Controls.Add(txtDays);
            Controls.Add(lblNumDaysWorked);
            Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "Salary";
            Text = "Earnings Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumDaysWorked;
        private TextBox txtDays;
        private ListBox lstOutput;
        private Label lblEarned;
        private Label lblTotal;
        private Button btnCalc;
        private Button btnClear;
        private Button btnExit;
    }
}
