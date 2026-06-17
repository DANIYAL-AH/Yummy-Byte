using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yummy_byte
{
    public partial class TrackRunningOrders : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public TrackRunningOrders()
        {
            InitializeComponent();
            LoadAssignedOrders();
        }

        private void LoadAssignedOrders()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                da.AssignmentID,
                o.OrderID,
                o.TotalAmount,
                o.Status AS OrderStatus,
                da.Status AS AssignmentStatus,
                da.AssignedAt,
                u.Name AS DeliveryPartnerName
            FROM DeliveryAssignments da
            INNER JOIN Orders o ON da.OrderID = o.OrderID
            INNER JOIN Users u ON da.DeliveryPartnerID = u.UserID
        ";

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvOders.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading assigned orders: " + ex.Message);
                }
            }
        }

        private void TrackRunningOrders_Load(object sender, EventArgs e)
        {

        }
    }
}
