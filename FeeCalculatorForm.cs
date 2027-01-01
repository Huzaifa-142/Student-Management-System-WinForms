using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project1_CS_412
{
    public partial class FeeCalculatorForm : Form
    {
        public FeeCalculatorForm()
        {
            InitializeComponent();
            Theme.Setup(this, "Fees", 1000, 554);
            Theme.Group(groupBox1, "Student information", 20, 24, 464, 210);
            Theme.Group(groupBox2, "Fee details", 20, 252, 464, 274);
            Theme.Group(groupBox3, "Payment summary", 506, 24, 474, 502);
            Row(lblname, "Student name", txtname, 38);
            Row(lblclass, "Class", comboBox1, 78);
            Row(lblsamester, "Semester", comboBox2, 118);
            Row(lbldate, "Date", dt, 158);
            dt.Format = DateTimePickerFormat.Short;
            comboBox1.DropDownStyle = comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            Row(lbltuition, "Tuition", txttuition, 38);
            Row(lbllabfee, "Lab", txtlab, 84);
            Row(lbllibrary, "Library", txtlibrary, 130);
            Row(lbltransport, "Transport", txttransport, 176);
            Row(lblother, "Other charges", txtother, 222);

            Row(lblsubtotal, "Subtotal", txtsubtotal, 38);
            Row(lbldiscount, "Discount (%)", txtdiscount, 86);
            Row(lbldiscountamount, "Discount amount", txtdiscountamount, 134);
            Row(lblafterdiscount, "After discount", txttotalafterdiscount, 182);
            Row(label4, "Tax (%)", txttax, 230);
            Row(label6, "Tax amount", txttaxamount, 278);
            Row(lblgrandtotal, "Grand total", txtgrandtotal, 346);
            lblgrandtotal.Font = Theme.Bold;
            txtgrandtotal.Font = Theme.Bold;
            Theme.Output(txtsubtotal);
            Theme.Output(txtdiscountamount);
            Theme.Output(txttotalafterdiscount);
            Theme.Output(txttaxamount);
            Theme.Output(txtgrandtotal);
            Theme.ButtonStyle(btncalculate, "Calculate", 22, 426, 170, Theme.Teal);
            Theme.ButtonStyle(btnclear, "Clear", 204, 426, 104, Theme.Navy);
            Theme.ButtonStyle(button3, "Overview", 320, 426, 130, Theme.Navy);
        }

        private void Row(Label label, string text, Control field, int y)
        {
            Theme.LabelStyle(label, text, 22, y, 182);
            Theme.Field(field, 212, y + 2, 230);
            if (field is TextBox && field != txtname)
                ((TextBox)field).TextAlign = HorizontalAlignment.Right;
        }

        private bool ReadAmount(TextBox field, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(field.Text)) return true;
            if (decimal.TryParse(field.Text, out value) && value >= 0 && value <= 1000000000)
                return true;
            field.Focus();
            MessageBox.Show("Enter a number between 0 and 1,000,000,000.");
            return false;
        }

        private void ClearTotals()
        {
            txtsubtotal.Clear();
            txtdiscountamount.Clear();
            txttotalafterdiscount.Clear();
            txttaxamount.Clear();
            txtgrandtotal.Clear();
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            ClearTotals();
            decimal tuition, lab, library, transport, other, discount, tax;
            if (!ReadAmount(txttuition, out tuition) || !ReadAmount(txtlab, out lab) ||
                !ReadAmount(txtlibrary, out library) || !ReadAmount(txttransport, out transport) ||
                !ReadAmount(txtother, out other) || !ReadAmount(txtdiscount, out discount) ||
                !ReadAmount(txttax, out tax)) return;

            if (discount > 100 || tax > 100)
            {
                MessageBox.Show("Discount and tax must be between 0 and 100 percent.");
                return;
            }

            decimal subtotal = Math.Round(tuition + lab + library + transport + other, 2);
            decimal reduction = Math.Round(subtotal * discount / 100, 2);
            decimal afterDiscount = subtotal - reduction;
            decimal taxAmount = Math.Round(afterDiscount * tax / 100, 2);
            txtsubtotal.Text = subtotal.ToString("N2");
            txtdiscountamount.Text = reduction.ToString("N2");
            txttotalafterdiscount.Text = afterDiscount.ToString("N2");
            txttaxamount.Text = taxAmount.ToString("N2");
            txtgrandtotal.Text = (afterDiscount + taxAmount).ToString("N2");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtname.Clear();
            comboBox1.SelectedIndex = comboBox2.SelectedIndex = -1;
            dt.Value = DateTime.Today;
            txttuition.Clear();
            txtlab.Clear();
            txtlibrary.Clear();
            txttransport.Clear();
            txtother.Clear();
            txtdiscount.Clear();
            txttax.Clear();
            ClearTotals();
            txtname.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MainForm main = TopLevelControl as MainForm;
            if (main != null) main.ShowOverview();
            else Close();
        }

        private void FeeCalculatorForm_Load(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
    }
}
