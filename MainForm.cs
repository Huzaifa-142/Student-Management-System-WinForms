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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = "Welcome, Admin";
            OpenForm(new Student());
        }

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabeltime_Click(object sender, EventArgs e)
        {
          
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = DateTime.Now.ToString("hh:mm:ss tt");
            toolStripStatusLabel2.Spring= true;
            toolStripStatusLabel3.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenForm(new FeeCalculatorForm());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenForm(new Student());

        }
        private Form activeForm = null;

        private void OpenForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Hide(); // close previous form

            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel2.Controls.Clear(); // remove old content
            panel2.Controls.Add(childForm);

            childForm.BringToFront();
            childForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenForm(new Marks());

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStripStatusLabelusername_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = DateTime.Now.ToString("hh:mm:ss tt");
            toolStripStatusLabel2.Spring = true;
            toolStripStatusLabel3.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        }
    }
}
