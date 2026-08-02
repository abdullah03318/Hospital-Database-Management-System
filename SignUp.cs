using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project_Hospital
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        // Event handler for Confirm button (button3_Click)
        private void button3_Click(object sender, EventArgs e)
        {
            string username = textBox2.Text.Trim(); // Username from textBox2
            string password = textBox1.Text.Trim(); // Password from textBox1
            string role = comboBox1.SelectedItem?.ToString(); // Selected role from comboBox1

            // Validation for empty fields
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please fill in all fields, including selecting a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate password strength
            if (!IsPasswordStrong(password))
            {
                MessageBox.Show("Password must be at least 8 characters long and include an uppercase letter, a lowercase letter, a number, and a special character.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hash the password
            string hashedPassword = HashPassword(password);

            // Add the user to the database
            if (CreateUser(username, hashedPassword, role))
            {
                MessageBox.Show("Sign-up successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Close the SignUp form and return to Form1
                this.Close();
            }
            else
            {
                MessageBox.Show("An error occurred while creating the account. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler for Back button (button1_Click)
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the SignUp form
        }

        // Helper method to validate password strength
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

        // Helper method to hash the password using SHA-256
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Helper method to create a new user in the database
        private bool CreateUser(string username, string hashedPassword, string role)
        {
            string connectionString = "Server=localhost;Database=project_shari;User Id=root;Password=root;";
            string query = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)";

            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@role", role);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0; // Return true if a row was inserted
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // ComboBox selection change event
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optionally, you can handle any additional logic when the selected role changes
        }

        // Method to navigate to the respective form based on the role
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void SignUp_Load(object sender, EventArgs e)
        {
            // Initialize the ComboBox with role options
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Admin");
            comboBox1.Items.Add("Patient");
            comboBox1.Items.Add("Doctor"); // Added Doctor role
            comboBox1.Items.Add("Nurse");  // Added Nurse role

            // Mask the password field by default
            textBox1.PasswordChar = '*';  // This will mask the password entered
        }
    }
}
