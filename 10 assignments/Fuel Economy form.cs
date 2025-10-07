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
    public partial class Fuel_Economy_form : Form
    {
        public Fuel_Economy_form()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {

            try
            {
                // declare variable


                double miles;
                double gallons;
                double MPG;





                /// assigning values 
                /// 

                miles = int.Parse(txtMiles.Text);
                gallons = int.Parse(txtGalons.Text);

                MPG =  miles / gallons;


                MpgLabel.Text = MPG.ToString("F2");


            }
            catch
            {
                MessageBox.Show("plssssS  enter a valid number ");
            }






        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            // exit button

            this.Close();
        }
    }
}
