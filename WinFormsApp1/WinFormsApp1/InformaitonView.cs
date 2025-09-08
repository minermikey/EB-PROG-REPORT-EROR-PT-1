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
    public partial class InformaitonView : Form
    {
        public InformaitonView()
        {
            InitializeComponent();
            btnViewReports();
        }
         

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnViewReports(object sender, EventArgs e)
        {
            // Clear the RichTextBox first
            DisplayInformationRichTextBox.Clear();

            // Get the connection string from App.config
            string connectionString = ConfigurationManager.ConnectionStrings["PROG7312"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT ReportID, Location, Description, Category, FilePath, DateSubmitted FROM Reports";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        StringBuilder sb = new StringBuilder();

                        while (reader.Read())
                        {
                            sb.AppendLine($"Report ID: {reader["ReportID"]}");
                            sb.AppendLine($"Location: {reader["Location"]}");
                            sb.AppendLine($"Description: {reader["Description"]}");
                            sb.AppendLine($"Category: {reader["Category"]}");
                            sb.AppendLine($"File Path: {reader["FilePath"]}");
                            sb.AppendLine($"Date Submitted: {reader["DateSubmitted"]}");
                            sb.AppendLine(new string('-', 50)); // separator
                        }

                        // Display all reports in the RichTextBox
                        DisplayInformationRichTextBox.Text = sb.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Database Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
