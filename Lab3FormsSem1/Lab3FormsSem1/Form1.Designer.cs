namespace Lab3FormsSem1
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
            txtUsername = new TextBox();
            label1 = new Label();
            txtEmail = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            label4 = new Label();
            btnRegister = new Button();
            btnTogglePassword = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(230, 44);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(232, 31);
            txtUsername.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(300, 6);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 1;
            label1.Text = "Username";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(230, 130);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(232, 31);
            txtEmail.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(314, 102);
            label2.Name = "label2";
            label2.Size = new Size(54, 25);
            label2.TabIndex = 3;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(300, 201);
            label3.Name = "label3";
            label3.Size = new Size(87, 25);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(230, 229);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(232, 31);
            txtPassword.TabIndex = 5;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(230, 319);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(232, 31);
            txtConfirmPassword.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(267, 291);
            label4.Name = "label4";
            label4.Size = new Size(158, 25);
            label4.TabIndex = 6;
            label4.Text = "Confirm password";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.HighlightText;
            btnRegister.Location = new Point(259, 378);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(166, 60);
            btnRegister.TabIndex = 10;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.BackColor = SystemColors.Window;
            btnTogglePassword.Location = new Point(478, 229);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(36, 36);
            btnTogglePassword.TabIndex = 11;
            btnTogglePassword.Text = "🔒";
            btnTogglePassword.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTogglePassword);
            Controls.Add(btnRegister);
            Controls.Add(txtConfirmPassword);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtEmail);
            Controls.Add(label1);
            Controls.Add(txtUsername);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private Label label1;
        private TextBox txtEmail;
        private Label label2;
        private Label label3;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Label label4;
        private Button btnRegister;
        private Button btnTogglePassword;
    }
}
