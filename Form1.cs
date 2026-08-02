using HospitalManagementSystem;
using MySql.Data.MySqlClient;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Project_Hospital
{
    public partial class Form1 : Form
    {
        private string username;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(string username)
        {
            this.username = username;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateUser(username, password))
            {
                NavigateToRoleForm(username);
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateUser(string username, string password)
        {
            string hashedPassword = HashPassword(password);
            string query = "SELECT password, failed_attempts, last_failed_attempt FROM users WHERE username = @username";

            using (var connection = new MySqlConnection("Server=localhost;Database=project_shari;User ID=root;Password=root;"))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedPassword = reader["password"].ToString();
                                int failedAttempts = Convert.ToInt32(reader["failed_attempts"]);
                                DateTime? lastFailedAttempt = reader["last_failed_attempt"] as DateTime?;

                                if (failedAttempts >= 3 && lastFailedAttempt.HasValue)
                                {
                                    DateTime lockoutTime = lastFailedAttempt.Value.AddMinutes(10);
                                    if (DateTime.Now < lockoutTime)
                                    {
                                        MessageBox.Show("Your account is locked. Please try again after 10 minutes.", "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        return false;
                                    }
                                    else
                                    {
                                        ResetFailedAttempts(username);
                                    }
                                }

                                if (storedPassword == hashedPassword)
                                {
                                    ResetFailedAttempts(username);
                                    return true;
                                }
                                else
                                {
                                    IncrementFailedAttempts(username);
                                    return false;
                                }
                            }
                            else
                            {
                                MessageBox.Show("User not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return false;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void IncrementFailedAttempts(string username)
        {
            string query = "UPDATE users SET failed_attempts = failed_attempts + 1, last_failed_attempt = NOW() WHERE username = @username";

            using (var connection = new MySqlConnection("Server=localhost;Database=project_shari;User ID=root;Password=root;"))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ResetFailedAttempts(string username)
        {
            string query = "UPDATE users SET failed_attempts = 0, last_failed_attempt = NULL WHERE username = @username";

            using (var connection = new MySqlConnection("Server=localhost;Database=project_shari;User ID=root;Password=root;"))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void NavigateToRoleForm(string username)
        {
            string role = GetUserRole(username);

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Failed to retrieve user role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form targetForm = null;

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                targetForm = new UserManagementForm(username);
            }
            else if (role.Equals("Patient", StringComparison.OrdinalIgnoreCase))
            {
                targetForm = new PatientForm(username);
            }
            else if (role.Equals("Doctor", StringComparison.OrdinalIgnoreCase))
            {
                targetForm = new DoctorForm(username);
            }
            else if (role.Equals("Nurse", StringComparison.OrdinalIgnoreCase))
            {
                targetForm = new NurseForm(username);
            }
            else
            {
                MessageBox.Show("Invalid role assigned to the user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (targetForm != null)
            {
                this.Hide();
                targetForm.FormClosed += (sender, args) => this.Show();
                targetForm.ShowDialog();
            }
        }

        private string GetUserRole(string username)
        {
            string role = null;
            string query = "SELECT role FROM users WHERE username = @username";

            using (var connection = new MySqlConnection("Server=localhost;Database=project_shari;User ID=root;Password=root;"))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                role = reader["role"].ToString();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return role;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SignUp signUpForm = new SignUp();
            this.Hide();
            signUpForm.FormClosed += (s, args) => this.Show();
            signUpForm.ShowDialog();
        }

        private bool IsPasswordStrong(string password)
        {
            if (password.Length < 8)
                return false;

            bool hasUpperCase = false;
            bool hasLowerCase = false;
            bool hasDigit = false;
            bool hasSpecialChar = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpperCase = true;
                else if (char.IsLower(c)) hasLowerCase = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecialChar = true;

                if (hasUpperCase && hasLowerCase && hasDigit && hasSpecialChar)
                    return true;
            }

            return false;
        }

        private bool CreateUser(string username, string hashedPassword)
        {
            string query = "INSERT INTO users (username, password) VALUES (@username, @password)";

            using (var connection = new MySqlConnection("Server=localhost;Database=project_shari;User ID=root;Password=root;"))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", hashedPassword);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
        }
    }
}
