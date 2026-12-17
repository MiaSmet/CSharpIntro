using System.Text;

namespace TeamStoreOrder
{
    public partial class frmOrderForm : Form
    {
        // ---------- Store settings ----------
        private const decimal TaxRate = 0.055m;              // Wisconsin 5.5%
        private const int MemberDiscountPercent = 10;        // club members save 10%
        private const decimal FreeShippingThreshold = 75m;   // free shipping at $75 or more
        private const decimal ShippingFee = 7.99m;

        // ---------- Form-level data ----------
        private List<Product> products = new List<Product>();
        private List<CartItem> cart = new List<CartItem>();
        private int ordersPlaced = 0;

        // Most recent totals (filled in by UpdateTotals)
        private decimal subtotal;
        private decimal discount;
        private decimal shipping;
        private decimal tax;
        private decimal total;

        public frmOrderForm()
        {
            InitializeComponent();
        }

        // =====================================================
        //  Setup
        // =====================================================

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProducts();

            foreach (Product p in products)
            {
                cboProduct.Items.Add(p);
            }
            rdoMed.Checked = true;  // default to M

            cboProduct.SelectedIndex = 0;

            UpdateTotals();
            UpdateStatus();
        }

        private void LoadProducts()
        {
            products.Add(new Product("Home Jersey", 65.00m, true));
            products.Add(new Product("Away Jersey", 65.00m, true));
            products.Add(new Product("Training Shorts", 28.00m, true));
            products.Add(new Product("Hoodie", 48.00m, true));
            products.Add(new Product("Supporters Scarf", 25.00m, false));
            products.Add(new Product("Knit Beanie", 22.00m, false));
            products.Add(new Product("Match Ball", 35.00m, false));
            products.Add(new Product("Water Bottle", 15.00m, false));
        }

        // =====================================================
        //  Product selection
        // =====================================================

