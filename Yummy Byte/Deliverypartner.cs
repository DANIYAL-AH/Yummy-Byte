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
    public partial class Deliverypartner : UserControl
    {
        private int customerID; // To store the CustomerID
        

        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public Deliverypartner(int ID)
        {
            InitializeComponent();
            customerID = ID;
            LoadAssignedDeliveries(customerID);
        }

        private void LoadAssignedDeliveries(int deliveryPartnerID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT AssignmentID, OrderID, AssignedAt, Status, Notes
            FROM DeliveryAssignments
            WHERE DeliveryPartnerID = @DeliveryPartnerID AND Status = 'Assigned'";

                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DeliveryPartnerID", deliveryPartnerID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvDishes.DataSource = dt; // Assuming you have a DataGridView named 'dgvDeliveries'
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading assigned deliveries: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnMarkDone_Click(object sender, EventArgs e)
        {
           
        }

        private void MarkDonebtn_Click(object sender, EventArgs e)
        {
            if (dgvDishes.SelectedRows.Count > 0)
            {
                int assignmentID = Convert.ToInt32(dgvDishes.SelectedRows[0].Cells["AssignmentID"].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE DeliveryAssignments SET Status = 'Delivered' WHERE AssignmentID = @AssignmentID";

                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@AssignmentID", assignmentID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Status updated to Delivered!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reload the deliveries list

                            LoadAssignedDeliveries(customerID);
                        }
                        else
                        {
                            MessageBox.Show("Failed to update status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a delivery to mark as done.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Deliverypartner_Load(object sender, EventArgs e)
        {

        }
    }
}
