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
    public partial class Tip___Tax_Form : Form
    {
        public Tip___Tax_Form()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {

            try
            {

                // decalring and initialzing variable in one line

                decimal foodCharge = decimal.Parse(txt_Charged_Amount.Text);

                decimal tip = foodCharge * 0.15m;
                decimal tax = foodCharge * 0.07m;
                decimal total = foodCharge + tip + tax;

                // Ku qor labels kala duwan
                tipLbn.Text = tip.ToString("c");
                lbnTax.Text = tax.ToString("c");
                txtToatal.Text = total.ToString("c");








            }

            catch
            {
                MessageBox.Show("pls enter valid numbersssssssssssss ");


            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // exiting button
            this.Close();
        }
    }
}
