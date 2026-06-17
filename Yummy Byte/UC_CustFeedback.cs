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
    public partial class UC_CustFeedback : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        private int customerID; // To store the CustomerID
        public UC_CustFeedback(int id)
        {
            InitializeComponent();
            customerID = id; // Store the CustomerID
        }

        private void txtComment_TextChanged(object sender, EventArgs e)
        {

        }

        private void QuantityPad_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnRate_Click(object sender, EventArgs e)
        {
        }

        private void LoadFeedback()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT FeedbackID, OrderID, Comments, Rating, CreatedAt " +
                               "FROM Feedback " +
                               "WHERE CustomerID = @CustomerID";

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@CustomerID", customerID); // Replace with actual customer ID
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDishes.DataSource = dt; // Assign the result to the DataGridView for feedback
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading feedback: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void SubmitFeedback(int orderID, string comments, int rating)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Feedback (CustomerID, OrderID, Comments, Rating, CreatedAt) " +
                               "VALUES (@CustomerID, @OrderID, @Comments, @Rating, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerID); // Replace with actual customer ID
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@Comments", comments);
                cmd.Parameters.AddWithValue("@Rating", rating);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Feedback submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload the feedback data to reflect changes
                    LoadFeedback();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error submitting feedback: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Orderbtn_Click(object sender, EventArgs e)
        {

            // Validate inputs
            if (dgvDishes.SelectedRows.Count > 0 &&
                !string.IsNullOrWhiteSpace(txtComment.Text) &&
                QuantityPad.Value >= 1 && QuantityPad.Value <= 5) // Use NumericUpDown for validation
            {
                // Get the selected order ID
                DataGridViewRow selectedRow = dgvDishes.SelectedRows[0];
                int orderID = Convert.ToInt32(selectedRow.Cells["OrderID"].Value);

                // Get comments and rating
                string comments = txtComment.Text;
                int rating = (int)QuantityPad.Value; // Get numeric rating from the NumericUpDown control

                // Submit feedback
                SubmitFeedback(orderID, comments, rating);

                // Clear input fields after submission
                txtComment.Clear();
                QuantityPad.Value = 1; // Reset NumericUpDown to the minimum value
            }
            else
            {
                MessageBox.Show("Please enter valid comments and select a rating between 1 and 5.",
                                "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }




        private void UC_CustFeedback_Load(object sender, EventArgs e)
        {

        }
    }
}
