using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practicheskaya13
{
    public partial class Form1 : Form
    {
        private double Calc(double x, double y)
        {
            return x * x + y * y;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(textBox1.Text);
            double b = Convert.ToDouble(textBox2.Text);
            double c = Convert.ToDouble(textBox3.Text);
            double d = Convert.ToDouble(textBox4.Text);

            double result1 = Calc(a, b);
            double result2 = Calc(c, d);

            if (result1 > result2)
            {
                label1.Text = "Больше значение у (a, b)";
            }
            else if (result2 > result1)
            {
                label1.Text = "Больше значение у (c, d)";
            }
            else
            {
                label1.Text = "Значения равны";
            }
        }
    }
}
