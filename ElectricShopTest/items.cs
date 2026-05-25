using Microsoft.Data.SqlClient;
using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace ElectricShopTest
{

    public partial class items : Form
    {
        public items()
        {
            InitializeComponent();
            LoadItems();
        }
        private void LoadItems()
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("Select * from Items", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                itemdataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {
            Customers c1 = new Customers();
            c1.Show();
            this.Hide();
        }

        private void items_Load(object sender, EventArgs e)
        {
            ctgrybx.Items.Add("Bulb");
            ctgrybx.Items.Add("Battery");
            ctgrybx.Items.Add("LED");
            ctgrybx.Items.Add("Resistor");
            ctgrybx.Items.Add("Transformer");
            ctgrybx.Items.Add("Switch");
            ctgrybx.Items.Add("Inductor");
            ctgrybx.Items.Add("Capacitor");
            LoadItems();
        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }



        private void deletebutton_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session.Role != "Admin")
                {
                    MessageBox.Show("Access Denied!");
                    return;
                }
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("Delete Items where ItemId=@ItemId", con);

                cmd.Parameters.AddWithValue("@ItemId", int.Parse(ItemIdBox1.Text));

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Item Deleted");
                LoadItems();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void searchbutton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(itmtxtbx.Text) && string.IsNullOrWhiteSpace(ctgrybx.Text))
                {
                    MessageBox.Show("Please give a name of the item or select a category first");
                    return;
                }

                using (SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True"))
                {
                    con.Open();

                    string query = "";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (!string.IsNullOrWhiteSpace(itmtxtbx.Text) && string.IsNullOrWhiteSpace(ctgrybx.Text))
                    {
                        query = "SELECT * FROM Items WHERE ItemName LIKE @ItemName";
                        cmd.Parameters.AddWithValue("@ItemName", "%" + itmtxtbx.Text + "%");
                    }

                    else if (string.IsNullOrWhiteSpace(itmtxtbx.Text) && !string.IsNullOrWhiteSpace(ctgrybx.Text))
                    {
                        query = "SELECT * FROM Items WHERE Category = @Category";
                        cmd.Parameters.AddWithValue("@Category", ctgrybx.Text);
                    }

                    else
                    {
                        query = "SELECT * FROM Items WHERE ItemName LIKE @ItemName OR Category = @Category";
                        cmd.Parameters.AddWithValue("@ItemName", "%" + itmtxtbx.Text + "%");
                        cmd.Parameters.AddWithValue("@Category", ctgrybx.Text);
                    }

                    cmd.CommandText = query;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    itemdataGridView1.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No item found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Clearbutton_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(ItemIdBox1.Text) &&
                string.IsNullOrWhiteSpace(itmtxtbx.Text) &&
                string.IsNullOrWhiteSpace(ctgrybx.Text) &&
                string.IsNullOrWhiteSpace(prcebx.Text) &&
                string.IsNullOrWhiteSpace(stocbx.Text) &&
                string.IsNullOrWhiteSpace(manufcturebx.Text))

            {
                MessageBox.Show("Textboxes are empty. Nothing to clear.");
                return;
            }
            this.ItemIdBox1.Text = "";
            this.itmtxtbx.Text = "";
            this.ctgrybx.Text = "";
            this.prcebx.Text = "";
            this.stocbx.Text = "";
            this.manufcturebx.Text = "";
        }

        private void Showlistbutton_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("Select * from Items", con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                itemdataGridView1.DataSource = dt;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void itemdataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.ItemIdBox1.Text = this.itemdataGridView1.CurrentRow.Cells[0].Value.ToString();
            this.itmtxtbx.Text = this.itemdataGridView1.CurrentRow.Cells[1].Value.ToString();
            this.ctgrybx.Text = this.itemdataGridView1.CurrentRow.Cells[2].Value.ToString();
            this.prcebx.Text = this.itemdataGridView1.CurrentRow.Cells[3].Value.ToString();
            this.stocbx.Text = this.itemdataGridView1.CurrentRow.Cells[4].Value.ToString();
            this.manufcturebx.Text = this.itemdataGridView1.CurrentRow.Cells[5].Value.ToString();
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void Restocklabel32_Click(object sender, EventArgs e)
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

        private void billinglabel4_Click(object sender, EventArgs e)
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

        private void Savebutton12_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(itmtxtbx.Text) ||
                    string.IsNullOrWhiteSpace(ctgrybx.Text) ||
                    string.IsNullOrWhiteSpace(prcebx.Text) ||
                    string.IsNullOrWhiteSpace(stocbx.Text) ||
                    string.IsNullOrWhiteSpace(manufcturebx.Text))
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                if (Session.Role != "Admin")
                {
                    MessageBox.Show("Access Denied!");
                    return;
                }

                if (!decimal.TryParse(prcebx.Text, out decimal price))
                {
                    MessageBox.Show("Invalid price!");
                    return;
                }

                if (!int.TryParse(stocbx.Text, out int stock))
                {
                    MessageBox.Show("Invalid stock value!");
                    return;
                }

                using (SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True"))
                {
                    con.Open();

                    
                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT ItemId FROM Items WHERE ItemName = @ItemName", con);
                    checkCmd.Parameters.AddWithValue("@ItemName", itmtxtbx.Text);
                    object result = checkCmd.ExecuteScalar();

                    if (result == null)
                    {
                        
                        SqlCommand maxCmd = new SqlCommand(
                            "SELECT ISNULL(MAX(ItemId), 1000) + 1 FROM Items", con);
                        int nextId = (int)maxCmd.ExecuteScalar();

                      
                        SqlCommand insertCmd = new SqlCommand(
                            "INSERT INTO Items (ItemId, ItemName, Category, Price, Stock, Manufacturer) " +
                            "VALUES (@ItemId, @ItemName, @Category, @Price, @Stock, @Manufacturer)", con);

                        insertCmd.Parameters.AddWithValue("@ItemId", nextId);
                        insertCmd.Parameters.AddWithValue("@ItemName", itmtxtbx.Text);
                        insertCmd.Parameters.AddWithValue("@Category", ctgrybx.Text);
                        insertCmd.Parameters.AddWithValue("@Price", price);
                        insertCmd.Parameters.AddWithValue("@Stock", stock);
                        insertCmd.Parameters.AddWithValue("@Manufacturer", manufcturebx.Text);

                        insertCmd.ExecuteNonQuery();
                        MessageBox.Show("New Item Added!");
                    }
                    else
                    {
                        
                        int existingId = Convert.ToInt32(result);

                        SqlCommand updateCmd = new SqlCommand(
                            "UPDATE Items SET " +
                            "Category=@Category, " +
                            "Price=@Price, " +
                            "Stock=@Stock, " +
                            "Manufacturer=@Manufacturer " +
                            "WHERE ItemId=@ItemId", con);

                        updateCmd.Parameters.AddWithValue("@ItemId", existingId);
                        updateCmd.Parameters.AddWithValue("@Category", ctgrybx.Text);
                        updateCmd.Parameters.AddWithValue("@Price", price);
                        updateCmd.Parameters.AddWithValue("@Stock", stock);
                        updateCmd.Parameters.AddWithValue("@Manufacturer", manufcturebx.Text);

                        updateCmd.ExecuteNonQuery();
                        MessageBox.Show("Item Updated Successfully!");
                    }
                }

                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}