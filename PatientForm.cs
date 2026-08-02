using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project_Hospital
{
    public partial class PatientForm : Form
    {
        private string username;
        private string connectionString = "Server=localhost;Database=project_shari;User ID=root;Password=root;"; // Update with your connection details

        // Constructor accepting username
        public PatientForm(string username)
        {
            this.username = username;
            InitializeComponent();
            this.Load += PatientForm_Load;  // Attach the event handler after initialization
        }

        public PatientForm()
        {
        }

        // Event handler for form load
        private void PatientForm_Load(object sender, EventArgs e)
        {
            // Populate ComboBox with filter options only once
            if (comboBox1.Items.Count == 0)  // Check if the ComboBox is empty
            {
                comboBox1.Items.Add("Patient Name");
                comboBox1.Items.Add("Department Name");
                comboBox1.Items.Add("Insurance ID");
                comboBox1.SelectedIndex = 0;  // Set default selection to "Patient Name"
            }
        }

        // Button click event for button1 (Patient)
        private void button1_Click(object sender, EventArgs e)
        {
            // Fetch and display data from Patients table
            string query = "SELECT ssn, name, address, phone, insurance_id, pcp FROM Patients";
            DataTable dt = ExecuteQuery(query);

            if (dt.Rows.Count > 0)
            {
                // Set the DataGridView's data source to display patient data
                dataGridView1.DataSource = dt;
            }
        }

        // Button click event for button2 (Appointments)
        private void button2_Click(object sender, EventArgs e)
        {
            // Fetch and display data from Appointments table
            Appointment appointmentForm = new Appointment();
            appointmentForm.Show();
        }

        // Button click event for button3 (On Call)
        private void button3_Click(object sender, EventArgs e)
        {
            // Open the Stays form when the button is clicked
            Stays staysForm = new Stays();
            staysForm.Show();
        }

        // Method to execute SQL query and return the results as a DataTable
        private DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.Fill(dt);
                }
            }
            catch (Exception)
            {
                // Handle any errors here if needed
            }

            return dt;
        }

        // Method to execute search query and update DataGridView
        private void ExecuteSearchQuery(string query, string searchText)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Use parameterized query to avoid SQL injection
                        cmd.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");

                        // Execute the query and fill the DataTable with results
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // If results are found, bind them to the DataGridView
                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            dataGridView1.DataSource = null; // Or clear the DataGridView if no results
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Handle exceptions silently or log them as needed
            }
        }

        // Event handler for ComboBox selection change
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the selected filter option from the combo box
            string selectedFilter = comboBox1.SelectedItem.ToString();

            // Get the search text entered in the textbox
            string searchText = textBox1.Text.Trim();

            // Only run the query if there is some text in the search box
            if (string.IsNullOrEmpty(searchText))
            {
                return; // If no search term is entered, do not proceed
            }

            // Define the query based on the selected filter option
            string query = string.Empty;

            switch (selectedFilter)
            {
                case "Patient Name":
                    query = @"
                        SELECT 
                            p.ssn AS 'Patient SSN',
                            p.name AS 'Patient Name',
                            p.address AS 'Address',
                            p.phone AS 'Phone',
                            p.insurance_id AS 'Insurance ID',
                            p.pcp AS 'Primary Care Physician',
                            d.name AS 'Department Name'
                        FROM 
                            Patients p
                        LEFT JOIN 
                            Departments d ON p.pcp = d.head
                        WHERE 
                            p.name LIKE @SearchText";
                    break;

                case "Department Name":
                    query = @"
                        SELECT 
                            p.ssn AS 'Patient SSN',
                            p.name AS 'Patient Name',
                            p.address AS 'Address',
                            p.phone AS 'Phone',
                            p.insurance_id AS 'Insurance ID',
                            p.pcp AS 'Primary Care Physician',
                            d.name AS 'Department Name'
                        FROM 
                            Patients p
                        LEFT JOIN 
                            Departments d ON p.pcp = d.head
                        WHERE 
                            d.name LIKE @SearchText";
                    break;

                case "Insurance ID":
                    query = @"
                        SELECT 
                            p.ssn AS 'Patient SSN',
                            p.name AS 'Patient Name',
                            p.address AS 'Address',
                            p.phone AS 'Phone',
                            p.insurance_id AS 'Insurance ID',
                            p.pcp AS 'Primary Care Physician',
                            d.name AS 'Department Name'
                        FROM 
                            Patients p
                        LEFT JOIN 
                            Departments d ON p.pcp = d.head
                        WHERE 
                            p.insurance_id LIKE @SearchText";
                    break;

                default:
                    return; // If no valid filter option is selected, do nothing
            }

            // Execute the query with the entered search text
            ExecuteSearchQuery(query, searchText);
        }

        // Button click event for button5 (Search by patient name or other fields)
        private void button5_Click(object sender, EventArgs e)
        {
            // Get the patient's search term from the text box
            string searchText = textBox1.Text.Trim();

            // Check if search term is empty
            if (string.IsNullOrEmpty(searchText))
            {
                return; // If no search term, do nothing
            }

            // Get the selected filter from the combo box
            string selectedFilter = comboBox1.SelectedItem.ToString();

            // Define the query based on the selected filter
            string query = string.Empty;

            switch (selectedFilter)
            {
                case "Patient Name":
                    query = @"
                        SELECT 
                            p.ssn AS 'Patient SSN',
                            p.name AS 'Patient Name',
                            p.address AS 'Address',
                            p.phone AS 'Phone',
                            p.insurance_id AS 'Insurance ID',
                            p.pcp AS 'Primary Care Physician',
                            d.name AS 'Department Name'
                        FROM 
                            Patients p
                        LEFT JOIN 
                            Departments d ON p.pcp = d.head
                        WHERE 
                            p.name LIKE @SearchText";
                    break;

                case "Department Name":
                    query = @"
                        SELECT 
                            p.ssn AS 'Patient SSN',
                            p.name AS 'Patient Name',
                            p.address AS 'Address',
                            p.phone AS 'Phone',
                            p.insurance_id AS 'Insurance ID',
                            p.pcp AS 'Primary Care Physician',
                            d.name AS 'Department Name'
                        FROM 
                            Patients p
                        LEFT JOIN 
                            Departments d ON p.pcp = d.head
                        WHERE 
                            d.name LIKE @SearchText";
                    break;

                case "Insurance ID":
                    query = @"
                        SELECT 
                            p.ssn AS 'Patient SSN',
                            p.name AS 'Patient Name',
                            p.address AS 'Address',
                            p.phone AS 'Phone',
                            p.insurance_id AS 'Insurance ID',
                            p.pcp AS 'Primary Care Physician',
                            d.name AS 'Department Name'
                        FROM 
                            Patients p
                        LEFT JOIN 
                            Departments d ON p.pcp = d.head
                        WHERE 
                            p.insurance_id LIKE @SearchText";
                    break;

                default:
                    return; // If no valid filter is selected, do nothing
            }

            // Execute the query with the search term
            ExecuteSearchQuery(query, searchText);
        }

        // Button click event for button4 (Fetch all patient data)
        private void button4_Click(object sender, EventArgs e)
        {
            // Fetch and display all data from Patients table
            string query = "SELECT ssn, name, address, phone, insurance_id, pcp FROM Patients";
            DataTable dt = ExecuteQuery(query);

            if (dt.Rows.Count > 0)
            {
                // Set the DataGridView's data source to display patient data
                dataGridView1.DataSource = dt;
            }
            else
            {
                // If no data is found, do nothing or you can add a message here (without MessageBox)
                dataGridView1.DataSource = null;
            }
        }

        // Method to execute filter query based on selected ComboBox option
        private void ExecuteFilterQuery(string query, string searchText)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Handle errors silently or log them
            }
        }

        // Button click event for button6 (Close Form)
        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Empty implementation, add logic if needed later
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Empty implementation, add logic if needed later
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Add functionality for handling cell clicks if needed
            MessageBox.Show("Cell clicked: " + e.RowIndex.ToString() + ", " + e.ColumnIndex.ToString());
        }

    }
}
