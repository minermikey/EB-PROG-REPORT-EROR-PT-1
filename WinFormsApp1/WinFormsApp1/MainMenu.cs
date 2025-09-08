using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
            // TestDatabaseConnection();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // this is the report Btn 

            // initalising the new form 
            ReportIssue reportIssue = new ReportIssue();
            // displays the new Form 
            reportIssue.Show();
            // this hides the current form 
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // This is justa place holder so individuals know that new informaiton is coming soon 
            MessageBox.Show("This service is coming Soon ! ! !");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This service is coming Soon ! ! !");
        }

        //private void TestDatabaseConnection()
        //{
        //    string connectionString = ConfigurationManager.ConnectionStrings["PROG7312"].ConnectionString;

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        try
        //        {
        //            conn.Open();
        //            MessageBox.Show("Connection successful!");
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show("Connection failed: " + ex.Message);
        //        }
        //    }
        //}

    }
}
