using System;
using System.Windows.Forms;
using HospitalManagementSystem;

namespace Project_Hospital
{
    public partial class UserManagementForm : Form
    {
        private string username;

        // Default constructor
        public UserManagementForm()
        {
            InitializeComponent();
        }

        // Constructor to pass username
        public UserManagementForm(string username)
        {
            InitializeComponent(); // Ensure the form initializes components
            this.username = username;
        }

        // Event for when the form loads
        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            // Display the logged-in user's name
            if (!string.IsNullOrEmpty(username))
            {
                this.Text = $"User Management - Welcome {username}";
            }

            // Populate the combo box with options
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Doctor");
            comboBox1.Items.Add("Nurse");
            comboBox1.Items.Add("Patient");
            comboBox1.SelectedIndex = -1; // No default selection
        }

        // Button to log out and return to the login screen
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the current form
            Application.Restart(); // Restart the application (takes user back to login)
        }

        // Button to exit the application
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); // Exit the application
        }

        // Event for combo box selection to open the respective form
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a role from the dropdown.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedRole = comboBox1.SelectedItem.ToString();

            switch (selectedRole)
            {
                case "Doctor":
                    OpenRoleForm(new DoctorForm(username));
                    break;
                case "Nurse":
                    OpenRoleForm(new NurseForm(username));
                    break;
                case "Patient":
                    OpenRoleForm(new PatientForm(username));
                    break;
                default:
                    MessageBox.Show("Invalid selection. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        // Method to open the selected form
        private void OpenRoleForm(Form roleForm)
        {
            this.Hide(); // Hide the UserManagementForm
            roleForm.FormClosed += (s, args) => this.Show(); // Show this form again when the role form is closed
            roleForm.Show(); // Open the selected role's form
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}


