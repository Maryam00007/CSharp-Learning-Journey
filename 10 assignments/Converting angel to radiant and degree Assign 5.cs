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
    public partial class Converting_angel_to_radiant_and_degree_Assign_5 : Form
    {


    

       

        public Converting_angel_to_radiant_and_degree_Assign_5()

            
        {




            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // exiting the code


            this.Close();
        }



        // angel to radius

        private void LbnToRadiant_Click(object sender, EventArgs e)
        {
            try
            {
                double Angel = double.Parse(txtAngel.Text);
                double radians = Angel * (Math.PI / 180);
                LbnConvertedAngel.Text = radians.ToString("n2") + " radius";
            }
            catch
            {
                MessageBox.Show("pls enter a valid number!");
            }




        }
        // ANGEL TO DEGREE
        private void LbnToDegree_Click(object sender, EventArgs e)
        {

            try
            {
                double Angel = double.Parse(txtAngel.Text);
                double Degrees = Angel * (180 / Math.PI);
                LbnConvertedAngel.Text = Degrees.ToString("n2") + "° Degree";
            }
            catch
            {
                MessageBox.Show("pls enter a valid number!");
            }


        }


        private void btnToRadians_Click(object sender, EventArgs e)
        {
           
        }

        private void BtnToDegree_Click(object sender, EventArgs e)
        {



           
        }
    }
}
