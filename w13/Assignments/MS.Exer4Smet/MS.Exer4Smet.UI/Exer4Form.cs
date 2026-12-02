namespace MS.Exer4Smet.UI
{
    public partial class Exer4Form : Form
    {
        bool Allow = true;
        public Exer4Form()
        {
            InitializeComponent();
            AcceptButton = btnCalc;
            CancelButton = btnExit;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            //check for positive numbers with 2 or less decimal points and input changes
            if (Allow)
            {
                Allow = false;
                bool check = decimal.TryParse(txtInput.Text, out decimal cost) && cost > 0;
                int scale = cost.Scale;
                if(check = true && scale < 3)
                {
                    //loops the cost calculation if all requirements are met
                    for (int i = 1; i <= 18; i++)
                    {
                        lstOutput.Items.Add(i + " credits = " + CreditCalc(i, cost));
                    }
                            
                }
                else
                {
                    //Error handling
                    MessageBox.Show("Please enter a price");
                    txtInput.Focus();
                    txtInput.SelectAll();
                }
            }
            else
            {
                MessageBox.Show("Please change the input before calculating again");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //clears the textbox and listbox
            txtInput.Text = "";
            lstOutput.Items.Clear();
            Allow = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Exits the Application
            Application.Exit();
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            //Clears the listbox when the textbox is edited
            lstOutput.Items.Clear();
            Allow = true;
        }
        private string CreditCalc(int credits, decimal cost)
        {
            //Calculates the cost per credit
            decimal calc = credits * cost;
            return calc.ToString("C");
        }
            
    }
}
