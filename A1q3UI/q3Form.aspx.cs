using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace A1q3UI
{
    public partial class q3Form : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnCtoF_Click(object sender, EventArgs e)
        {

            int celsius;
            int.TryParse(txtCelsius.Text, out celsius);

            
            var client = new A1q1andq2.Service1Client();
            int fahrenheit = client.c2f(celsius);

            
            lblFahrenheitResult.Text = $"Fahrenhit: {fahrenheit}";
            client.Close();

        }
        protected void btnFtoC_Click(object sender, EventArgs e)
        {
            int fahrenheit;
            int.TryParse(txtFahrenheit.Text, out fahrenheit);

            var client = new A1q1andq2.Service1Client();
            int celsius = client.f2c(fahrenheit);
            lblCelsiusResult.Text = $"Celsius: {celsius}";
            client.Close();
        }

        protected void btnSort_Click(object sender, EventArgs e)
        {
            string input = txtNumbers.Text;

            var client = new A1q1andq2.Service1Client(); 
            string sorted = client.sort(input);

            lblSortedResult.Text = $"Sorted: {sorted}";
        }
    }
}