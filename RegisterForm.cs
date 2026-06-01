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
using System.Xml.Linq;

namespace Project1_CS_412
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        { 
        }
        private void btnregister_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source = Huzaifa\\SQLEXPRESS; Initial Catalog = STUDENTMANAGEMENTSYSTEM; Integrated Security = True");

            con.Open();

            string sql = "INSERT INTO Users(fullname, username, gender, email, pass) VALUES(@fullname, @username, @gender, @email, @pass)";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@fullname", txtName.Text);
            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@gender", cmbGender.Text);
            cmd.Parameters.AddWithValue("@email", txtMail.Text);
            cmd.Parameters.AddWithValue("@pass", txtPass.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("User Registered Successfully");

            con.Close();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReader_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source = Huzaifa\\SQLEXPRESS;Initial Catalog = STUDENTMANAGEMENTSYSTEM;Integrated Security = True");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Username, ID FROM Users WHERE Name = 'Huzaifa'", con);
            //cmd.Parameters.AddWithValue("Huzaifa", txtName.Text);

            SqlDataReader reader = cmd.ExecuteReader();
                {
                    while (reader.Read())
                    {
                        txtID.Text = $"{reader["ID"]} ";
                        txtUsername.Text = $"{reader["Username"]} ";
                    }
                    reader.Close();
                    con.Close();
                }
            
        }
    }
}