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
    public partial class AssignOrder : UserControl
    {
        

        private int StaffID;
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public AssignOrder(int ID)
        {
            InitializeComponent();
            LoadDeliveryPartners();
            LoadUnassignedOrders();
            StaffID = ID;
        }



        private void LoadDeliveryPartners()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID, Name FROM Users WHERE UserType = 'DeliveryPartner'";

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDeliveryPartners.DataSource = dt; // OR populate a ComboBox
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading delivery partners: " + ex.Message);
                }
            }
        }
        private void LoadUnassignedOrders()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT 
    O.OrderID,
    D.Name AS DishName,
    O.TotalAmount AS TotalPrice,
    O.Status
FROM 
    Orders O
JOIN 
    OrderDetails OD ON O.OrderID = OD.OrderID
JOIN 
    Dishes D ON OD.DishID = D.DishID
WHERE 
    O.Status != 'Delivered';

            ";

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvOrders.DataSource = dt; // Assuming you have a DataGridView named 'dgvOrders'
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading unassigned orders: " + ex.Message);
                }
            }
        }



        private void AssignDeliveryPartner(int staffID, int deliveryPartnerID, int orderID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            INSERT INTO DeliveryAssignments (StaffID, DeliveryPartnerID, OrderID)
            VALUES (@StaffID, @DeliveryPartnerID, @OrderID)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@StaffID", staffID); // logged-in staff
                cmd.Parameters.AddWithValue("@DeliveryPartnerID", deliveryPartnerID);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error assigning delivery partner: " + ex.Message);
                }
            }
        }

        private void Assignbtn_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0 && dgvDeliveryPartners.SelectedRows.Count > 0)
            {
                int orderID = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);
                int deliveryPartnerID = Convert.ToInt32(dgvDeliveryPartners.SelectedRows[0].Cells["UserID"].Value);

                //int staffID = StaffID; // Get staff ID from login/session

                AssignDeliveryPartner(StaffID, deliveryPartnerID, orderID);
            }
            else
            {
                MessageBox.Show("Please select both an order and a delivery partner!", "Selection Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void AssignOrder_Load(object sender, EventArgs e)
        {

        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
