using System;
using System.Windows.Forms;

namespace Lab3FormsSem1
{
    public partial class Form1 : Form
    {
        private bool isPasswordVisible = false;
        public Form1()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            btnRegister.Click += btnRegisterClick;
            btnTogglePassword.Click += btnTogglePasswordClick;

            btnTogglePassword.Text = "🔒";
        }

        private void btnTogglePasswordClick(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtPassword.UseSystemPasswordChar = !isPasswordVisible;
            txtConfirmPassword.UseSystemPasswordChar = !isPasswordVisible;

            btnTogglePassword.Text = isPasswordVisible ? "🔓" : "🔒";
        }
        private void btnRegisterClick(object sender, EventArgs e)
        {
            try
            {
                Rules.ValidateUsername(txtUsername.Text);
                Rules.ValidateEmail(txtEmail.Text);
                Rules.ValidatePassword(txtPassword.Text);

                if (txtPassword.Text != txtConfirmPassword.Text)
                    throw new PasswordException("Passwords do not match");

                MessageBox.Show("Registration completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UsernameException ex)
            {
                ShowError(ex.Message, txtUsername);
            }
            catch (EmailException ex)
            {
                ShowError(ex.Message, txtEmail);
            }
            catch (PasswordException ex)
            {
                ShowError(ex.Message, txtPassword);
            }
        }

        private void ShowError(string message, TextBox field)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }
    }
}