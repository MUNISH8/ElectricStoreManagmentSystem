using Microsoft.Data.SqlClient;
using static System.Collections.Specialized.BitVector32;

namespace ElectricShopTest
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Login_MouseClick(object sender, MouseEventArgs e)
        {
            this.Loginbutton1.BackColor = Color.Red;

        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            this.Loginbutton1.BackColor = Color.Red;
            this.Loginbutton1.ForeColor = Color.White;

        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            this.Loginbutton1.BackColor = Color.Gold;
            this.Loginbutton1.ForeColor = Color.Black;
        }

        private void Loginbutton1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(UserNametextBox1.Text) || string.IsNullOrEmpty(PasswordtextBox2.Text))
                {
                    MessageBox.Show("Please Enter Both UserName and Password");
                    return;
                }
                if (UserNametextBox1.Text.Any(char.IsDigit))
                {
                    MessageBox.Show("Username cannot contain numbers.");
                    return;
                }
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Role FROM Users WHERE Username=@UserName AND Password=@Password", con);
                
                cmd.Parameters.AddWithValue("@UserName", UserNametextBox1.Text);
                cmd.Parameters.AddWithValue("@Password", PasswordtextBox2.Text);
               
                Object result = cmd.ExecuteScalar();

                if (result != null)
                {
                   
                    Session.Username = UserNametextBox1.Text;
                    Session.Role = result.ToString();

                    

                    this.Hide();

                    Form1 f1 = new Form1();
                    f1.Show();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password.");
                }

                con.Close();

            }
            catch (SqlException)

            {
                MessageBox.Show("Database connection error.");
            }

            catch (InvalidOperationException)
            {
                MessageBox.Show("Operation error occurred.");
            }

            catch (Exception ex)
            {
                MessageBox.Show("Unexpected Error: " + ex.Message);
            }
        }

        private void Registerbutton1_Click(object sender, EventArgs e)
        {
            Registration r1 = new Registration();
            r1.Show();
            this.Hide();

        }
    }
}
