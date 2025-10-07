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
    public partial class Protein_Calculator : Form
    {

        // define the protein range (in grams per kg) class level
        const double min_Factor = 0.8;
        const double max_Factor = 2.2;
        public Protein_Calculator()
        {
            InitializeComponent();
        }

        private void lbn_originalPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // reseting all the info

            LbnRequiredPro.Text = string.Empty;
            txtBodyWeightKg.Text = string.Empty;



        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
        

            try
            {


                double Bw_KG = double.Parse(txtBodyWeightKg.Text);

      

                // calculate the  range

                double minProtein = Bw_KG * min_Factor;
                double maxProtein = Bw_KG * max_Factor;

                // displaying the required protien range  result
                LbnRequiredPro.Text = $"{minProtein:F2} g - {maxProtein:F2} g daily";





            }

            catch {

                MessageBox.Show("pls enter a valid number !");
            
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this. Close();
        }
    }
}
