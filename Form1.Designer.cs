namespace WinForms_Microsoft_10
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            guestButton = new Button();
            loginButton = new Button();
            label1 = new Label();
            loginTextBox = new TextBox();
            passwordTextBox = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // guestButton
            // 
            guestButton.Location = new Point(219, 12);
            guestButton.Name = "guestButton";
            guestButton.Size = new Size(147, 23);
            guestButton.TabIndex = 0;
            guestButton.Text = "Войти как гость";
            guestButton.UseVisualStyleBackColor = true;
            guestButton.Click += guestButton_Click;
            // 
            // loginButton
            // 
            loginButton.Location = new Point(153, 186);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(75, 23);
            loginButton.TabIndex = 1;
            loginButton.Text = "Войти";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(101, 88);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 2;
            label1.Text = "Логин";
            label1.Click += label1_Click;
            // 
            // loginTextBox
            // 
            loginTextBox.Location = new Point(145, 85);
            loginTextBox.Name = "loginTextBox";
            loginTextBox.Size = new Size(174, 23);
            loginTextBox.TabIndex = 3;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(145, 114);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(174, 23);
            passwordTextBox.TabIndex = 5;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 117);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 4;
            label2.Text = "Пароль";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(378, 248);
            Controls.Add(passwordTextBox);
            Controls.Add(label2);
            Controls.Add(loginTextBox);
            Controls.Add(label1);
            Controls.Add(loginButton);
            Controls.Add(guestButton);
            Name = "Form1";
            Text = "Авторизация";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button guestButton;
        private Button loginButton;
        private Label label1;
        private TextBox loginTextBox;
        private TextBox passwordTextBox;
        private Label label2;
    }
}
