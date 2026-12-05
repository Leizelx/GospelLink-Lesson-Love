
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GospelLink
{
    public partial class RegisterForm : Form
    {
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkShowPassword;
        private RoundedButton btnRegister;

        public RegisterForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "GospelLink - Register";
            Size = new Size(500, 620);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(241, 243, 248);

            Label title = new Label();
            title.Text = "Create Account";
            title.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(15, 29, 49);
            title.Location = new Point(90, 35);
            title.AutoSize = true;

            Label subtitle = new Label();
            subtitle.Text = "Join GospelLink today!";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(155, 80);
            subtitle.AutoSize = true;

            AddLabel("Full Name", 65, 130);
            txtFullName = CreateTextBox("Enter your full name", 65, 155);

            AddLabel("Username", 65, 210);
            txtUsername = CreateTextBox("Create a username", 65, 235);

            AddLabel("Password", 65, 290);
            txtPassword = CreateTextBox("Create a password", 65, 315);
            txtPassword.UseSystemPasswordChar = true;

            AddLabel("Confirm Password", 65, 370);
            txtConfirmPassword = CreateTextBox(
                "Confirm your password", 65, 395);
            txtConfirmPassword.UseSystemPasswordChar = true;

            chkShowPassword = new CheckBox();
            chkShowPassword.Text = "Show Password";
            chkShowPassword.Location = new Point(65, 435);
            chkShowPassword.AutoSize = true;

            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar =
                    !chkShowPassword.Checked;

                txtConfirmPassword.UseSystemPasswordChar =
                    !chkShowPassword.Checked;
            };

            btnRegister = new RoundedButton();
            btnRegister.Text = "Create Account";
            btnRegister.Location = new Point(65, 475);
            btnRegister.Size = new Size(350, 45);
            btnRegister.BackColor = Color.FromArgb(62, 57, 205);
            btnRegister.ForeColor = Color.White;
            btnRegister.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold);
            btnRegister.Radius = 9;
            btnRegister.Cursor = Cursors.Hand;

            // Connect button to registration method
            btnRegister.Click += BtnRegister_Click;

            Label backToLogin = new Label();
            backToLogin.Text = "Already have an account? Sign In";
            backToLogin.Font = new Font("Segoe UI", 9);
            backToLogin.ForeColor = Color.FromArgb(65, 60, 190);
            backToLogin.Location = new Point(125, 540);
            backToLogin.AutoSize = true;
            backToLogin.Cursor = Cursors.Hand;

            backToLogin.Click += (s, e) => Close();

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(chkShowPassword);
            Controls.Add(btnRegister);
            Controls.Add(backToLogin);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);
            label.Location = new Point(x, y);
            label.AutoSize = true;

            Controls.Add(label);
        }

        private TextBox CreateTextBox(
            string placeholder, int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Font = new Font("Segoe UI", 10);
            txt.Location = new Point(x, y);
            txt.Size = new Size(350, 30);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.PlaceholderText = placeholder;

            Controls.Add(txt);
            return txt;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please fill in all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Registration Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show(
                    "Password must be at least 6 characters.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.RegisterUser(
                    fullName,
                    username,
                    password);

                MessageBox.Show(
                    "Your account has been created successfully!",
                    "Registration Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "Username already exists. Please choose another username.",
                    "Duplicate Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Registration failed: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
