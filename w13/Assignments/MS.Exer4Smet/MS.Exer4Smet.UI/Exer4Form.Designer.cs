namespace MS.Exer4Smet.UI
{
    partial class Exer4Form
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
            lblCPC = new Label();
            txtInput = new TextBox();
            btnCalc = new Button();
            btnClear = new Button();
            btnExit = new Button();
            lstOutput = new ListBox();
            SuspendLayout();
            // 
            // lblCPC
            // 
            lblCPC.AutoSize = true;
            lblCPC.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCPC.Location = new Point(199, 54);
            lblCPC.Margin = new Padding(4, 0, 4, 0);
            lblCPC.Name = "lblCPC";
            lblCPC.Size = new Size(114, 21);
            lblCPC.TabIndex = 0;
            lblCPC.Text = "Cost per Credit";
            // 
            // txtInput
            // 
            txtInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInput.Location = new Point(364, 51);
            txtInput.Margin = new Padding(4);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(162, 29);
            txtInput.TabIndex = 1;
            txtInput.TextChanged += txtInput_TextChanged;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(71, 148);
            btnCalc.Margin = new Padding(4);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(171, 79);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "Calculate";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(281, 148);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(187, 79);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(515, 148);
            btnExit.Margin = new Padding(4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(197, 79);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(71, 255);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(641, 340);
            lstOutput.TabIndex = 5;
            // 
            // Exer4Form
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(752, 630);
            Controls.Add(lstOutput);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalc);
            Controls.Add(txtInput);
            Controls.Add(lblCPC);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Exer4Form";
            Text = "Exercise 4 ~ Using Loops to Calculate Tuition";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCPC;
        private TextBox txtInput;
        private Button btnCalc;
        private Button btnClear;
        private Button btnExit;
        private ListBox lstOutput;
    }
}
