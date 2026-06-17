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
    public partial class UC_Cart : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        private int customerID; // To store the CustomerID
        public UC_Cart(int custID)
        {
            InitializeComponent();
            customerID = custID; // Store the CustomerID
            LoadCart();

        }
        private void LoadCart()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT c.CartID, d.Name AS DishName, c.Quantity, d.Price, (c.Quantity * d.Price) AS TotalPrice " +
                               "FROM Cart c " +
                               "JOIN Dishes d ON c.DishID = d.DishID " +
                               "WHERE c.CustomerID = @CustomerID";

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@CustomerID", customerID); // Replace with actual customer ID
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCart.DataSource = dt; // Assign the result to the DataGridView for the cart
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading cart: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteCartItem(int cartID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Cart WHERE CartID = @CartID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CartID", cartID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item removed from cart successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload the cart to reflect changes
                    LoadCart();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting item from cart: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Cancelbtn_Click(object sender, EventArgs e)
        {

            // Check if there's a selected row in the DataGridView
            if (dgvCart.SelectedRows.Count > 0)
            {
                // Assuming the first selected row is the one we're working with
                DataGridViewRow selectedRow = dgvCart.SelectedRows[0];

                // Extract the DishID
                int CartID = Convert.ToInt32(selectedRow.Cells["CartID"].Value);

                // Get the Price
                //decimal price = Convert.ToDecimal(selectedRow.Cells["Price"].Value);

               

                // Display the total price in a message box
                //MessageBox.Show($"Total Price for {quantity} items: {totalPrice:C}", "Total Price", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Call a method to add the selected item to the cart
                DeleteCartItem(CartID);
                


            }
            else
            {
                // Handle case when no row is selected
                MessageBox.Show("Please select a dish before ordering.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "Delete")
            //{
            //    // Get the CartID of the selected row
            //    int cartID = Convert.ToInt32(dgvCart.Rows[e.RowIndex].Cells["CartID"].Value);

            //    // Call the deletion method
            //    DeleteCartItem(cartID);
            //}
        }


        private void UC_Cart_Load(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

      
    }
}
