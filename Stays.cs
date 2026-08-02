using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // Ensure you have MySQL.Data library installed.

namespace Project_Hospital
{
    public partial class Stays : Form
    {
        private string connectionString = "Server=localhost;Database=project_shari;User Id=root;Password=root;";

        public Stays()
        {
            InitializeComponent();
        }

        private void Stays_Load(object sender, EventArgs e)
        {
            // Optional: Load initial data or configure settings
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Stays query
            string query = @"
        SELECT s.patient, p.name AS PatientName, r.number AS RoomNumber, s.start, s.end
        FROM Stays s
        JOIN Patients p ON s.patient = p.ssn
        JOIN Rooms r ON s.room = r.number;";
            LoadDataIntoGrid(query);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Undergoes query
            string query = @"
        SELECT u.patient, p.name AS PatientName, pr.name AS ProcedureName, u.date, phy.name AS PhysicianName, n.name AS AssistingNurseName
        FROM Undergoes u
        JOIN Patients p ON u.patient = p.ssn
        JOIN Processes pr ON u.process = pr.code
        JOIN Physicians phy ON u.physician = phy.employee_id
        LEFT JOIN Nurses n ON u.assisting_nurse = n.employee_id;";
            LoadDataIntoGrid(query);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Processes query
            string query = @"
        SELECT code, name, cost
        FROM Processes;";
            LoadDataIntoGrid(query);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Rooms query
            string query = @"
        SELECT r.number AS RoomNumber, r.type AS RoomType, b.floor AS BlockFloor, b.code AS BlockCode, r.unavailable
        FROM Rooms r
        JOIN Blocks b ON r.block_floor = b.floor AND r.block_code = b.code;";
            LoadDataIntoGrid(query);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Books query
            string query = @"
        SELECT a.patient, p.name AS PatientName, a.start, a.end, a.examination_room, phy.name AS PhysicianName, n.name AS PrepNurseName
        FROM Appointments a
        JOIN Patients p ON a.patient = p.ssn
        JOIN Physicians phy ON a.physician = phy.employee_id
        LEFT JOIN Nurses n ON a.prep_nurse = n.employee_id;";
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
            // Optional: Handle cell click events if needed
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Search query based on patient name
            string patientName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(patientName))
            {
                MessageBox.Show("Please enter a patient name to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"
            SELECT s.patient, p.name AS PatientName, r.number AS RoomNumber, s.start, s.end,
                   pr.name AS ProcedureName, u.date AS ProcedureDate, phy.name AS PhysicianName,
                   n.name AS NurseName, a.start AS AppointmentStart, a.end AS AppointmentEnd
            FROM Patients p
            LEFT JOIN Stays s ON s.patient = p.ssn
            LEFT JOIN Rooms r ON s.room = r.number
            LEFT JOIN Undergoes u ON u.patient = p.ssn
            LEFT JOIN Processes pr ON u.process = pr.code
            LEFT JOIN Physicians phy ON u.physician = phy.employee_id
            LEFT JOIN Nurses n ON u.assisting_nurse = n.employee_id
            LEFT JOIN Appointments a ON a.patient = p.ssn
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
                            MessageBox.Show("No data found for the specified patient name.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

