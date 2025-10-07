using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10_assignments
{
    public partial class Ingredient_adjuster_form : Form
    {
        public Ingredient_adjuster_form()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Read the number of cookies from the textbox

                int numberOfCookies = int.Parse(txtNumberOfCookies.Text);

                // Calculate ingredients using the already give form
                double sugar = (1.5 / 48) * numberOfCookies;
                double butter = (1.0 / 48) * numberOfCookies;
                double flour = (2.75 / 48) * numberOfCookies;

                // Display the results in the  each textboxes
                txtSugar.Text = sugar.ToString("f2");
                txtButter.Text = butter.ToString("f2");
                txtFlour.Text = flour.ToString("f2");
            }
            catch
            {
                MessageBox.Show("Please enter a valid number of cookies.");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // reseting all the info
            txtNumberOfCookies.Text = "";
            txtSugar.Text = "";
            txtButter.Text = "";
            txtFlour.Text = "";
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            // exiting 

            this.Close();
        }
    }
}
