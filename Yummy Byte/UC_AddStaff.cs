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
using System.Xml.Linq;

namespace Yummy_byte
{
    public partial class UC_AddStaff : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;

        public UC_AddStaff()
        {
            InitializeComponent();
        }

        private void UC_AddStaff_Load(object sender, EventArgs e)
        {

        }

        private void Add_staffbtn_Click(object sender, EventArgs e)
        {
            string name = Namebtn.Text.Trim();
            string email = Usernamebtn.Text.Trim();
            string phone = phone_nobtn.Text.Trim();
            string password = passwordbtn.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "All fields are required!";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (UserType, Name, Email, Phone, Password) VALUES ('Staff', @Name, @Email, @Phone, @Password)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Password", password); // Consider hashing later

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    lblMessage.Text = "Staff added successfully!";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }
            private void ClearFields()
            {
            Namebtn.Clear();
            Usernamebtn.Clear();
            phone_nobtn.Clear();
            passwordbtn.Clear();
            }

        private void passwordbtn_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
