using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1_CS_412
{

    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                txtpassword.PasswordChar = '\0';
            else
                txtpassword.PasswordChar = '*';
        }

        private void lbl_name_Click(object sender, EventArgs e)
        {

        }

        private void lblpassword_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm frm = new RegisterForm();
            frm.Show();
            this.Hide();
        }


        private void btnlogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source = Huzaifa\\SQLEXPRESS; Initial Catalog = STUDENTMANAGEMENTSYSTEM; Integrated Security = True"))
            {
                con.Open();
                MessageBox.Show("Connected");

                string sql = "SELECT COUNT(*) FROM Users WHERE username=@user AND pass=@pass";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@user", txtname.Text);
                    cmd.Parameters.AddWithValue("@pass", txtpassword.Text);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MainForm fm = new MainForm();
                        fm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Wrong Username or Password");
                    }
                }
            }
        }
    }
}
