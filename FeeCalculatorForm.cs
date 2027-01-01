using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1_CS_412
{
    public partial class FeeCalculatorForm : Form
    {
        public FeeCalculatorForm()
        {
            InitializeComponent();
        }

        private void FeeCalculatorForm_Load(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            double tuition= 0; 
            double lab = 0; 
            double library = 0;
            double transport = 0;
            double other = 0;
            double discount = 0;
            double tax = 0;
            Double.TryParse(txttuition.Text, out tuition);
            Double.TryParse(txtlab.Text, out lab);
            Double.TryParse(txtlibrary.Text, out library);
            Double.TryParse(txttransport.Text, out transport);
            Double.TryParse(txtother.Text, out other);
            double subtotal = tuition + lab + library + transport + other;
            txtsubtotal.Text = subtotal.ToString("F2"); 

            Double.TryParse(txtdiscount.Text, out discount);
            double discountamount = (subtotal * discount) / 100;
            txtdiscountamount.Text = discountamount.ToString("F2");

            double afterdiscount = subtotal - discountamount;
            txttotalafterdiscount.Text = afterdiscount.ToString("F2");

            Double.TryParse(txttax.Text, out tax);
            double taxamount = (afterdiscount * tax) / 100;
            txttaxamount.Text = taxamount.ToString("F2");

            double grandtotal = afterdiscount + taxamount;
            txtgrandtotal.Text = grandtotal.ToString("F2");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            txtname.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";
            dt.Text = "";

            txttuition.Text = "";
            txtlab.Text = "";
            txtlibrary.Text = "";
            txttransport.Text = "";
            txtother.Text = "";

            txtsubtotal.Text = "";
            txtdiscount.Text = "";
            txtdiscountamount.Text = "";
            txttotalafterdiscount.Text = "";
            txttax.Text = "";
            txttaxamount.Text = "";
            txtgrandtotal.Text = "";
            txtname.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
