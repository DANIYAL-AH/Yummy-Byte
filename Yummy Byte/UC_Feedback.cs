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
    public partial class UC_Feedback : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public UC_Feedback()
        {
            InitializeComponent();
            LoadFeedback();
        }

        private void LoadFeedback()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT 
                                    F.FeedbackID, 
                                    U.Name AS CustomerName,
                                    O.OrderID,
                                    F.Comments,
                                    F.Rating,
                                    F.CreatedAt
                                FROM Feedback F
                                INNER JOIN Users U ON F.CustomerID = U.UserID
                                INNER JOIN Orders O ON F.OrderID = O.OrderID";

                try
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvFeedback.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading feedback: " + ex.Message);
                }
            }
        }
        private void UC_Feedback_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
