using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Project_Hospital;

namespace HospitalManagementSystem
{
    public partial class DoctorForm : Form
    {
        public DoctorForm(string username)
        {
            InitializeComponent();
        }

        public DoctorForm()
        {
        }

        // Form Load event to initialize the form
        private void DoctorForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Ensure the ComboBox is populated with search criteria
                comboBox1.Items.Clear();  // Clear existing items if any
                comboBox1.Items.AddRange(new string[] { "Name", "ID", "Department", "Patient Name" });
                comboBox1.SelectedIndex = 0; // Default selection to the first item
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Display button click event for Physicians table
        private void button1_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    p.employee_id AS 'Physician ID',
                    p.name AS 'Physician Name',
                    p.position AS 'Position',
                    p.ssn AS 'SSN'
                FROM 
                    Physicians p";

            DisplayData(query);
        }

        // Display button click event for Departments table
        private void button2_Click(object sender, EventArgs e)
        {
            Department departmentForm = new Department();
            departmentForm.Show();
        }

        // Display button click event for Trained In table
        private void button3_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    p.name AS 'Physician Name',
                    pr.name AS 'Treatment',
                    ti.certification_date AS 'Certification Date',
                    ti.certification_expires AS 'Certification Expiry'
                FROM 
                    Trained_In ti
                JOIN 
                    Physicians p ON ti.physician = p.employee_id
                JOIN 
                    Processes pr ON ti.treatment = pr.code";

            DisplayData(query);
        }

        // Display button click event for Stays table
        private void button4_Click(object sender, EventArgs e)
        {
            Stays staysForm = new Stays();
            staysForm.Show();
        }

        // Display button click event for Appointments table
        private void button5_Click(object sender, EventArgs e)
        {
            Appointment appointmentForm = new Appointment();
            appointmentForm.Show();
        }

        // Method to display data in DataGridView
        private void DisplayData(string query)
        {
            string connectionString = "Server=localhost;Database=project_shari;User ID=root;Password=root;";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            string searchValue = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Please enter a value to search.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedCriteria = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedCriteria))
            {
                MessageBox.Show("Please select a search criteria.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = BuildQuery(selectedCriteria, searchValue);

            DisplayDataWithParameter(query, searchValue);
        }

        private string BuildQuery(string selectedCriteria, string searchValue)
        {
            switch (selectedCriteria)
            {
                case "Name":
                    return @"
                SELECT 
                    p.employee_id AS 'Doctor ID',
                    p.name AS 'Doctor Name',
                    p.position AS 'Position',
                    p.ssn AS 'SSN'
                FROM Physicians p
                WHERE p.name LIKE CONCAT('%', @SearchValue, '%')";

                case "ID":
                    return @"
                SELECT 
                    p.employee_id AS 'Doctor ID',
                    p.name AS 'Doctor Name',
                    p.position AS 'Position',
                    p.ssn AS 'SSN'
                FROM Physicians p
                WHERE p.employee_id = @SearchValue";

                case "Department":
                    return @"
                SELECT 
                    p.employee_id AS 'Doctor ID',
                    p.name AS 'Doctor Name',
                    d.name AS 'Department'
                FROM Physicians p
                JOIN Affiliated_With af ON p.employee_id = af.physician
                JOIN Departments d ON af.department = d.department_id
                WHERE d.name LIKE CONCAT('%', @SearchValue, '%')";

                case "Patient Name":
                    return @"
                SELECT 
                    p.employee_id AS 'Doctor ID',
                    p.name AS 'Doctor Name',
                    pt.name AS 'Patient Name'
                FROM Physicians p
                JOIN Patients pt ON pt.pcp = p.employee_id
                WHERE pt.name LIKE CONCAT('%', @SearchValue, '%')";

                default:
                    throw new InvalidOperationException("Invalid search criteria.");
            }
        }


        // Method to display data with parameterized query
        private void DisplayDataWithParameter(string query, string parameterValue)
        {
            string connectionString = "Server=localhost;Database=project_shari;User ID=root;Password=root;";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchValue", parameterValue);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle actions for combo box selection changes, if necessary
            string selectedCriteria = comboBox1.SelectedItem?.ToString();
           
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void DoctorForm_Load_1(object sender, EventArgs e)
        {
            try
            {
                // Ensure the ComboBox is populated with search criteria
                comboBox1.Items.Clear();  // Clear existing items if any
                comboBox1.Items.AddRange(new string[] { "Name", "ID", "Department", "Patient Name" });
                comboBox1.SelectedIndex = 0; // Default selection to the first item
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
