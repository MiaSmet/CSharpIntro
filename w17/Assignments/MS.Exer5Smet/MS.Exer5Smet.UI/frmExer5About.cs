using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MS.Exer5Smet.UI
{
    public partial class frmExer5About : Form
    {
        public frmExer5About()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //closes about form
            Close();
        }
    }
}
