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
    public partial class Body_Mass_Index_Form : Form
    {
        public Body_Mass_Index_Form()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {

                // Getting values from textboxes.....

                double weight = double.Parse(txtWeight.Text);
                double height = double.Parse(txtHeight.Text);

                // Calculate BMI
                double bmi = weight / Math.Pow(height, 2);

                // using condition to determine the category
                String category;

                if (bmi < 18.5)
                {
                    category = "Underweight !!!!" + bmi;
                }
                else if (bmi < 25)
                {
                    category = "Normal weight"+ bmi;
                }
                else if (bmi < 30)
                {
                    category = "Overweight !!!"+ bmi;
                }
                else
                {
                    category = "Obese !!!! "+ bmi;
                }


                // Display the BMI category in the result textbox
                txt_Result.Text = category;


            }
            catch
            {

                MessageBox.Show("pls");


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // exit button

            this.Close();

        }
    }
}
