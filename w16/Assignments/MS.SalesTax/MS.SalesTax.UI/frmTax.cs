namespace MS.SalesTax.UI
{
    public partial class frmTax : Form
    {

        public frmTax()
        {
            InitializeComponent();
            AcceptButton = btnCalc;
            CancelButton = btnExit;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            //check for positive numeric input
            if(double.TryParse(txtPrice.Text, out double price) && price > 0)
            {
                //instantiate the class
                CTransaction calc = new CTransaction();
                //calculate the tax amount
                double tax = calc.CalculateSalesTax(price, calc.TaxRate);
                //output results
                lblTaxCalc.Text = tax.ToString("C");
                price += tax;
                lblPriceCalc.Text = price.ToString("C");
            }
            else
            {
                //error handling
                MessageBox.Show("Please enter a positive number");
                txtPrice.Focus();
                txtPrice.SelectAll();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //clears input and outputs
            txtPrice.Text = "";
            lblPriceCalc.Text = "";
            lblTaxCalc.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Exits the application
            Application.Exit();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            //Loads about form when the button is clicked
            frmAbout about = new frmAbout();
            about.Show();
        }

        private void frmTax_Load(object sender, EventArgs e)
        {
            //Loads intro form when the calculator loads
            frmIntro intro = new frmIntro();
            intro.Show();
        }
    }
}
