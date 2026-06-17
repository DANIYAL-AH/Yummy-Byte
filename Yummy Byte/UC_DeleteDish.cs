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
    public partial class UC_DeleteDish : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public UC_DeleteDish()
        {
            InitializeComponent();
            LoadDishes();
        }

        private void UC_DeleteDish_Load(object sender, EventArgs e)
        {

        }
        private void LoadDishes()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DishID, Name, Description, Price, Availability FROM Dishes";

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDishes.DataSource = dt; // Assuming you have a DataGridView named 'dgvDishes'
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading dishes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteDish(int dishID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Dishes WHERE DishID = @DishID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DishID", dishID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Dish removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload the dishes list to reflect changes
                    LoadDishes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting dish: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //private void dgvDishes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex >= 0 && dgvDishes.Columns[e.ColumnIndex].Name == "Delete") // Replace 'Delete' with the column name for the delete button
        //    {
        //        int dishID = Convert.ToInt32(dgvDishes.Rows[e.RowIndex].Cells["DishID"].Value);
        //        DeleteDish(dishID);
        //    }
        //}

        private void Deletebtn_Click(object sender, EventArgs e)
        {

            if (dgvDishes.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvDishes.SelectedRows[0];
                int dishID = Convert.ToInt32(selectedRow.Cells["DishID"].Value);
                DeleteDish(dishID);
            }
            else
                {
                    // If no row is selected
                    MessageBox.Show("Please select a dish first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
