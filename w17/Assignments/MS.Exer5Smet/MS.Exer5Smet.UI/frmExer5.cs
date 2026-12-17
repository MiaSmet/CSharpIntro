namespace MS.Exer5Smet.UI
{
    public partial class frmExer5Form : Form
    {
        public frmExer5Form()
        {
            InitializeComponent();
            AcceptButton = btnCalc;
            CancelButton = btnExit;
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            //loads about form
            frmExer5About about = new frmExer5About();
            about.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Exits the application
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //clears input and output fields
            lblOutput.Text = "";
            txtGallons.Text = "";
            txtMiles.Text = "";
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            //check for positive numbers
            if(double.TryParse(txtMiles.Text, out double miles) && miles > 0)
            {
                if(double.TryParse(txtGallons.Text, out double gallons) && gallons > 0)
                {
                    //call the method with the two inputs
                    CMilesPerGallon output = new CMilesPerGallon(miles, gallons);
                    lblOutput.Text = output.MPGCalc(miles, gallons);
                }
                else
                {
                    MessageBox.Show("Please enter a positive number");
                    txtGallons.SelectAll();
                    txtGallons.Focus();
                }
            }
            else
            {
                MessageBox.Show("Please enter a positive number");
                txtMiles.SelectAll();
                txtMiles.Focus();
            }
        }

        private void txtMiles_TextChanged(object sender, EventArgs e)
        {
            //clears output when textbox is changed
            lblOutput.Text = "";
        }

        private void txtGallons_TextChanged(object sender, EventArgs e)
        {
            //clears output when textbox is changed
            lblOutput.Text = "";
        }
    }
}
