
using System.ComponentModel;
using System.Net.Sockets;


namespace WinFormsApp1
{
    partial class ReportIssue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            LocationInformation = new Label();
            label1 = new Label();
            DescriptionInformation = new RichTextBox();
            label2 = new Label();
            openFileDialog1 = new OpenFileDialog();
            label3 = new Label();
            MediaBtn = new Button();
            openFileDialog2 = new OpenFileDialog();
            Back2Main = new Button();
            SubmitReportBtn = new Button();
            comboBox1 = new ComboBox();
            InfomrationProgressBar = new ProgressBar();
            DisplayFile = new RichTextBox();
            pictureBox1 = new PictureBox();
            ((ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(215, 60);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(264, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // LocationInformation
            // 
            LocationInformation.AutoSize = true;
            LocationInformation.Location = new Point(111, 63);
            LocationInformation.Name = "LocationInformation";
            LocationInformation.Size = new Size(98, 20);
            LocationInformation.TabIndex = 1;
            LocationInformation.Text = "Location 📌 :";
            LocationInformation.Click += LocationInformation_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(122, 117);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 3;
            label1.Text = "Category : ";
            label1.Click += label1_Click;
            // 
            // DescriptionInformation
            // 
            DescriptionInformation.Location = new Point(202, 173);
            DescriptionInformation.Margin = new Padding(3, 4, 3, 4);
            DescriptionInformation.Name = "DescriptionInformation";
            DescriptionInformation.Size = new Size(250, 101);
            DescriptionInformation.TabIndex = 4;
            DescriptionInformation.Text = "";
            DescriptionInformation.TextChanged += DescriptionInformation_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(110, 177);
            label2.Name = "label2";
            label2.Size = new Size(88, 20);
            label2.TabIndex = 5;
            label2.Text = "Descrption :";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(125, 289);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 6;
            label3.Text = "Media 📑 :";
            // 
            // MediaBtn
            // 
            MediaBtn.Location = new Point(201, 284);
            MediaBtn.Margin = new Padding(3, 4, 3, 4);
            MediaBtn.Name = "MediaBtn";
            MediaBtn.Size = new Size(86, 31);
            MediaBtn.TabIndex = 7;
            MediaBtn.Text = "Add Media";
            MediaBtn.UseVisualStyleBackColor = true;
            MediaBtn.Click += button1_Click;
            // 
            // openFileDialog2
            // 
            openFileDialog2.FileName = "openFileDialog2";
            // 
            // Back2Main
            // 
            Back2Main.Location = new Point(14, 16);
            Back2Main.Margin = new Padding(3, 4, 3, 4);
            Back2Main.Name = "Back2Main";
            Back2Main.Size = new Size(86, 31);
            Back2Main.TabIndex = 8;
            Back2Main.Text = "< Main";
            Back2Main.UseVisualStyleBackColor = true;
            Back2Main.Click += Back2Main_Click;
            // 
            // SubmitReportBtn
            // 
            SubmitReportBtn.BackColor = Color.FromArgb(0, 192, 0);
            SubmitReportBtn.Location = new Point(221, 445);
            SubmitReportBtn.Margin = new Padding(3, 4, 3, 4);
            SubmitReportBtn.Name = "SubmitReportBtn";
            SubmitReportBtn.Size = new Size(199, 31);
            SubmitReportBtn.TabIndex = 9;
            SubmitReportBtn.Text = "Submit";
            SubmitReportBtn.UseVisualStyleBackColor = false;
            SubmitReportBtn.Click += SubmitReportBtn_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Sanitation", "Roads", "Utilities", "Water" });
            comboBox1.Location = new Point(202, 113);
            comboBox1.Margin = new Padding(3, 4, 3, 4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(250, 28);
            comboBox1.TabIndex = 10;
            comboBox1.Text = "Please choose a category";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // InfomrationProgressBar
            // 
            InfomrationProgressBar.Location = new Point(201, 391);
            InfomrationProgressBar.Margin = new Padding(3, 4, 3, 4);
            InfomrationProgressBar.Maximum = 4;
            InfomrationProgressBar.Name = "InfomrationProgressBar";
            InfomrationProgressBar.Size = new Size(251, 31);
            InfomrationProgressBar.Step = 1;
            InfomrationProgressBar.TabIndex = 11;
            InfomrationProgressBar.Click += InfomrationProgressBar_Click;
            // 
            // DisplayFile
            // 
            DisplayFile.Location = new Point(202, 323);
            DisplayFile.Margin = new Padding(3, 4, 3, 4);
            DisplayFile.Name = "DisplayFile";
            DisplayFile.Size = new Size(250, 59);
            DisplayFile.TabIndex = 12;
            DisplayFile.Text = "";
            DisplayFile.TextChanged += DisplayFile_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(475, 173);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 209);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // ReportIssue
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(697, 600);
            Controls.Add(pictureBox1);
            Controls.Add(DisplayFile);
            Controls.Add(InfomrationProgressBar);
            Controls.Add(comboBox1);
            Controls.Add(SubmitReportBtn);
            Controls.Add(Back2Main);
            Controls.Add(MediaBtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(DescriptionInformation);
            Controls.Add(label1);
            Controls.Add(LocationInformation);
            Controls.Add(textBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ReportIssue";
            Text = "Form2";
            Load += ReportIssue_Load;
            ((ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //   // throw new NotImplementedException();
        //}

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    // Configure OpenFileDialog
        //    using (OpenFileDialog openFileDialog = new OpenFileDialog())
        //    {
        //        openFileDialog.Title = "Select an Image or Document";
        //        openFileDialog.Filter =
        //            "All Supported Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff;*.pdf;*.doc;*.docx;*.txt|" +
        //            "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff|" +
        //            "Document Files|*.pdf;*.doc;*.docx;*.txt";
        //        openFileDialog.Multiselect = false;

        //        if (openFileDialog.ShowDialog() == DialogResult.OK)
        //        {
        //            string filePath = openFileDialog.FileName;

        //            // Show path (you can save this path or load the file)
        //           // MessageBox.Show($"Selected File: {filePath}", "File Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            DisplayFile.Text = $" { filePath } ";
        //            //// Optional: If image, preview it
        //            //string extension = Path.GetExtension(filePath).ToLower();
        //            //if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" ||
        //            //    extension == ".bmp" || extension == ".gif" || extension == ".tif" || extension == ".tiff")
        //            //{
        //            //    // Load into a PictureBox (you'll need to add one in your designer)
        //            //    // pictureBox1.Image = Image.FromFile(filePath);
        //            //}
        //        }
        //    }
        //   }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void DescriptionInformation_TextChanged(object sender, EventArgs e)
        {
          UpdateProgress();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void LocationInformation_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        //private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    // Reffrence for this listbox : https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/listbox-control-overview-windows-forms 


        //    if (listBox1.SelectedItem != null)
        //    {
        //        //throw new NotImplementedException();
        //        string listbox = listBox1.GetItemText(listBox1.SelectedItem.ToString);
        //        Console.WriteLine(listbox);
        //    }
        //}

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TextBox textBox1;
        private Label LocationInformation;
        private ListBox listBox1;
        private Label label1;
        private RichTextBox DescriptionInformation;
        private Label label2;
        private OpenFileDialog openFileDialog1;
        private Label label3;
        private Button MediaBtn;
        private OpenFileDialog openFileDialog2;
        private Button Back2Main;
        private Button SubmitReportBtn;
        private ComboBox comboBox1;
        private ProgressBar InfomrationProgressBar;
        private RichTextBox DisplayFile;
        private PictureBox pictureBox1;
    }
}