using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace Yummy_byte
{
    public partial class UC_Staff : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;

        public UC_Staff()
        {
            InitializeComponent();
            LoadStaff();
        }

        private void LoadStaff()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID, Name, Email, Phone, CreatedAt FROM Users WHERE UserType = 'Staff'";

                try
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUsers.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading staff: " + ex.Message);
                }
            }
        }

        private void UC_Staff_Load(object sender, EventArgs e)
        {
            // Optional: LoadStaff(); if needed on load
        }
    }
}
