using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;


namespace ElectricShopTest
{
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
            LoadCustomers();
        }
        private void LoadCustomers()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("Select * from Customers", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Customers_Load(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            try
            {
                items I2 = new items();
                I2.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            try
            {
                Customers c1 = new Customers();
                c1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            try
            {
                Billing b1 = new Billing();
                b1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                Form1 f1 = new Form1();
                f1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void DashBoardlabel5_Click(object sender, EventArgs e)
        {
            try
            {
                Form1 f1 = new Form1();
                f1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*private void AddCustomerbutton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox2.Text) ||
                    string.IsNullOrWhiteSpace(PhoneNumberBox3.Text))
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }
                if (Session.Role != "Admin")
                {
                    MessageBox.Show("Access Denied!");
                    return;
                }

                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("Insert into Customers values(@Name,@PhoneNumber)", con);

                cmd.Parameters.AddWithValue("@Name", NameBox2.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumberBox3.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Customer created");
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }*/

       /* private void Updatebutton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(IdBox1.Text) ||
                    string.IsNullOrWhiteSpace(NameBox2.Text) ||
                     string.IsNullOrWhiteSpace(PhoneNumberBox3.Text))
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                // Check valid ID
                if (!int.TryParse(IdBox1.Text, out int id))
                {
                    MessageBox.Show("Please enter a valid ID!");
                    return;
                }

                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("Update Customers set Name=@Name,phoneNumber=@PhoneNumber " +
                                                                                        "where Id=@Id", con);

                cmd.Parameters.AddWithValue("@Id", int.Parse(IdBox1.Text));
                cmd.Parameters.AddWithValue("@Name", NameBox2.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumberBox3.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Customer Updated");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }*/

        private void deleteCustomerbutton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session.Role != "Admin")
                {
                    MessageBox.Show("Access Denied!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(IdBox1.Text))
                {
                    MessageBox.Show("Please enter a Customer ID!");
                    return;
                }
                if (!int.TryParse(IdBox1.Text, out int id))
                {
                    MessageBox.Show("Please enter a valid ID!");
                    return;
                }

                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Customer Deleted");
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Searchbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(NameBox2.Text) &&
                    string.IsNullOrWhiteSpace(PhoneNumberBox3.Text))
                {
                    MessageBox.Show("Please type a Name or Phone Number to search!");
                    return;
                }

                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd;

                if (!string.IsNullOrWhiteSpace(NameBox2.Text) &&
                    !string.IsNullOrWhiteSpace(PhoneNumberBox3.Text))
                {
                    
                    cmd = new SqlCommand(
                        "SELECT * FROM Customers WHERE Name LIKE @Name OR PhoneNumber LIKE @Phone", con);
                    cmd.Parameters.AddWithValue("@Name", "%" + NameBox2.Text + "%");
                    cmd.Parameters.AddWithValue("@Phone", "%" + PhoneNumberBox3.Text + "%");
                }
                else if (!string.IsNullOrWhiteSpace(NameBox2.Text))
                {
                    
                    cmd = new SqlCommand(
                        "SELECT * FROM Customers WHERE Name LIKE @Name", con);
                    cmd.Parameters.AddWithValue("@Name", "%" + NameBox2.Text + "%");
                }
                else
                {
                    
                    cmd = new SqlCommand(
                        "SELECT * FROM Customers WHERE PhoneNumber LIKE @Phone", con);
                    cmd.Parameters.AddWithValue("@Phone", "%" + PhoneNumberBox3.Text + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No customer found!");
                }
               

                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /* private void ShowListbutton1_Click(object sender, EventArgs e)
         {
             try
             {
                 SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                 con.Open();

                 SqlCommand cmd = new SqlCommand("Select * from Customers", con);

                 SqlDataAdapter da = new SqlDataAdapter(cmd);
                 DataTable dt = new DataTable();

                 da.Fill(dt);

                 dataGridView1.DataSource = dt;
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.Message);
             }

         }*/

        private void IdBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Logoutlabel3_Click(object sender, EventArgs e)
        {
            try
            {
                Login log = new Login();
                log.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                this.IdBox1.Text = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
                this.NameBox2.Text = this.dataGridView1.CurrentRow.Cells[1].Value.ToString();
                this.PhoneNumberBox3.Text = this.dataGridView1.CurrentRow.Cells[2].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Clearbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(IdBox1.Text) &&
                    string.IsNullOrWhiteSpace(NameBox2.Text) &&
                    string.IsNullOrWhiteSpace(PhoneNumberBox3.Text))
                {
                    MessageBox.Show("Textboxes are empty. Nothing to clear.");
                    return;
                }
                this.IdBox1.Text = "";
                this.NameBox2.Text = "";
                this.PhoneNumberBox3.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Restocklabel3_Click(object sender, EventArgs e)
        {
            try
            {
                LowStockForm l1 = new LowStockForm();
                l1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void saveCustomerbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(NameBox2.Text) ||
                    string.IsNullOrWhiteSpace(PhoneNumberBox3.Text))
                {
                    MessageBox.Show("Please fill Name and Phone Number!");
                    return;
                }

                if (Session.Role != "Admin")
                {
                    MessageBox.Show("Access Denied!");
                    return;
                }

                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

               
                SqlCommand searchCmd = new SqlCommand(
                    "SELECT * FROM Customers WHERE Name = @Name", con);
                searchCmd.Parameters.AddWithValue("@Name", NameBox2.Text);

                SqlDataAdapter da = new SqlDataAdapter(searchCmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                   
                    SqlCommand insertCmd = new SqlCommand(
                        "INSERT INTO Customers VALUES(@Name, @PhoneNumber)", con);
                    insertCmd.Parameters.AddWithValue("@Name", NameBox2.Text);
                    insertCmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumberBox3.Text);
                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Customer did not exist. New customer created successfully!");
                }
                else
                {
                    
                    string existingPhone = dt.Rows[0]["PhoneNumber"].ToString();

                    if (existingPhone == PhoneNumberBox3.Text)
                    {
                        
                        MessageBox.Show("Customer already exists with the same information. No changes made.");
                    }
                    else
                    {
                       
                        int existingId = int.Parse(dt.Rows[0]["Id"].ToString());

                        SqlCommand updateCmd = new SqlCommand(
                            "UPDATE Customers SET PhoneNumber = @PhoneNumber WHERE Id = @Id", con);
                        updateCmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumberBox3.Text);
                        updateCmd.Parameters.AddWithValue("@Id", existingId);
                        updateCmd.ExecuteNonQuery();

                        MessageBox.Show($"Customer exists! Phone number updated from '{existingPhone}' to '{PhoneNumberBox3.Text}'.");
                    }
                }

                con.Close();

               
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

