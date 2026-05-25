using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ElectricShopTest
{
    public partial class LowStockForm : Form
    {
        public LowStockForm()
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
                ItemStockdataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LowStockbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Items WHERE Stock < 5", con);

                cmd.Parameters.AddWithValue("@Stock", 5);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No low stock items found.");
                }

                ItemStockdataGridView1.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void AddStockbutton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session.Role != "Admin")
                {
                    MessageBox.Show("Access Denied!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(ItemIdBox1.Text) ||
                    string.IsNullOrWhiteSpace(StockBox3.Text))
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("UPDATE Items SET Stock = Stock + @AddStock WHERE ItemId = @ItemId", con);

                cmd.Parameters.AddWithValue("@AddStock", int.Parse(StockBox3.Text));
                cmd.Parameters.AddWithValue("@ItemId", int.Parse(ItemIdBox1.Text));

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Stock updated successfully!");
                }
                else
                {
                    MessageBox.Show("Item not found!");
                }

                if (!int.TryParse(StockBox3.Text, out int add) || add <= 0)
                {
                    MessageBox.Show("Enter valid stock value");
                    return;
                }
                LoadItems();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /*private void ShowItemsbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Items", con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                ItemStockdataGridView1.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }*/

        private void ItemStockdataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                this.ItemIdBox1.Text = this.ItemStockdataGridView1.CurrentRow.Cells[0].Value.ToString();
                this.ItemNameBox2.Text = this.ItemStockdataGridView1.CurrentRow.Cells[1].Value.ToString();
                this.CategoryBox1.Text = this.ItemStockdataGridView1.CurrentRow.Cells[2].Value.ToString();
                this.PriceBox2.Text = this.ItemStockdataGridView1.CurrentRow.Cells[3].Value.ToString();
                this.StockBox3.Text = this.ItemStockdataGridView1.CurrentRow.Cells[4].Value.ToString();
                this.ManufacturerBox4.Text = this.ItemStockdataGridView1.CurrentRow.Cells[5].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Clearbutton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ItemIdBox1.Text) &&
                    string.IsNullOrWhiteSpace(ItemNameBox2.Text) &&
                    string.IsNullOrWhiteSpace(CategoryBox1.Text) &&
                    string.IsNullOrWhiteSpace(PriceBox2.Text) &&
                    string.IsNullOrWhiteSpace(StockBox3.Text) &&
                    string.IsNullOrWhiteSpace(ManufacturerBox4.Text))
                {
                    MessageBox.Show("Textboxes are already empty. Nothing to clear!");
                    return;
                }

               
                ItemIdBox1.Text = "";
                ItemNameBox2.Text = "";
                CategoryBox1.Text = "";
                PriceBox2.Text = "";
                StockBox3.Text = "";
                ManufacturerBox4.Text = "";

                MessageBox.Show("Textboxes cleared successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Backbutton_Click(object sender, EventArgs e)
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
    }
}
