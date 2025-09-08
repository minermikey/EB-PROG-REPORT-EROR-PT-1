namespace WinFormsApp1
{
    partial class InformaitonView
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
            DisplayInformationRichTextBox = new RichTextBox();
            SuspendLayout();
            // 
            // DisplayInformationRichTextBox
            // 
            DisplayInformationRichTextBox.Location = new Point(97, 28);
            DisplayInformationRichTextBox.Name = "DisplayInformationRichTextBox";
            DisplayInformationRichTextBox.Size = new Size(598, 385);
            DisplayInformationRichTextBox.TabIndex = 0;
            DisplayInformationRichTextBox.Text = "";
            DisplayInformationRichTextBox.TextChanged += richTextBox1_TextChanged;
            // 
            // InformaitonView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DisplayInformationRichTextBox);
            Name = "InformaitonView";
            Text = "InformaitonView";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox DisplayInformationRichTextBox;
    }
}