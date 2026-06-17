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
    public partial class UC_Dishes : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        private int customerID; // To store the CustomerID

        public UC_Dishes(int custID)
        {
            InitializeComponent();
            customerID = custID; // Store the CustomerID
            LoadDishes();
        }

        private void LoadDishes()
        {
            // Now, you can use the customerID in your query or wherever you need it
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DishID, Name, Description, Price, 'Available'  FROM Dishes ";


                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDishes.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading dishes: " + ex.Message);
                }
            }
        }

        private void AddToCart(int dishID, int quantity)
        {
            

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Cart (CustomerID, DishID, Quantity) VALUES (@CustomerID, @DishID, @Quantity)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@CustomerID", customerID); // Replace this variable based on session
                cmd.Parameters.AddWithValue("@DishID", dishID);
                cmd.Parameters.AddWithValue("@Quantity", quantity);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item added to cart successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Orderbtn_Click(object sender, EventArgs e)
        {

            // Check if there's a selected row in the DataGridView
            if (dgvDishes.SelectedRows.Count > 0)
            {
                // Assuming the first selected row is the one we're working with
                DataGridViewRow selectedRow = dgvDishes.SelectedRows[0];

                // Extract the DishID
                int dishID = Convert.ToInt32(selectedRow.Cells["DishID"].Value);

                // Get the Price
                decimal price = Convert.ToDecimal(selectedRow.Cells["Price"].Value);

                // Get the quantity from the NumericUpDown control
                decimal numericValue = QuantityPad.Value;
                int quantity = Convert.ToInt32(numericValue);

                // Calculate the total price
                decimal totalPrice = quantity * price;

                // Display the total price in a message box
                MessageBox.Show($"Total Price for {quantity} items: {totalPrice:C}", "Total Price", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Call a method to add the selected item to the cart
                AddToCart(dishID, quantity);

              
            }
            else
            {
                // Handle case when no row is selected
                MessageBox.Show("Please select a dish before ordering.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void UC_Dishes_Load(object sender, EventArgs e)
        {

        }

        private void dgvDishes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

                //// Check if the clicked cell is in the "Action" column
                //if (e.RowIndex >= 0 && e.ColumnIndex == dgvDishes1.Columns["Action"].Index)
                //{
                //    int dishID = Convert.ToInt32(dgvDishes1.Rows[e.RowIndex].Cells["DishID"].Value);

                //    // Get the quantity and price values (assuming 'Quantity' and 'Price' are the column names)
                //    int quantity = Convert.ToInt32(dgvDishes1.Rows[e.RowIndex].Cells["Quantity"].Value); // Hidden Quantity column
                //    decimal price = Convert.ToDecimal(dgvDishes1.Rows[e.RowIndex].Cells["Price"].Value);

                //    // Calculate the total price
                //    decimal totalPrice = quantity * price;

                //    // Show the total price in a message box
                //    MessageBox.Show($"Total Price for {quantity} items: {totalPrice:C}", "Total Price", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //    // Optionally, call a method to add to the cart or any other relevant actions
                //    AddToCart(dishID, quantity);

                //    // Wait for 5 milliseconds (this delay can be adjusted)
                //    //await Task.Delay(5);

                //    // Load the Cart UserControl
                //    LoadCartUserControl();
                //}
            }

          

        private void dgvDishes_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            //// Check if the clicked cell is in the "Action" column
            //if (e.RowIndex >= 0 )
            //{
            //    int dishID = Convert.ToInt32(dgvDishes.Rows[e.RowIndex].Cells["DishID"].Value);

            //    // Get the quantity and price values (assuming 'Quantity' and 'Price' are the column names)
            //    //int quantity = Convert.ToInt32(dgvDishes.Rows[e.RowIndex].Cells["Quantity"].Value); // Hidden Quantity column
            //    decimal price = Convert.ToDecimal(dgvDishes.Rows[e.RowIndex].Cells["Price"].Value);

            //    // Assuming your numeric up and down control is named numericUpDown1
            //    decimal numericValue = QuantityPad.Value;

            //    // Converting it to an integer, if needed
            //    int quantity = Convert.ToInt32(numericValue);

            //    // Calculate the total price
            //    decimal totalPrice = quantity * price;

            //    // Show the total price in a message box
            //    MessageBox.Show($"Total Price for {quantity} items: {totalPrice:C}", "Total Price", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //    // Optionally, call a method to add to the cart or any other relevant actions
            //    AddToCart(dishID, quantity);

            //    // Wait for 5 milliseconds (this delay can be adjusted)
            //    //await Task.Delay(5);

            //    // Load the Cart UserControl
            //    LoadCartUserControl();
            //}
        }


        private void QuantityPad_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
