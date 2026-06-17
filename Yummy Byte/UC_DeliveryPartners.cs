using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace Yummy_byte
{
    public partial class UC_DeliveryPartners : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;

        public UC_DeliveryPartners()
        {
            InitializeComponent();
            LoadStaff();
        }

        private void LoadStaff()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID, Name, Email, Phone, CreatedAt FROM Users WHERE UserType = 'DeliveryPartner'";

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
                    MessageBox.Show("Error loading delivery partners: " + ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStaff();
        }

        //private void txtSearch_TextChanged(object sender, EventArgs e)
        //{
        //    if (dgvUsers.DataSource is DataTable dt)
        //    {
        //        dt.DefaultView.RowFilter = $"Name LIKE '%{txtSearch.Text}%' OR Email LIKE '%{txtSearch.Text}%'";
        //    }
        //}

        private void UC_DeliveryPartners_Load(object sender, EventArgs e)
        {
            // Optional: LoadStaff(); if needed on load
        }

        
    }
}
