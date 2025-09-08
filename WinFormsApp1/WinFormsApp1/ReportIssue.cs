using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; 
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Configuration;
using System.Data.SqlClient;


namespace WinFormsApp1
{

    // for the emojies i used this : https://support.microsoft.com/en-us/windows/windows-keyboard-tips-and-tricks-588e0b72-0fff-6d3f-aeee-6e5116097942


    public partial class ReportIssue : Form
    {
        public ReportIssue()
        {
            InitializeComponent();
        }

        private void ReportIssue_Load(object sender, EventArgs e)
        {

        }

        private void Back2Main_Click(object sender, EventArgs e)
        {
            // This is used for going back to the main menu
            // creating an instance of the main Menu
            MainMenu mainMenu = new MainMenu();
            // Displaying the main menu
            mainMenu.Show();
            // Closing this Page
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // This is used to update the progress bar when the combo box selection changes
            UpdateProgress();
        }

        private void InfomrationProgressBar_Click(object sender, EventArgs e)
        {

        }

        // testing adding to the progress bar
        // reffrences to add for the progress bar : https://www.youtube.com/watch?v=fz98QdT5YJA 

        private void UpdateProgress()
        {
            int progress = 0;

            if (!string.IsNullOrWhiteSpace(textBox1.Text)) progress++;
            if (!string.IsNullOrWhiteSpace(DescriptionInformation.Text)) progress++;
            if (comboBox1.SelectedIndex >= 0) progress++;
            // if (dateTimePicker1.Value != null) progress++;
            if (openFileDialog1 != null) progress++;

            InfomrationProgressBar.Value = progress;
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void DisplayFile_TextChanged(object sender, EventArgs e)
        {
            if (DisplayFile.Text != null)
            {
                UpdateProgress();
            }


        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reffrence for this listbox : https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/listbox-control-overview-windows-forms 


            if (listBox1.SelectedItem != null)
            {
                //throw new NotImplementedException();
                string listbox = listBox1.GetItemText(listBox1.SelectedItem.ToString);
                Console.WriteLine(listbox);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Reffrences for the open Dialog :
            // https://stackoverflow.com/questions/16136383/reading-a-text-file-using-openfiledialog-in-windows-forms
            // https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-open-files-using-the-openfiledialog-component 


            // Configure OpenFileDialog
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {

                openFileDialog.Title = "Select an Image or Document";
                // these are the file types that can be selected
                openFileDialog.Filter =
                    "All Supported Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff;*.pdf;*.doc;*.docx;*.txt|" +
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff|" +
                    "Document Files|*.pdf;*.doc;*.docx;*.txt";
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;

                    // Show path (you can save this path or load the file)

                    DisplayFile.Text = $" {filePath} ";

                    UpdateProgress();
                    //// Optional: If image, preview it
                    string extension = Path.GetExtension(filePath).ToLower();
                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" ||
                        extension == ".bmp" || extension == ".gif" || extension == ".tif" || extension == ".tiff")
                    {
                        // Load into a PictureBox (you'll need to add one in your designer)
                        pictureBox1.Image = Image.FromFile(filePath);

                        // image was not displayin the size correctly 
                        // ised this as a reffrence : https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.pictureboxsizemode?view=windowsdesktop-9.0

                        // this is used to get the correct scaling of the image by controlling the zoom
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

                    }
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void SubmitReportBtn_Click(object sender, EventArgs e)
        {
            // Mqking sure all fields are filled before submission
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(DescriptionInformation.Text) ||
                comboBox1.SelectedIndex < 0)
            {
                // Display a message box if validation fails
                MessageBox.Show("Please fill in all required fields before submitting.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Reffrences for database connection and insertion:
            // https://www.c-sharpcorner.com/UploadFile/201fc1/sql-server-database-connection-in-csharp-using-adonet/ 


            // Get the connection string from App.config
            string connectionString = ConfigurationManager.ConnectionStrings["PROG7312"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // SQL query for inserting a new report
                    string query = @"INSERT INTO Reports (Location, Description, Category, FilePath) 
                             VALUES (@Location, @Description, @Category, @FilePath)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@Location", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Description", DescriptionInformation.Text);
                        cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@FilePath", string.IsNullOrWhiteSpace(DisplayFile.Text) ? DBNull.Value : DisplayFile.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Thank you for your submission! Your report has been saved.",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear all fields after submission
                    textBox1.Clear();
                    DescriptionInformation.Clear();
                    comboBox1.SelectedIndex = -1;
                    DisplayFile.Clear();
                    pictureBox1.Image = null;
                    InfomrationProgressBar.Value = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving report: " + ex.Message, "Database Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
