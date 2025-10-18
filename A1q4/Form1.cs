using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace A1q4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textContent.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void search_Click(object sender, EventArgs e)
        {
            string url = urlText.Text; 

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                url = "http://" + url;

            textContent.Navigate(url);
            textContent.Visible = true;
        }

        private void texContent_TextChanged(object sender, EventArgs e)
        {

        }

        private void search2_Click(object sender, EventArgs e)
        {
            string url = urlText1.Text;

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                url = "http://" + url;

            textContent.Navigate(url);
            textContent.Visible = true;
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtCalc1.Text);
            double b = double.Parse(txtCalc2.Text);
            lblCalcResult.Text = (a + b).ToString();
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtCalc1.Text);
            double b = double.Parse(txtCalc2.Text);
            lblCalcResult.Text = (a - b).ToString();
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtCalc1.Text);
            double b = double.Parse(txtCalc2.Text);
            lblCalcResult.Text = (a * b).ToString();
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtCalc1.Text);
            double b = double.Parse(txtCalc2.Text);
            if (b != 0)
                lblCalcResult.Text = (a / b).ToString();
            else
                lblCalcResult.Text = "Error: Div by 0";
        }

        private void lblCalcResult_Click(object sender, EventArgs e)
        {

        }
    }
}