        private void cboProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProduct.SelectedIndex == -1)
            {
                return;
            }

            Product selected = (Product)cboProduct.SelectedItem;
            lblPriceValue.Text = selected.Price.ToString("C");

            // Only clothing has sizes
            grpSizes.Enabled = selected.HasSizes;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose a product.", "Missing Product",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboProduct.Focus();
                return;
            }
            /*
             * Ticket #101
             * Line 97
             * Caused by a not in the if statement
             * if (!int.TryParse(txtQuantity.Text, out quantity) && quantity <= 0)
             * Tested by putting a positive number, negative number, and 0 in the quantity
            */
            int quantity;
            if (int.TryParse(txtQuantity.Text, out quantity) && quantity <= 0)
            {
                MessageBox.Show("Please enter a whole number quantity of 1 or more.",
                    "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                txtQuantity.SelectAll();
                return;
            }

            Product selected = (Product)cboProduct.SelectedItem;

            string size = "";
            if (selected.HasSizes)
            {
                if (!rdoSmall.Checked && !rdoMed.Checked && !rdoLarge.Checked && !rdoXL.Checked)
                {
                    MessageBox.Show("Please choose a size.", "Missing Size",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    grpSizes.Focus();
                    return;
                }
                if (rdoSmall.Checked)
                {
                    size = "S";
                }
                else if(rdoMed.Checked)
                {
                    size = "M";
                }
                else if (rdoLarge.Checked)
                {
                    size = "L";
                }
                else if (rdoXL.Checked)
                {
                    size = "XL";
                }
            }

            cart.Add(new CartItem(selected, size, quantity));
            RefreshCart();

            txtQuantity.Text = "1";
        }

        // =====================================================
        //  Cart
        // =====================================================

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstCart.SelectedIndex == -1)
            {
                MessageBox.Show("Select an item in the cart to remove.", "Nothing Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            /*
             * Ticket #102
             * Line 155
             * Caused by subtracting 1 from the index
             * cart.RemoveAt(lstCart.SelectedIndex - 1);
             * Tested by adding a few items to the cart then removing them all
            */
            cart.RemoveAt(lstCart.SelectedIndex);
            RefreshCart();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Remove every item from the cart?",
                "Clear Cart", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                cart.Clear();
                RefreshCart();
            }
        }

        /// <summary>
        /// Rebuilds the ListBox from the cart list, then recalculates everything.
        /// </summary>
        private void RefreshCart()
        {
            lstCart.Items.Clear();

            foreach (CartItem item in cart)
            {
                lstCart.Items.Add(item);
            }

            rdoMed.Checked = true;

            UpdateTotals();
            UpdateStatus();
        }

        private void chkMember_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        // =====================================================
        //  Calculations
        // =====================================================

        private decimal CalculateSubtotal()
        {
            decimal sum = 0;
            foreach (CartItem item in cart)
            {
                sum += item.LineTotal;
            }
            return sum;
        }

        private void UpdateTotals()
        {
            subtotal = CalculateSubtotal();

            discount = 0;
            /* 
             * Ticket #103
             * Line 225
             * Caused by not casting it to a decimal
             * discount = subtotal * MemberDiscountPercent / 100;
             * Tested by checking the box then adding items and vice versa
            */
            if (chkMember.Checked)
            {
                decimal discTotal = (decimal)MemberDiscountPercent / 100;
                discount = subtotal * discTotal;
            }

            decimal afterDiscount = subtotal - discount;

            if (cart.Count == 0 || afterDiscount >= FreeShippingThreshold)
            {
                shipping = 0;
            }
            else
            {
                shipping = ShippingFee;
            }

            tax = Math.Round(afterDiscount * TaxRate, 2);
            total = afterDiscount + shipping + tax;

            lblSubtotalValue.Text = subtotal.ToString("C");
            lblDiscountValue.Text = "-" + discount.ToString("C");
            lblShippingValue.Text = shipping == 0 ? "FREE" : shipping.ToString("C");
            lblTaxValue.Text = tax.ToString("C");
            lblTotalValue.Text = total.ToString("C");
        }

        private void UpdateStatus()
        {
            int itemCount = 0;
            foreach (CartItem item in cart)
            {
                itemCount += item.Quantity;
            }

            lblStatusItems.Text = $"Items in cart: {itemCount}";
            lblStatusOrders.Text = $"Orders placed: {ordersPlaced}";
        }

        // =====================================================
        //  Place order
        // =====================================================

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter the customer's name.", "Missing Name",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (email != "" && !email.Contains("@"))
            {
                MessageBox.Show("That email address doesn't look right.", "Invalid Email",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                txtEmail.SelectAll();
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("The cart is empty.", "Nothing to Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ordersPlaced++;
            string orderNumber = $"FVFC-{1000 + ordersPlaced}";

            txtReceipt.Text = BuildReceipt(orderNumber, name, email);

            MessageBox.Show($"Order {orderNumber} placed for {name}.\nTotal charged: {total:C}",
                "Order Placed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Ready for the next order from the same customer
            cart.Clear();
            RefreshCart();
        }

        private string BuildReceipt(string orderNumber, string name, string email)
        {
            const int width = 30;
            string line = new string('-', width);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("     FOX VALLEY FC STORE");
            sb.AppendLine(line);
            sb.AppendLine($"Order:  {orderNumber}");
            sb.AppendLine($"Date:   {DateTime.Now:g}");
            sb.AppendLine($"Name:   {name}");
            if (email != "")
            {
                sb.AppendLine($"Email:  {email}");
            }
            if (chkMember.Checked)
            {
                sb.AppendLine("Club member");
            }
            sb.AppendLine(line);

            foreach (CartItem item in cart)
            {
                sb.AppendLine($"{item.Quantity} x {item.Description}");
                sb.AppendLine(item.LineTotal.ToString("C").PadLeft(width));
            }

            sb.AppendLine(line);
            sb.AppendLine(ReceiptRow("Subtotal", subtotal.ToString("C"), width));
            sb.AppendLine(ReceiptRow("Discount", "-" + discount.ToString("C"), width));
            sb.AppendLine(ReceiptRow("Shipping", shipping == 0 ? "FREE" : shipping.ToString("C"), width));
            sb.AppendLine(ReceiptRow("Tax", tax.ToString("C"), width));
            sb.AppendLine(line);
            sb.AppendLine(ReceiptRow("TOTAL", total.ToString("C"), width));
            sb.AppendLine();
            sb.AppendLine("   Thanks for supporting FVFC!");

            return sb.ToString();
        }

        // Puts the label on the left and the amount on the right
        private string ReceiptRow(string label, string amount, int width)
        {
            return label + amount.PadLeft(width - label.Length);
        }

        // =====================================================
        //  Menu
        // =====================================================

        private void newOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cart.Clear();
            txtName.Clear();
            txtEmail.Clear();
            chkMember.Checked = false;
            txtReceipt.Clear();
            txtQuantity.Text = "1";
            cboProduct.SelectedIndex = 0;
            RefreshCart();
            txtName.Focus();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fox Valley FC Team Store\nOrder Entry v1.0",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
