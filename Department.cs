using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project_Hospital
{
    public partial class Department : Form
    {
        public Department()
        {
            InitializeComponent();
        }

        private void Department_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Departments Query
            string query = @"
                SELECT d.department_id, d.name AS DepartmentName, p.name AS DepartmentHead
                FROM Departments d
                LEFT JOIN Physicians p ON d.head = p.employee_id;";
            LoadDataIntoGrid(query);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Affiliated_With Query
            string query = @"
                SELECT aw.physician, phy.name AS PhysicianName, aw.department, d.name AS DepartmentName, aw.primary_affiliation
                FROM Affiliated_With aw
                JOIN Physicians phy ON aw.physician = phy.employee_id
                JOIN Departments d ON aw.department = d.department_id;";
            LoadDataIntoGrid(query);
        }

        private void LoadDataIntoGrid(string query)
        {
            // Your connection string here
            string connString = "Server=localhost;Database=project_shari;User Id=root;Password=root;";
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    // Open the connection
                    conn.Open();

                    // Create a data adapter
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(query, conn);

                    // Create a DataTable to hold the data
                    DataTable dataTable = new DataTable();

                    // Fill the DataTable with data from the query
                    dataAdapter.Fill(dataTable);

                    // Bind the data to the DataGridView
                    dataGridView1.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    // Handle the exception
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
