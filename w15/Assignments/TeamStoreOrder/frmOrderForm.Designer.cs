namespace TeamStoreOrder
{
    partial class frmOrderForm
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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newOrderToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            grpCustomer = new GroupBox();
            chkMember = new CheckBox();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtName = new TextBox();
            lblName = new Label();
            grpProduct = new GroupBox();
            grpSizes = new GroupBox();
            rdoMed = new RadioButton();
            rdoXL = new RadioButton();
            rdoLarge = new RadioButton();
            rdoSmall = new RadioButton();
            btnAdd = new Button();
            txtQuantity = new TextBox();
            lblQuantity = new Label();
            lblPriceValue = new Label();
            lblPrice = new Label();
            cboProduct = new ComboBox();
            lblProduct = new Label();
            grpCart = new GroupBox();
            btnClear = new Button();
            btnRemove = new Button();
            lstCart = new ListBox();
            grpSummary = new GroupBox();
            lblTotalValue = new Label();
            lblTotal = new Label();
            lblTaxValue = new Label();
            lblTax = new Label();
            lblShippingValue = new Label();
            lblShipping = new Label();
            lblDiscountValue = new Label();
            lblDiscount = new Label();
            lblSubtotalValue = new Label();
            lblSubtotal = new Label();
            grpReceipt = new GroupBox();
            btnPlaceOrder = new Button();
            txtReceipt = new TextBox();
            statusStrip1 = new StatusStrip();
            lblStatusItems = new ToolStripStatusLabel();
            lblStatusOrders = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            grpCustomer.SuspendLayout();
            grpProduct.SuspendLayout();
            grpSizes.SuspendLayout();
            grpCart.SuspendLayout();
            grpSummary.SuspendLayout();
            grpReceipt.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(896, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newOrderToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // newOrderToolStripMenuItem
            // 
            newOrderToolStripMenuItem.Name = "newOrderToolStripMenuItem";
            newOrderToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newOrderToolStripMenuItem.Size = new Size(174, 22);
            newOrderToolStripMenuItem.Text = "&New Order";
            newOrderToolStripMenuItem.Click += newOrderToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(171, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(174, 22);
            exitToolStripMenuItem.Text = "E&xit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(107, 22);
            aboutToolStripMenuItem.Text = "&About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // grpCustomer
            // 
            grpCustomer.Controls.Add(chkMember);
            grpCustomer.Controls.Add(txtEmail);
            grpCustomer.Controls.Add(lblEmail);
            grpCustomer.Controls.Add(txtName);
            grpCustomer.Controls.Add(lblName);
            grpCustomer.Location = new Point(12, 32);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(280, 135);
            grpCustomer.TabIndex = 1;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "Customer";
            // 
            // chkMember
            // 
            chkMember.AutoSize = true;
            chkMember.Location = new Point(85, 96);
            chkMember.Name = "chkMember";
            chkMember.Size = new Size(150, 19);
            chkMember.TabIndex = 4;
            chkMember.Text = "Club member (10% off)";
            chkMember.UseVisualStyleBackColor = true;
            chkMember.CheckedChanged += chkMember_CheckedChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(85, 59);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(180, 23);
            txtEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 62);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            // 
            // txtName
            // 
            txtName.Location = new Point(85, 25);
            txtName.Name = "txtName";
            txtName.Size = new Size(180, 23);
            txtName.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(15, 28);
            lblName.Name = "lblName";
            lblName.Size = new Size(42, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Name:";
            // 
            // grpProduct
            // 
            grpProduct.Controls.Add(grpSizes);
            grpProduct.Controls.Add(btnAdd);
            grpProduct.Controls.Add(txtQuantity);
            grpProduct.Controls.Add(lblQuantity);
            grpProduct.Controls.Add(lblPriceValue);
            grpProduct.Controls.Add(lblPrice);
            grpProduct.Controls.Add(cboProduct);
            grpProduct.Controls.Add(lblProduct);
            grpProduct.Location = new Point(12, 177);
            grpProduct.Name = "grpProduct";
            grpProduct.Size = new Size(280, 200);
            grpProduct.TabIndex = 2;
            grpProduct.TabStop = false;
            grpProduct.Text = "Add a Product";
            // 
            // grpSizes
            // 
            grpSizes.Controls.Add(rdoMed);
            grpSizes.Controls.Add(rdoXL);
            grpSizes.Controls.Add(rdoLarge);
            grpSizes.Controls.Add(rdoSmall);
            grpSizes.Location = new Point(6, 86);
            grpSizes.Name = "grpSizes";
            grpSizes.Size = new Size(244, 37);
            grpSizes.TabIndex = 4;
            grpSizes.TabStop = false;
            grpSizes.Text = "Size:";
            // 
            // rdoMed
            // 
            rdoMed.AutoSize = true;
            rdoMed.Location = new Point(77, 15);
            rdoMed.Name = "rdoMed";
            rdoMed.Size = new Size(36, 19);
            rdoMed.TabIndex = 1;
            rdoMed.Text = "M";
            rdoMed.UseVisualStyleBackColor = true;
            // 
            // rdoXL
            // 
            rdoXL.AutoSize = true;
            rdoXL.Location = new Point(196, 15);
            rdoXL.Name = "rdoXL";
            rdoXL.Size = new Size(38, 19);
            rdoXL.TabIndex = 3;
            rdoXL.Text = "XL";
            rdoXL.UseVisualStyleBackColor = true;
            // 
            // rdoLarge
            // 
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(143, 15);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(31, 19);
            rdoLarge.TabIndex = 2;
            rdoLarge.Text = "L";
            rdoLarge.UseVisualStyleBackColor = true;
            // 
            // rdoSmall
            // 
            rdoSmall.AutoSize = true;
            rdoSmall.Location = new Point(9, 15);
            rdoSmall.Name = "rdoSmall";
            rdoSmall.Size = new Size(31, 19);
            rdoSmall.TabIndex = 0;
            rdoSmall.Text = "S";
            rdoSmall.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(85, 160);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(180, 30);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "&Add to Cart";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(85, 129);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(60, 23);
            txtQuantity.TabIndex = 6;
            txtQuantity.Text = "1";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(15, 132);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(56, 15);
            lblQuantity.TabIndex = 5;
            lblQuantity.Text = "Quantity:";
            // 
            // lblPriceValue
            // 
            lblPriceValue.AutoSize = true;
            lblPriceValue.Location = new Point(85, 64);
            lblPriceValue.Name = "lblPriceValue";
            lblPriceValue.Size = new Size(34, 15);
            lblPriceValue.TabIndex = 3;
            lblPriceValue.Text = "$0.00";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 64);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(36, 15);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Price:";
            // 
            // cboProduct
            // 
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduct.FormattingEnabled = true;
            cboProduct.Location = new Point(85, 27);
            cboProduct.Name = "cboProduct";
            cboProduct.Size = new Size(180, 23);
            cboProduct.TabIndex = 1;
            cboProduct.SelectedIndexChanged += cboProduct_SelectedIndexChanged;
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(15, 30);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(52, 15);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "Product:";
            // 
            // grpCart
            // 
            grpCart.Controls.Add(btnClear);
            grpCart.Controls.Add(btnRemove);
            grpCart.Controls.Add(lstCart);
            grpCart.Location = new Point(305, 32);
            grpCart.Name = "grpCart";
            grpCart.Size = new Size(300, 345);
            grpCart.TabIndex = 3;
            grpCart.TabStop = false;
            grpCart.Text = "Cart";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(155, 300);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 30);
            btnClear.TabIndex = 2;
            btnClear.Text = "&Clear Cart";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(15, 300);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(130, 30);
            btnRemove.TabIndex = 1;
            btnRemove.Text = "&Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lstCart
            // 
            lstCart.FormattingEnabled = true;
            lstCart.Location = new Point(15, 25);
            lstCart.Name = "lstCart";
            lstCart.Size = new Size(270, 259);
            lstCart.TabIndex = 0;
            // 
            // grpSummary
            // 
            grpSummary.Controls.Add(lblTotalValue);
            grpSummary.Controls.Add(lblTotal);
            grpSummary.Controls.Add(lblTaxValue);
            grpSummary.Controls.Add(lblTax);
            grpSummary.Controls.Add(lblShippingValue);
            grpSummary.Controls.Add(lblShipping);
            grpSummary.Controls.Add(lblDiscountValue);
            grpSummary.Controls.Add(lblDiscount);
            grpSummary.Controls.Add(lblSubtotalValue);
            grpSummary.Controls.Add(lblSubtotal);
            grpSummary.Location = new Point(12, 387);
            grpSummary.Name = "grpSummary";
            grpSummary.Size = new Size(593, 130);
            grpSummary.TabIndex = 4;
            grpSummary.TabStop = false;
            grpSummary.Text = "Order Summary";
            // 
            // lblTotalValue
            // 
            lblTotalValue.Location = new Point(420, 69);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(150, 20);
            lblTotalValue.TabIndex = 9;
            lblTotalValue.Text = "$0.00";
            lblTotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(310, 72);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(36, 15);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "Total:";
            // 
            // lblTaxValue
            // 
            lblTaxValue.Location = new Point(420, 25);
            lblTaxValue.Name = "lblTaxValue";
            lblTaxValue.Size = new Size(150, 20);
            lblTaxValue.TabIndex = 7;
            lblTaxValue.Text = "$0.00";
            lblTaxValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Location = new Point(310, 28);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(63, 15);
            lblTax.TabIndex = 6;
            lblTax.Text = "Tax (5.5%):";
            // 
            // lblShippingValue
            // 
            lblShippingValue.Location = new Point(140, 85);
            lblShippingValue.Name = "lblShippingValue";
            lblShippingValue.Size = new Size(100, 20);
            lblShippingValue.TabIndex = 5;
            lblShippingValue.Text = "FREE";
            lblShippingValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblShipping
            // 
            lblShipping.AutoSize = true;
            lblShipping.Location = new Point(15, 88);
            lblShipping.Name = "lblShipping";
            lblShipping.Size = new Size(57, 15);
            lblShipping.TabIndex = 4;
            lblShipping.Text = "Shipping:";
            // 
            // lblDiscountValue
            // 
            lblDiscountValue.Location = new Point(140, 55);
            lblDiscountValue.Name = "lblDiscountValue";
            lblDiscountValue.Size = new Size(100, 20);
            lblDiscountValue.TabIndex = 3;
            lblDiscountValue.Text = "-$0.00";
            lblDiscountValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(15, 58);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(104, 15);
            lblDiscount.TabIndex = 2;
            lblDiscount.Text = "Member discount:";
            // 
            // lblSubtotalValue
            // 
            lblSubtotalValue.Location = new Point(140, 25);
            lblSubtotalValue.Name = "lblSubtotalValue";
            lblSubtotalValue.Size = new Size(100, 20);
            lblSubtotalValue.TabIndex = 1;
            lblSubtotalValue.Text = "$0.00";
            lblSubtotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(15, 28);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(54, 15);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal:";
            // 
            // grpReceipt
            // 
            grpReceipt.Controls.Add(btnPlaceOrder);
            grpReceipt.Controls.Add(txtReceipt);
            grpReceipt.Location = new Point(618, 32);
            grpReceipt.Name = "grpReceipt";
            grpReceipt.Size = new Size(266, 485);
            grpReceipt.TabIndex = 5;
            grpReceipt.TabStop = false;
            grpReceipt.Text = "Receipt";
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPlaceOrder.Location = new Point(15, 435);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(236, 38);
            btnPlaceOrder.TabIndex = 1;
            btnPlaceOrder.Text = "&Place Order";
            btnPlaceOrder.UseVisualStyleBackColor = true;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // txtReceipt
            // 
            txtReceipt.BackColor = Color.White;
            txtReceipt.Font = new Font("Consolas", 9F);
            txtReceipt.Location = new Point(15, 25);
            txtReceipt.Multiline = true;
            txtReceipt.Name = "txtReceipt";
            txtReceipt.ReadOnly = true;
            txtReceipt.ScrollBars = ScrollBars.Vertical;
            txtReceipt.Size = new Size(236, 400);
            txtReceipt.TabIndex = 0;
            txtReceipt.TabStop = false;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatusItems, lblStatusOrders });
            statusStrip1.Location = new Point(0, 530);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(896, 22);
            statusStrip1.TabIndex = 6;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatusItems
            // 
            lblStatusItems.Name = "lblStatusItems";
            lblStatusItems.Size = new Size(84, 17);
            lblStatusItems.Text = "Items in cart: 0";
            // 
            // lblStatusOrders
            // 
            lblStatusOrders.Name = "lblStatusOrders";
            lblStatusOrders.Size = new Size(797, 17);
            lblStatusOrders.Spring = true;
            lblStatusOrders.Text = "Orders placed: 0";
            lblStatusOrders.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmOrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 552);
            Controls.Add(statusStrip1);
            Controls.Add(grpReceipt);
            Controls.Add(grpSummary);
            Controls.Add(grpCart);
            Controls.Add(grpProduct);
            Controls.Add(grpCustomer);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "frmOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fox Valley FC Team Store - Order Entry";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpProduct.ResumeLayout(false);
            grpProduct.PerformLayout();
            grpSizes.ResumeLayout(false);
            grpSizes.PerformLayout();
            grpCart.ResumeLayout(false);
            grpSummary.ResumeLayout(false);
            grpSummary.PerformLayout();
            grpReceipt.ResumeLayout(false);
            grpReceipt.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newOrderToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private GroupBox grpCustomer;
        private CheckBox chkMember;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtName;
        private Label lblName;
        private GroupBox grpProduct;
        private Button btnAdd;
        private TextBox txtQuantity;
        private Label lblQuantity;
        private Label lblPriceValue;
        private Label lblPrice;
        private ComboBox cboProduct;
        private Label lblProduct;
        private GroupBox grpCart;
        private Button btnClear;
        private Button btnRemove;
        private ListBox lstCart;
        private GroupBox grpSummary;
        private Label lblTotalValue;
        private Label lblTotal;
        private Label lblTaxValue;
        private Label lblTax;
        private Label lblShippingValue;
        private Label lblShipping;
        private Label lblDiscountValue;
        private Label lblDiscount;
        private Label lblSubtotalValue;
        private Label lblSubtotal;
        private GroupBox grpReceipt;
        private Button btnPlaceOrder;
        private TextBox txtReceipt;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatusItems;
        private ToolStripStatusLabel lblStatusOrders;
        private GroupBox grpSizes;
        private RadioButton rdoSmall;
        private RadioButton rdoMed;
        private RadioButton rdoXL;
        private RadioButton rdoLarge;
    }
}
