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
    public partial class Calculating_Insurrance_6 : Form
    {
        public Calculating_Insurrance_6()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtnCalculate_Click(object sender, EventArgs e)

        {

            try
            {

                // contatnt variable
                const double Percentage_Replacement = 0.8;


                // decalring and initializing

                double ReplacementCost = double.Parse(txtReplacementCost.Text);

                double InsuranceNeeded = ReplacementCost*Percentage_Replacement;

                // displaying  the insurrance needed

                LbnInsurrancNeeded.Text = InsuranceNeeded.ToString("n2") + "$";




            }
            catch {

                MessageBox.Show("Pls enter a valid input");
            
            
            }   

           



        }

        private void button1_Click(object sender, EventArgs e)
        {

            // exiting 

            this.Close();
        }
    }
}
