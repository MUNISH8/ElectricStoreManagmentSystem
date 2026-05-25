using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ElectricShopTest
{
    public partial class Billing : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public Billing()
        {
            InitializeComponent();

            Billing_Load(this, EventArgs.Empty);
        }

        
        private void Billing_Load(object sender, EventArgs e)
        {

            BillDataGridView.Columns.Add("ItemId", "Item ID");
            BillDataGridView.Columns.Add("ItemName", "Item Name");
            BillDataGridView.Columns.Add("Manufacturer", "Manufacturer");
            BillDataGridView.Columns.Add("Price", "Price");
            BillDataGridView.Columns.Add("Quantity", "Quantity");
            BillDataGridView.Columns.Add("SubTotal", "Sub Total");
            BillDataGridView.Columns.Add("PaymentMethod", "Payment Method");

            ItemDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BillDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ItemDataGridView.AllowUserToAddRows = false;
            BillDataGridView.AllowUserToAddRows = false;
        }



       
        private void SearchButton_Click(object sender, EventArgs e)
        {

            string query = @"
         SELECT * FROM Items
         WHERE (@ItemId IS NULL OR ItemId = @ItemId)
         AND (@Category IS NULL OR Category = @Category)
          AND (@Manufacturer IS NULL OR Manufacturer = @Manufacturer)";


            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                
                if (int.TryParse(ItemIdTextBox.Text, out int id))
                    cmd.Parameters.AddWithValue("@ItemId", id);
                else
                    cmd.Parameters.AddWithValue("@ItemId", DBNull.Value);

               
                if (!string.IsNullOrWhiteSpace(CategoryTextBox.Text))
                    cmd.Parameters.AddWithValue("@Category", CategoryTextBox.Text);
                else
                    cmd.Parameters.AddWithValue("@Category", DBNull.Value);

                
                if (!string.IsNullOrWhiteSpace(ManufacturerTextBox.Text))
                    cmd.Parameters.AddWithValue("@Manufacturer", ManufacturerTextBox.Text);
                else
                    cmd.Parameters.AddWithValue("@Manufacturer", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ItemDataGridView.DataSource = dt;
            }
        }


        
        private void ShowItemListButton_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                con.Open();

                string query = "SELECT * FROM Items";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ItemDataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        
        private void AddToBillButton_Click(object sender, EventArgs e)
        {
            if (ItemDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first.");
                return;
            }

            DataGridViewRow selectedRow = ItemDataGridView.SelectedRows[0];

            int itemId = Convert.ToInt32(selectedRow.Cells["ItemId"].Value);

            string itemName = selectedRow.Cells["ItemName"].Value.ToString();

            string manufacturer = selectedRow.Cells["Manufacturer"].Value.ToString();

            decimal price = Convert.ToDecimal(selectedRow.Cells["Price"].Value);

            string paymentMethod = "";

            if (CashRadioButton.Checked)
                paymentMethod = "Cash";

            else if (CardRadioButton.Checked)
                paymentMethod = "Card";

            else if (MobileRadioButton.Checked)
                paymentMethod = "Mobile";

            else
            {
                MessageBox.Show("Select payment method.");
                return;
            }

            bool exists = false;

            foreach (DataGridViewRow row in BillDataGridView.Rows)
            {
                if (row.Cells["ItemId"].Value != null &&
                    Convert.ToInt32(row.Cells["ItemId"].Value) == itemId)
                {
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

                    quantity++;

                    row.Cells["Quantity"].Value = quantity;

                    row.Cells["SubTotal"].Value = quantity * price;

                    exists = true;

                    break;
                }
            }

            if (!exists)
            {
                BillDataGridView.Rows.Add(itemId, itemName, manufacturer, price, 1, price, paymentMethod);
            }

            CalculateTotal();
        }


        
        private decimal CalculateTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in BillDataGridView.Rows)
            {
                if (row.Cells["SubTotal"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["SubTotal"].Value);
                }
            }

            TotalLabel.Text = "Total: " + total.ToString("0.00");

            return total;
        }

        
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (BillDataGridView.SelectedRows.Count > 0)
            {
                BillDataGridView.Rows.RemoveAt(BillDataGridView.SelectedRows[0].Index);

                CalculateTotal();
            }
        }

        
        private void SaveBillDataButton_Click(object sender, EventArgs e)
        {

           
            string customerInput = Interaction.InputBox(
                "Enter Customer ID",
                "Customer ID",
                "");

            if (string.IsNullOrWhiteSpace(customerInput))
            {
                MessageBox.Show("Customer ID required.");
                return;
            }

            int customerId = Convert.ToInt32(customerInput);

            string paymentMethod = "";

            if (CashRadioButton.Checked)
                paymentMethod = "Cash";

            else if (CardRadioButton.Checked)
                paymentMethod = "Card";

            else if (MobileRadioButton.Checked)
                paymentMethod = "Mobile";

            else
            {
                MessageBox.Show("Select payment method.");
                return;
            }

            decimal totalAmount = CalculateTotal();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

               
                string checkCustomerQuery =
                "SELECT COUNT(*) FROM Customers WHERE Id = @CustomerId";

                SqlCommand checkCmd =
                new SqlCommand(checkCustomerQuery, con);

                checkCmd.Parameters.AddWithValue(
                "@CustomerId",
                customerId);

                int exists =
                (int)checkCmd.ExecuteScalar();

                if (exists == 0)
                {
                    MessageBox.Show(
                    "Customer is not valid. Please register.");

                    return;
                }

                
                string billQuery =
                "INSERT INTO Bills(CustomerId, PaymentMethod, TotalAmount) OUTPUT INSERTED.BillId VALUES(@CustomerId, @PaymentMethod, @TotalAmount)";

                SqlCommand billCmd =
                new SqlCommand(billQuery, con);

                billCmd.Parameters.AddWithValue(
                "@CustomerId",
                customerId);

                billCmd.Parameters.AddWithValue(
                "@PaymentMethod",
                paymentMethod);

                billCmd.Parameters.AddWithValue(
                "@TotalAmount",
                totalAmount);

                int billId =
                (int)billCmd.ExecuteScalar();

                
                foreach (DataGridViewRow row in BillDataGridView.Rows)
                {
                    if (row.Cells["ItemId"].Value == null)
                        continue;

                    string itemQuery =
                    "INSERT INTO BillItems(BillId, ItemId, ItemName, Manufacturer, Price, Quantity, SubTotal) VALUES(@BillId, @ItemId, @ItemName, @Manufacturer, @Price, @Quantity, @SubTotal)";

                    SqlCommand itemCmd =
                    new SqlCommand(itemQuery, con);

                    itemCmd.Parameters.AddWithValue(
                    "@BillId",
                    billId);

                    itemCmd.Parameters.AddWithValue(
                    "@ItemId",
                    row.Cells["ItemId"].Value);

                    itemCmd.Parameters.AddWithValue(
                    "@ItemName",
                    row.Cells["ItemName"].Value);

                    itemCmd.Parameters.AddWithValue(
                    "@Manufacturer",
                    row.Cells["Manufacturer"].Value);

                    itemCmd.Parameters.AddWithValue(
                    "@Price",
                    row.Cells["Price"].Value);

                    itemCmd.Parameters.AddWithValue(
                    "@Quantity",
                    row.Cells["Quantity"].Value);

                    itemCmd.Parameters.AddWithValue(
                    "@SubTotal",
                    row.Cells["SubTotal"].Value);

                    itemCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Bill Saved Successfully.");

                BillDataGridView.Rows.Clear();

                CalculateTotal();
            }
        }

        
        private void ItemWindowLabel_Click(object sender, EventArgs e)
        {
            items I2 = new items();
            I2.Show();
            this.Hide();
        }


        private void CustomerWindowLabel_Click(object sender, EventArgs e)
        {
            Customers c1 = new Customers();
            c1.Show();
            this.Hide();
        }

        private void BillingWindowLabel_Click(object sender, EventArgs e)
        {
            Billing b1 = new Billing();
            b1.Show();
            this.Hide();
        }

        private void Backbutton120_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void DashBoardWindowLabel_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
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
    }
}