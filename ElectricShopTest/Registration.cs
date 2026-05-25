using Microsoft.Data.SqlClient;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ElectricShopTest
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
            this.Load += Registration_Load;
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            RoleBox2.Items.Clear();

          
            RoleBox2.Items.Add("Employee");

            RoleBox2.SelectedIndex = 0;
        }

        private void Registerbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(UserNametextBox2.Text) ||
                    string.IsNullOrWhiteSpace(PasswordtextBox3.Text) ||
                    RoleBox2.SelectedIndex == -1)
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                
                if (!UserNametextBox2.Text.All(char.IsLetter))
                {
                    MessageBox.Show("Username must contain only letters.");
                    return;
                }

                string connectionString =
                    "Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    
                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Username=@UserName", con);

                    checkCmd.Parameters.AddWithValue("@UserName", UserNametextBox2.Text);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }

                    
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Users (Username, Password, Role) VALUES (@UserName, @Password, @Role)", con);

                    cmd.Parameters.AddWithValue("@UserName", UserNametextBox2.Text);
                    cmd.Parameters.AddWithValue("@Password", PasswordtextBox3.Text);
                    cmd.Parameters.AddWithValue("@Role", RoleBox2.SelectedItem.ToString());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registration Successful");

                Login l1 = new Login();
                l1.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Cancelbutton2_Click(object sender, EventArgs e)
        {
            Login l2 = new Login();
            l2.Show();
            this.Hide();
        }
    }
}