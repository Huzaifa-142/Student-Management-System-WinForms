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
            double totalMarks = programming + mathematics + database + english + pakistanStudies;
            double totalMarksPossible = programmingTotal + mathematicsTotal + databaseTotal + englishTotal + pakistanStudiesTotal;
            double percentage = (totalMarks / totalMarksPossible) * 100;
            txtobtainedmarks.Text = totalMarks.ToString();
            txttotalmarks.Text = totalMarksPossible.ToString();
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
            {
                lblgrade.Text = "A+";
            }
            else if (percentage >= 80)
            {
                lblgrade.Text = "A";
            }
            else if (percentage >= 70)
            {
                lblgrade.Text = "B";
            }
            else if (percentage >= 60)
            {
                lblgrade.Text = "C";
            }
            else
            {
                lblgrade.Text = "F";
            }
            if (lblgrade.Text =="A+" || lblgrade.Text == "A" || lblgrade.Text == "B" || lblgrade.Text == "C")
            {
                lblremarks.Text = "Congratulations! You have passed the exam.";  
            }
            else
            {
                lblremarks.Text = "Sorry, you have failed the exam. Better luck next time!";
            }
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
    }
}
