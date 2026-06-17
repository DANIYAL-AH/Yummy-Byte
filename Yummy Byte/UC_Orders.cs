using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Yummy_byte
{
    public partial class UC_Orders : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public UC_Orders()
        {
            InitializeComponent();
          
            LoadOrders();
        }


        private void LoadOrders()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                                string query = @"
                    SELECT 
                        O.OrderID,
                        CU.Name AS CustomerName,
                        ST.Name AS StaffName,
                        DP.Name AS DeliveryPartnerName,
                        O.Status,
                        O.TotalAmount,
                        O.OrderDate
                    FROM Orders O
                    LEFT JOIN Users CU ON O.CustomerID = CU.UserID
                    LEFT JOIN Users ST ON O.StaffID = ST.UserID
                    LEFT JOIN Users DP ON O.DeliveryPartnerID = DP.UserID
                ";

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
                    MessageBox.Show("Error loading orders: " + ex.Message);
                }
            }
        }

        private void UC_Orders_Load(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
