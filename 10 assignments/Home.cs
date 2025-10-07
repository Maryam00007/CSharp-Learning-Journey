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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Converting_angel_to_radiant_and_degree_Assign_5 C1 = new Converting_angel_to_radiant_and_degree_Assign_5();
            C1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Calculating_Insurrance_6 CI = new Calculating_Insurrance_6();
            CI.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Ingredient_adjuster_form IA = new Ingredient_adjuster_form();
            IA.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Fuel_Economy_form f1 = new Fuel_Economy_form();
            f1.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Sale_Price_Calculator_form Sp = new Sale_Price_Calculator_form();
            Sp.Show();
         

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Tip___Tax_Form T1 = new Tip___Tax_Form();
            T1.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Body_Mass_Index_Form bmi = new Body_Mass_Index_Form();
            bmi.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // assignment 8

            AutoMobile_Calculating_Cost AM1 = new AutoMobile_Calculating_Cost();
                AM1 .Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Protein_Calculator pC = new Protein_Calculator();
                pC.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Stadium_Seating s1 = new Stadium_Seating();
            s1.Show();
        }
    }
}
