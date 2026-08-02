using System;
using System.Data;
using System.Data.SqlClient; // For SQL Server. Use MySql.Data.MySqlClient for MySQL.
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project_Hospital
{
    public partial class Appointment : Form
    {
        private string connectionString = "Server=localhost;Database=project_shari;User Id=root;Password=root;";

        public Appointment()
        {
            InitializeComponent();
        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            // Load initial data if needed
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Fetch Appointments
            string query = @"
                SELECT a.appointment_id, 
                       p.name AS PatientName, 
                       n.name AS NurseName, 
                       ph.name AS PhysicianName, 
                       a.start, a.end, a.examination_room
                FROM Appointments a
                LEFT JOIN Patients p ON a.patient = p.ssn
                LEFT JOIN Nurses n ON a.prep_nurse = n.employee_id
                LEFT JOIN Physicians ph ON a.physician = ph.employee_id;";

            LoadDataIntoGrid(query);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Fetch Prescribes
            string query = @"
                SELECT ps.physician, ph.name AS PhysicianName, 
                       ps.patient, p.name AS PatientName, 
                       m.name AS MedicationName, 
                       ps.date, ps.dose
                FROM Prescribes ps
                LEFT JOIN Physicians ph ON ps.physician = ph.employee_id
                LEFT JOIN Patients p ON ps.patient = p.ssn
                LEFT JOIN Medication m ON ps.medication = m.code;";

            LoadDataIntoGrid(query);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Fetch Medication
            string query = @"
                SELECT m.code, m.name, m.brand, m.description
                FROM Medication m;";

            LoadDataIntoGrid(query);
        }

        private void LoadDataIntoGrid(string query)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell click events if needed
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Search query based on patient name
            string patientName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(patientName))
            {
                MessageBox.Show("Please enter a patient name to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"
                SELECT a.appointment_id, 
                       p.name AS PatientName, 
                       n.name AS NurseName, 
                       ph.name AS PhysicianName, 
                       a.start, a.end, a.examination_room
                FROM Appointments a
                LEFT JOIN Patients p ON a.patient = p.ssn
                LEFT JOIN Nurses n ON a.prep_nurse = n.employee_id
                LEFT JOIN Physicians ph ON a.physician = ph.employee_id
                WHERE p.name LIKE @PatientName;";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PatientName", $"%{patientName}%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        if (dataTable.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dataTable;
                        }
                        else
                        {
                            MessageBox.Show("No appointments found for the specified patient name.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


