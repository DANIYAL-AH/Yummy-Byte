using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Configuration;


namespace Yummy_byte
{
    public partial class Login : Form
    {
        private int customerID; // To store the CustomerID

        string connectionString = ConfigurationManager.ConnectionStrings["YummyByteDB"].ConnectionString;
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            Password.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void Sign_Upbtn_Click(object sender, EventArgs e)
        {

            // Open sign-up form
            SignUp signUp = new SignUp();
            signUp.Show();
            this.Hide();


        }

        private void forgotPAss_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
                //// Open forgot password form
                //ForgotPasswordForm forgot = new ForgotPasswordForm();
                //forgot.Show();
                //this.Hide();


        }
        // This is called when the user logs in successfully
        private void OnLoginSuccess(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID FROM Users WHERE  (Email = @Username )";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    // Store the logged-in customer ID
                    customerID= Convert.ToInt32(result);
                }
              
            }
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
           


            string username = Username.Text;
                string password = Password.Text;
            OnLoginSuccess(username);
            using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT UserType FROM Users WHERE (Email = @Username ) AND Password = @Password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password); // plain text for now

                
                    conn.Open();
                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string role = result.ToString();
                        MessageBox.Show($"Welcome, {role}!");
                    // Redirect to role-specific form here
                    if (role == "Admin")
                    {
                        // Open admin form
                        AdminDashboard adminForm = new AdminDashboard();
                        adminForm.Show();
                    }
                    else if (role == "Staff")
                    {
                        // Open staff form
                        StaffDashboard staffForm = new StaffDashboard(customerID);
                        staffForm.Show();
                    }
                    else if (role == "Customer")
                    {
                        

                        
                        CustomerDashboard customerForm = new CustomerDashboard(customerID);
                        customerForm.Show();
                    }
                    else if (role == "DeliveryPartner")
                    {
                        // Open customer form
                        DeliveryPartnerDashboard DPForm = new DeliveryPartnerDashboard(customerID);
                        DPForm.Show();
                    }
                  
                  
                  
                    //this.Close();

                }
                else
                    {
                        MessageBox.Show("Invalid login credentials.");
                    }
                }
            

        }

        private void Username_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
