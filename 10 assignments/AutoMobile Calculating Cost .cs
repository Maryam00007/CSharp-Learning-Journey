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
    public partial class AutoMobile_Calculating_Cost : Form
    {
        public AutoMobile_Calculating_Cost()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AutoMobile_Calculating_Cost_Load(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // reseting all the text box


            txtLoan.Clear();
            txtInsurrance.Clear();
            txtgas.Clear();
            txtOil.Clear();
            txtTire.Clear();
            txtMaintinance.Clear();
            txtTotalMonthly.Clear();
            txtTotalAnnual.Clear();





        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
           


            try
            {


                // getting input from user text boxes


                double LoanPayment = double.Parse(txtLoan.Text);
                double Insurance = double.Parse(txtInsurrance.Text);
                double Gas = double.Parse(txtgas.Text);
                double Oil = double.Parse(txtOil.Text);
                double Tires = double.Parse(txtTire.Text);
                double Maintenance = double.Parse(txtMaintinance.Text);

                // Calculate monthly and annual totalss
                double TotalMonthly = LoanPayment + Insurance + Gas + Oil + Tires + Maintenance;
                double TotalAnnual = TotalMonthly * 12;

                // Display results
                txtTotalMonthly.Text = TotalMonthly.ToString("n2") + " $";
                txtTotalAnnual.Text = TotalAnnual.ToString("F2")+" $";




            }


            catch {


                MessageBox.Show("pls enter a valid number");

            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            // close


            this.Close();
        }
    }
}
