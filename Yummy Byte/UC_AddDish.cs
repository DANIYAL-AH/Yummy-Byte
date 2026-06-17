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
    public partial class UC_AddDish : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public UC_AddDish()
        {
            InitializeComponent();
        }

        private void UC_AddDish_Load(object sender, EventArgs e)
        {

        }

        private void AddDishbtn_Click(object sender, EventArgs e)
        {
           
        }

        private void ClearDishFields()
        {
            DishNamebtn.Clear();
            Descriptionbtn.Clear();
            Pricebtn.Clear();
            Availabilitybtn.Checked = false; // Assuming this is a checkbox
        }

        private void Add_Dishbtn_Click(object sender, EventArgs e)
        {
            string name = DishNamebtn.Text.Trim();
            string description = Descriptionbtn.Text.Trim();
            string priceText = Pricebtn.Text.Trim();
            decimal price;
            bool isPriceValid = decimal.TryParse(priceText, out price);
            bool availability = Availabilitybtn.Checked; // Assuming this is a checkbox

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description) || !isPriceValid)
            {
               
                MessageBox.Show("All fields are required and price must be valid!");

                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Dishes (Name, Description, Price, Availability) VALUES (@Name, @Description, @Price, @Availability)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Availability", availability);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                MessageBox.Show("Dish added successfully!");
                    
                    ClearDishFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    
                }
            }
        }
    }
}
