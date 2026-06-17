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
    public partial class SignUp : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;

        public SignUp()
        {
            InitializeComponent();
        }
        private void SignIn_Load(object sender, EventArgs e)
        {
            // Any pre-load logic here
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            
        }

        private void ClearFields()
        {
            Nametxt.Clear();
            Emailtxt.Clear();
            Phonetxt.Clear();
            Passwordtxt.Clear();

        }

        private void Signbtn_Click(object sender, EventArgs e)
        {
            string name = Nametxt.Text.Trim();
            string email = Emailtxt.Text.Trim();
            string phone = Phonetxt.Text.Trim();
            string password = Passwordtxt.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "All fields are required!";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Users (UserType, Name, Email, Phone, Password)
                                 VALUES ('Customer', @Name, @Email, @Phone, @Password)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Password", password); // Note: hash in real apps

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    lblMessage.Text = "Account created successfully!";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    ClearFields();
                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("UNIQUE"))
                    {
                        lblMessage.Text = "Email or phone already exists!";
                    }
                    else
                    {
                        lblMessage.Text = "Error: " + ex.Message;
                    }
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }

            Login login = new Login();
            login.Show();
            this.Close();

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
           
                Passwordtxt.UseSystemPasswordChar = !chkShowPassword.Checked;
           
        }

        private void Emailtxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void Phonetxt_TextChanged(object sender, EventArgs e)
        {

        }
    }


    
    
}
