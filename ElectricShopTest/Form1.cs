using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security.Cryptography.Xml;
using System.Security.Policy;
using System.Windows.Forms;
namespace ElectricShopTest


{
    public partial class Form1 : Form
    {
        string connString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=DBdemo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshDashboardData();

        }
        private void Form1_Activated(object sender, EventArgs e)
        {
            RefreshDashboardData();
        }

        private void RefreshDashboardData()
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Orders", conn))
                    {

                        lblOrderValues.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Orders WHERE CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)", conn))
                    {
                        lbNewOrder.Text = (cmd.ExecuteScalar()?.ToString() ?? "0") + " New Orders";
                    }
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 TotalCount FROM Visitors", conn))
                    {
                        lblVisitorValues.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 BounceRate FROM Visitors", conn))
                    {

                        string bRate = cmd.ExecuteScalar()?.ToString() ?? "0%";
                        lblBounceRate.Text = "Bounce Rate " + bRate;
                    }
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users", conn))
                    {
                        lblUserValues.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role IN ('Admin', 'Employee')", conn))
                    {
                        lbNewUser.Text = (cmd.ExecuteScalar()?.ToString() ?? "0") + " Active Staff";
                    }
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Alerts WHERE IsNew = 1", conn))
                    {
                        string alertCount = cmd.ExecuteScalar()?.ToString() ?? "0";
                        lblAlertValues.Text = alertCount;
                        lbNewAlert.Text = alertCount + "Unread Notifications";
                    }
                    SqlDataAdapter da = new SqlDataAdapter("SELECT OrderID, OrderDate, TotalAmount AS Revenue FROM Orders ORDER BY OrderID DESC", conn);
                    DataTable dt = new DataTable();
                    dvgRecentSales.Columns.Clear();
                    da.Fill(dt);
                    dvgRecentSales.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sync Error: " + ex.Message);
            }
        }
        private void btnItems_Click(object sender, EventArgs e)
        {
            items itemsPage = new items();

            itemsPage.Show();
            this.Hide();
        }
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            Customers customersPage = new Customers();

            customersPage.Show();
            this.Hide();
        }
        private void btnBilling_Click(object sender, EventArgs e)
        {
            Billing billingPage = new Billing();

            billingPage.Show();
            this.Hide();

        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {

            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?",
                                            "Logout Confirmation",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {

                Login login = new Login();


                login.Show();
                this.Hide();
            }
        }
        private void btnRegistration_Click(object sender, EventArgs e)
        {
            Registration r1 = new Registration();
            r1.Show();
            this.Hide();
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void lblNotificationBadge_Print(object sender, EventArgs e)
        {

        }

        private void flpCards_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flpStats_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Restocklabel34_Click(object sender, EventArgs e)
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
