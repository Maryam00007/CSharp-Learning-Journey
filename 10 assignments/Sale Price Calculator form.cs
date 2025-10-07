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
    public partial class Sale_Price_Calculator_form : Form
    {
        public Sale_Price_Calculator_form()
        {
            InitializeComponent();
        }

        private void Btn_Calculate_Click(object sender, EventArgs e)
        {

            // decalarting and initializing variables


            try
            {

                // declaring and initializing in just one line

                double Original_Price = double.Parse(txtOriginalPrice.Text); ;
                double Discount_Percentage = double.Parse(txtDiscountPercentage.Text);




                double discount = Original_Price * (Discount_Percentage / 100);
                double sale_price = Original_Price - discount; 






                // displaying in the label

                Output_Lbn.Text = sale_price.ToString("n2") + "$";







            }

            catch
            {
                MessageBox.Show("Pls Enter a valid number");


            }
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            // exitting


            this.Close();
        }
    }
}
