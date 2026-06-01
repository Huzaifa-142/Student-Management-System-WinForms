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
    public partial class Marks : Form
    {
        public Marks()
        {
            InitializeComponent();
        }

        private void txttotaldb_TextChanged(object sender, EventArgs e)
        {

        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            if (txtname.Text == "" || comboBox1.Text == "" || comboBox2.Text == "" || txtprogramming.Text == "" || txtmathematics.Text == "" || txtdatabase.Text == "" || txtenglish.Text == "" || txtpakstudies.Text == "")
            {
                MessageBox.Show("Invalid! Please fill all fields.");
                return;
            }


            double programming = 0, mathematics = 0, database = 0, english = 0, pakistanStudies = 0;
            double programmingTotal = 0, mathematicsTotal = 0, databaseTotal = 0, englishTotal = 0, pakistanStudiesTotal = 0;


            Double.TryParse(txtprogramming.Text, out programming);
            Double.TryParse(txtmathematics.Text, out mathematics);
            Double.TryParse(txtdatabase.Text, out database);
            Double.TryParse(txtenglish.Text, out english);
            Double.TryParse(txtpakstudies.Text, out pakistanStudies);
            Double.TryParse(txttotalpro.Text, out programmingTotal);
            Double.TryParse(txttotalmath.Text, out mathematicsTotal);
            Double.TryParse(txttotaldb.Text, out databaseTotal);
            Double.TryParse(txttotaleng.Text, out englishTotal);
            Double.TryParse(txttotalpakstudies.Text, out pakistanStudiesTotal);
            double obtained_Marks = programming + mathematics + database + english + pakistanStudies;
            double total_Marks = programmingTotal + mathematicsTotal + databaseTotal + englishTotal + pakistanStudiesTotal;
            double percentage = (obtained_Marks / total_Marks) * 100;
            txtobtainedmarks.Text = obtained_Marks.ToString();
            txttotalmarks.Text = total_Marks.ToString();
            lblpercentage.Text = percentage.ToString("F2") + "%";
            double programmingPercentage = (programming / programmingTotal) * 100;
            double mathematicsPercentage = (mathematics / mathematicsTotal) * 100;
            double databasePercentage = (database / databaseTotal) * 100;
            double englishPercentage = (english / englishTotal) * 100;
            double pakistanStudiesPercentage = (pakistanStudies / pakistanStudiesTotal) * 100;
            txtprogrammingpercentage.Text = programmingPercentage.ToString("F2") + "%";
            txtmathematicspercentage.Text = mathematicsPercentage.ToString("F2") + "%";
            txtdatabasepercentage.Text = databasePercentage.ToString("F2") + "%";
            txtenglishpercentage.Text = englishPercentage.ToString("F2") + "%";
            txtpakistanstudiespercentage.Text = pakistanStudiesPercentage.ToString("F2") + "%";

            if (percentage >= 90)
                lblgrade.Text = "A+";
            else if (percentage >= 80)
                lblgrade.Text = "A";
            else if (percentage >= 70)
                lblgrade.Text = "B";
            else if (percentage >= 60)
                lblgrade.Text = "C";
            else
                lblgrade.Text = "F";

            if (lblgrade.Text == "A+" || lblgrade.Text == "A" || lblgrade.Text == "B" || lblgrade.Text == "C")
                lblremarks.Text = "Passed";
            else
                lblremarks.Text = "Failed";


            SqlConnection con = new SqlConnection("Data Source = Huzaifa\\SQLEXPRESS;Initial Catalog=STUDENTMANAGEMENTSYSTEM;Integrated Security = True");

            con.Open();

            SqlCommand cmd = new SqlCommand(@"INSERT INTO StudentResults (StudentName, Class, Semester, Programming, Mathematics, DatabaseSub, English,PakistanStudies, ObtainedMarks, TotalMarks, Percentage, Grade, Remarks) VALUES (@name, @class, @semester, @programming, @math, @database, @english, @pakistan, @ObtainedMarks, @TotalMarks, @Percentage, @grade, @remarks)", con);

            cmd.Parameters.AddWithValue("@name", txtname.Text);
            cmd.Parameters.AddWithValue("@class", comboBox1.Text);
            cmd.Parameters.AddWithValue("@semester", comboBox2.Text);
            cmd.Parameters.AddWithValue("@programming", txtprogramming.Text);
            cmd.Parameters.AddWithValue("@math", mathematics);
            cmd.Parameters.AddWithValue("@database", database);
            cmd.Parameters.AddWithValue("@english", english);
            cmd.Parameters.AddWithValue("@pakistan", pakistanStudies);
            cmd.Parameters.AddWithValue("@ObtainedMarks", obtained_Marks);
            cmd.Parameters.AddWithValue("@TotalMarks", total_Marks);
            cmd.Parameters.AddWithValue("@Percentage", percentage);
            cmd.Parameters.AddWithValue("@grade", lblgrade.Text);
            cmd.Parameters.AddWithValue("@remarks", lblremarks.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Result Saved Successfully!");
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtprogramming.Text = "";
            txtmathematics.Text = "";
            txtdatabase.Text = "";
            txtenglish.Text = "";
            txtpakstudies.Text = "";
            txttotalpro.Text = "100";
            txttotalmath.Text = "100";
            txttotaldb.Text = "100";
            txttotaleng.Text = "100";
            txttotalpakstudies.Text = "100";
            txtobtainedmarks.Text = "";
            txttotalmarks.Text = "";
            lblpercentage.Text = "";
            lblgrade.Text = "F";
            lblremarks.Text = "Remarks";
            txtprogrammingpercentage.Text = "";
            txtmathematicspercentage.Text = "";
            txtdatabasepercentage.Text = "";
            txtenglishpercentage.Text = "";
            txtpakistanstudiespercentage.Text = "";
        }

        private void txtprogramming_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source = Huzaifa\\SQLEXPRESS;Initial Catalog=STUDENTMANAGEMENTSYSTEM;Integrated Security = True");
            con.Open();
            SqlCommand cmd = new SqlCommand(@"UPDATE StudentResults SET Programming=90,Mathematics=85 WHERE StudentName='Ahmad'",con);
            cmd.Parameters.AddWithValue("@StudentName",txtname.Text);
            cmd.Parameters.AddWithValue("@Programming",txtprogramming.Text);
            cmd.Parameters.AddWithValue("@Mathematics", txtmathematics.Text);

            cmd.ExecuteNonQuery(); 
            con.Close();

            MessageBox.Show("Updated");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source = Huzaifa\\SQLEXPRESS;Initial Catalog=STUDENTMANAGEMENTSYSTEM;Integrated Security = True");
            con.Open();
            SqlCommand cmd = new SqlCommand(@"DELETE FROM StudentResults WHERE StudentName <> 'Essa''Hamza''ahmad'", con);
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted");
        }
    }
}