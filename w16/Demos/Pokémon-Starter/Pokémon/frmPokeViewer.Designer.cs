namespace Pokémon
{
    partial class frmPokeViewer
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
            txtSearch = new TextBox();
            btnSearch = new Button();
            picSprite = new PictureBox();
            panel1 = new Panel();
            lblAbilities = new Label();
            lblStats = new Label();
            lblTypes = new Label();
            lblName = new Label();
            lbxMoves = new ListBox();
            lblMoves = new Label();
            ((System.ComponentModel.ISupportInitialize)picSprite).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(50, 50, 50);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(20, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Enter Pokémon name or ID...";
            txtSearch.Size = new Size(270, 27);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(220, 50, 50);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(306, 20);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 34);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // picSprite
            // 
            picSprite.Location = new Point(20, 69);
            picSprite.Name = "picSprite";
            picSprite.Size = new Size(376, 171);
            picSprite.TabIndex = 2;
            picSprite.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(40, 40, 40);
            panel1.Controls.Add(lblAbilities);
            panel1.Controls.Add(lblStats);
            panel1.Controls.Add(lblTypes);
            panel1.Controls.Add(lblName);
            panel1.Location = new Point(20, 264);
            panel1.Name = "panel1";
            panel1.Size = new Size(376, 238);
            panel1.TabIndex = 3;
            // 
            // lblAbilities
            // 
            lblAbilities.Font = new Font("Segoe UI", 10F);
            lblAbilities.ForeColor = Color.FromArgb(200, 200, 200);
            lblAbilities.Location = new Point(193, 85);
            lblAbilities.Name = "lblAbilities";
            lblAbilities.Size = new Size(167, 143);
            lblAbilities.TabIndex = 3;
            // 
            // lblStats
            // 
            lblStats.Font = new Font("Segoe UI", 10F);
            lblStats.ForeColor = Color.FromArgb(200, 200, 200);
            lblStats.Location = new Point(20, 85);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(167, 143);
            lblStats.TabIndex = 2;
            // 
            // lblTypes
            // 
            lblTypes.Font = new Font("Segoe UI", 11F);
            lblTypes.ForeColor = Color.FromArgb(200, 200, 200);
            lblTypes.Location = new Point(6, 55);
            lblTypes.Name = "lblTypes";
            lblTypes.Size = new Size(367, 30);
            lblTypes.TabIndex = 1;
            lblTypes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(4, 10);
            lblName.Name = "lblName";
            lblName.Size = new Size(370, 40);
            lblName.TabIndex = 0;
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbxMoves
            // 
            lbxMoves.BackColor = Color.FromArgb(30, 30, 30);
            lbxMoves.ForeColor = Color.White;
            lbxMoves.FormattingEnabled = true;
            lbxMoves.Location = new Point(422, 78);
            lbxMoves.Name = "lbxMoves";
            lbxMoves.Size = new Size(341, 424);
            lbxMoves.TabIndex = 4;
            // 
            // lblMoves
            // 
            lblMoves.AutoSize = true;
            lblMoves.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblMoves.ForeColor = Color.White;
            lblMoves.Location = new Point(422, 43);
            lblMoves.Name = "lblMoves";
            lblMoves.Size = new Size(0, 32);
            lblMoves.TabIndex = 5;
            // 
            // frmPokeViewer
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(799, 532);
            Controls.Add(lblMoves);
            Controls.Add(lbxMoves);
            Controls.Add(panel1);
            Controls.Add(picSprite);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Name = "frmPokeViewer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PokéDexViewer";
            ((System.ComponentModel.ISupportInitialize)picSprite).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Button btnSearch;
        private PictureBox picSprite;
        private Panel panel1;
        private Label lblStats;
        private Label lblTypes;
        private Label lblName;
        private Label lblAbilities;
        private ListBox lbxMoves;
        private Label lblMoves;
    }
}
