using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project_Hospital
{
    public partial class NurseForm : Form
    {
        private string username;
        private string connectionString = "Server=localhost;Database=project_shari;User ID=root;Password=root;"; // Update with your connection details

        // Constructor accepting username
        public NurseForm(string username)
        {
            this.username = username;
            InitializeComponent();
            this.Load += NurseForm_Load;  // Attach the event handler after initialization
        }

        public NurseForm()
        {
        }

        // Event handler for form load
        private void NurseForm_Load(object sender, EventArgs e)
        {
            // Populate ComboBox with filter options only once
            if (comboBox1.Items.Count == 0)  // Check if the ComboBox is empty
            {
                comboBox1.Items.Add("Nurse Name");
                comboBox1.Items.Add("Department Name");
                comboBox1.Items.Add("Position");
                comboBox1.SelectedIndex = 0;  // Set default selection to "Nurse Name"
            }
        }

        // Button click event for button1 (Nurses)
        private void button1_Click(object sender, EventArgs e)
        {
            // Fetch and display data from Nurses table
            string query = "SELECT employee_id, name, position, ssn FROM Nurses";
            DataTable dt = ExecuteQuery(query);

            if (dt.Rows.Count > 0)
            {
                // Set the DataGridView's data source
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("No nurse data found.");
            }
        }

        // Button click event for button2 (Appointments)
        private void button2_Click(object sender, EventArgs e)
        {
            Appointment appointmentForm = new Appointment();
            appointmentForm.Show();
        }

        // Button click event for button3 (On Call)
        private void button3_Click(object sender, EventArgs e)
        {
            // Fetch and display data from On_Call table
            string query = "SELECT nurse, block_floor, block_code, start, end FROM On_Call";
            DataTable dt = ExecuteQuery(query);

            if (dt.Rows.Count > 0)
            {
                // Set the DataGridView's data source
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("No on-call data found.");
            }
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
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message);
            }

            return dt;
        }

        // DataGridView cell content click event handler (if needed)
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Example functionality for handling cell clicks (this can be expanded as needed)
            if (e.RowIndex >= 0) // Ensure it's not a header row
            {
                var clickedCellValue = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                MessageBox.Show($"Cell clicked: Row {e.RowIndex}, Column {e.ColumnIndex} with value {clickedCellValue}");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Please enter a search term.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = string.Empty;
            string selectedFilter = comboBox1.SelectedItem.ToString();

            // Define query based on selected filter
            switch (selectedFilter)
            {
                case "Nurse Name":
                    query = @"
                        SELECT 
                            n.employee_id AS 'Nurse ID',
                            n.name AS 'Nurse Name',
                            n.position AS 'Position',
                            n.ssn AS 'SSN',
                            d.name AS 'Department',
                            oc.block_floor AS 'On Call Floor',
                            oc.block_code AS 'On Call Block',
                            oc.start AS 'On Call Start Time',
                            oc.end AS 'On Call End Time'
                        FROM Nurses n
                        LEFT JOIN On_Call oc ON n.employee_id = oc.nurse
                        LEFT JOIN Departments d ON oc.block_code = d.department_id
                        WHERE n.name LIKE CONCAT('%', @SearchText, '%');";
                    break;

                case "Department Name":
                    query = @"
                        SELECT 
                            n.employee_id AS 'Nurse ID',
                            n.name AS 'Nurse Name',
                            n.position AS 'Position',
                            n.ssn AS 'SSN',
                            d.name AS 'Department',
                            oc.block_floor AS 'On Call Floor',
                            oc.block_code AS 'On Call Block',
                            oc.start AS 'On Call Start Time',
                            oc.end AS 'On Call End Time'
                        FROM Nurses n
                        LEFT JOIN On_Call oc ON n.employee_id = oc.nurse
                        LEFT JOIN Departments d ON oc.block_code = d.department_id
                        WHERE d.name LIKE CONCAT('%', @SearchText, '%');";
                    break;

                case "Position":
                    query = @"
                        SELECT 
                            n.employee_id AS 'Nurse ID',
                            n.name AS 'Nurse Name',
                            n.position AS 'Position',
                            n.ssn AS 'SSN',
                            d.name AS 'Department',
                            oc.block_floor AS 'On Call Floor',
                            oc.block_code AS 'On Call Block',
                            oc.start AS 'On Call Start Time',
                            oc.end AS 'On Call End Time'
                        FROM Nurses n
                        LEFT JOIN On_Call oc ON n.employee_id = oc.nurse
                        LEFT JOIN Departments d ON oc.block_code = d.department_id
                        WHERE n.position LIKE CONCAT('%', @SearchText, '%');";
                    break;

                default:
                    MessageBox.Show("Please select a valid filter option.");
                    return;
            }

            // Execute the query with the search term
            DisplayDataWithParameter(query, searchText);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Optional functionality when the text in the textbox changes (e.g., live search)
        }

        // Method to display data with parameterized query
        private void DisplayDataWithParameter(string query, string parameterValue)
        {
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchText", parameterValue);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Create an instance of the StaysForm
            Stays staysForm = new Stays();

            // Hide the current form
            this.Hide();

            // Show the StaysForm
            staysForm.FormClosed += (s, args) => this.Show(); // Ensure the current form is shown again when StaysForm is closed
            staysForm.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Empty implementation, add logic if needed later
        }
        private void NurseForm_Load_1(object sender, EventArgs e)
        {
            // Empty function, no logic
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Implement any necessary logic when the ComboBox selection changes
        }
    }
}

