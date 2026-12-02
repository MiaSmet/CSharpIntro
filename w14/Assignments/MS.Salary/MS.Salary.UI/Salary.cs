namespace MS.Salary.UI
{
    public partial class Salary : Form
    {
        
        public Salary()
        {
            InitializeComponent();
            AcceptButton = btnCalc;
            CancelButton = btnExit;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            //Check the days entered for positive integer
            if(int.TryParse(txtDays.Text, out int days) && days > 0)
            {
                //Set variables
                double salary = 0.01;
                double total = 0;
                //Loops for as many days as is entered
                for (int i = 1; i <= days; i++)
                {
                    //Add to the list and aggregate the variables
                    lstOutput.Items.Add("Pay for day " + i + " = " + salary.ToString("C"));
                    total += salary;
                    salary *= 2;
                }
                //Print total
                lblTotal.Text = total.ToString("C");
            }
            else
            {
                //Show if not positive or an integer
                MessageBox.Show("Please enter a positive integer.");
            }
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //Clears the boxes
            txtDays.Clear();
            lstOutput.Items.Clear();
            lblTotal.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Exits the application
            Application.Exit();
        }
    }
}
