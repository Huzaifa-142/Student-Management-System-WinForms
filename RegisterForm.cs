using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Project1_CS_412
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            Theme.Setup(this, "Student Management | Registration", 500, 478);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            Label title = new Label();
            Theme.LabelStyle(title, "Create an account", 30, 20, 440);
            title.Font = Theme.Title;
            Controls.Add(title);

            Label[] labels = { label1, label2, label3, label4, label5, lblID };
            Control[] fields = { txtName, txtUsername, cmbGender, txtMail, txtPass, txtID };
            for (int i = 0; i < fields.Length; i++)
            {
                int y = 80 + i * 50;
                Theme.LabelStyle(labels[i], labels[i].Text, 30, y, 130);
                Theme.Field(fields[i], 165, y, 305);
                fields[i].TabIndex = i;
            }
            txtName.MaxLength = txtMail.MaxLength = txtPass.MaxLength = 50;
            txtUsername.MaxLength = 20;
            txtPass.UseSystemPasswordChar = true;
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            Theme.Output(txtID);
            lblID.Text = "User ID";
            Theme.ButtonStyle(btnregister, "Register", 30, 404, 150, Theme.Teal);
            Theme.ButtonStyle(btnReader, "Look up ID", 192, 404, 146, Theme.Navy);
            Theme.ButtonStyle(btnExit, "Back", 350, 404, 120, Theme.Navy);
            AcceptButton = btnregister;
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtUsername.Text.Trim() == "" ||
                cmbGender.SelectedIndex < 0 || !txtMail.Text.Contains("@") || txtPass.Text.Trim() == "")
            {
                MessageBox.Show("Complete all fields and enter a valid email address.");
                return;
            }

            string sql = @"INSERT INTO dbo.Users([Name], username, gender, email, pass)
                           VALUES(@name, @username, @gender, @email, @pass)";
            try
            {
                using (SqlConnection con = new SqlConnection(Program.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE username=@user", con))
                    {
                        check.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("That username is already taken.");
                            return;
                        }
                    }
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@gender", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@email", txtMail.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", txtPass.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Account created. You can now sign in.");
                Close();
            }
            catch (SqlException ex) { Program.DatabaseError(ex); }
        }

        private void btnReader_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("Enter a username to look up its ID.");
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(Program.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT id FROM dbo.Users WHERE username=@user", con))
                {
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
                    con.Open();
                    object id = cmd.ExecuteScalar();
                    if (id == null) MessageBox.Show("Username not found.");
                    else txtID.Text = id.ToString();
                }
            }
            catch (SqlException ex) { Program.DatabaseError(ex); }
        }

        private void btnExit_Click(object sender, EventArgs e) { Close(); }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
