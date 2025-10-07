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
    public partial class Stadium_Seating : Form
    {
        public Stadium_Seating()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // --- Clear all the info ---
            txtClassA.Clear();
            txtClassB.Clear();
            txtClassC.Clear();

            // --- Clear revenue Labels in GroupBox2

            lbnClasssA.Text = ""; 
            lbnClasssB.Text = "";
            lbnClasssC.Text = "";
        }

        private void txtClassC_Click(object sender, EventArgs e)
        {

        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {


            txtClassA.Focus();
            try
            {

                // constant variable : price of tickets

                const double CLASS_A_PRICE = 20;
                const double  CLASS_B_PRICE = 15;
                const double CLASS_C_PRICE = 10;


                



                //  Get the number of tickets sold from textboxes in the  tickets sold group box
                double classA_sold = double.Parse(txtClassA.Text);
                double  classB_sold = double.Parse(txtClassB.Text);
                double  classC_sold = double.Parse(txtClassC.Text);


                // calculating revenue

                double revenueA = classA_sold * CLASS_A_PRICE;
                double revenueB = classB_sold * CLASS_B_PRICE;
                double revenueC = classC_sold * CLASS_C_PRICE;

                // displaying


                lbnClasssA.Text = revenueA.ToString("C2");

                lbnClasssB.Text = revenueB.ToString("C2");


                lbnClasssC.Text = revenueC.ToString("c2");


                double TotalRevenue= revenueA+revenueA+revenueB;
                LbnTotal.Text = TotalRevenue.ToString("c1");









            }
            catch
            {

                MessageBox.Show("Pls eneter a valid numbr");


            }
           







        }

        private void Stadium_Seating_Load(object sender, EventArgs e)
        {

        }

        private void txtClassC_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
