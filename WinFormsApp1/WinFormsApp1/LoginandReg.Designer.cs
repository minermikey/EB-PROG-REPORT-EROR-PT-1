namespace WinFormsApp1
{
    partial class LoginandReg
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
            button1 = new Button();
            label2 = new Label();
            label1 = new Label();
            PasswordTextBox = new TextBox();
            UserNameTextBox = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(284, 310);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 9;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(284, 194);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 8;
            label2.Text = "Password : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(284, 66);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 7;
            label1.Text = "Username :";
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(284, 238);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(160, 27);
            PasswordTextBox.TabIndex = 6;
            // 
            // UserNameTextBox
            // 
            UserNameTextBox.Location = new Point(284, 122);
            UserNameTextBox.Name = "UserNameTextBox";
            UserNameTextBox.Size = new Size(160, 27);
            UserNameTextBox.TabIndex = 5;
            // 
            // LoginandReg
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(PasswordTextBox);
            Controls.Add(UserNameTextBox);
            Name = "LoginandReg";
            Text = "LoginandReg";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label2;
        private Label label1;
        private TextBox PasswordTextBox;
        private TextBox UserNameTextBox;
    }
}