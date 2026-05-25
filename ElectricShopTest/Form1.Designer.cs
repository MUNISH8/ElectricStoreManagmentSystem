namespace ElectricShopTest

{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            imageList1 = new ImageList(components);
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            btnCustomers = new Button();
            btnItems = new Button();
            btnBilling = new Button();
            btnLogout = new Button();
            btnDashboard = new Button();
            pnlSidebar = new Panel();
            restockpanel15 = new Panel();
            panel16 = new Panel();
            Restocklabel34 = new Label();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            pbNotification = new PictureBox();
            lblUserName = new Label();
            pictureBox4 = new PictureBox();
            lblRole = new Label();
            lblNotificationBadge = new Label();
            pnlHeader = new Panel();
            pnlMainContent = new Panel();
            pnlDashboard = new Panel();
            dvgRecentSales = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            lbNewAlert = new Label();
            lblAlertValues = new Label();
            lblAlert = new Label();
            pictureBox7 = new PictureBox();
            panel3 = new Panel();
            pictureBox6 = new PictureBox();
            lbNewUser = new Label();
            lblUserValues = new Label();
            lblUsers = new Label();
            pnlVisitors = new Panel();
            pictureBox5 = new PictureBox();
            lblBounceRate = new Label();
            lblVisitorValues = new Label();
            lblVisitors = new Label();
            pnlOrders = new Panel();
            lbNewOrder = new Label();
            lblOrderValues = new Label();
            lblOrderTitle = new Label();
            pictureBox3 = new PictureBox();
            flpStats = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSidebar.SuspendLayout();
            restockpanel15.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbNotification).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            pnlHeader.SuspendLayout();
            pnlMainContent.SuspendLayout();
            pnlDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgRecentSales).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            pnlVisitors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            pnlOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "customer.jfif");
            imageList1.Images.SetKeyName(1, "items.jfif");
            imageList1.Images.SetKeyName(2, "billing.jfif");
            imageList1.Images.SetKeyName(3, "reports.jfif");
            imageList1.Images.SetKeyName(4, "settings.jfif");
            imageList1.Images.SetKeyName(5, "about.jfif");
            imageList1.Images.SetKeyName(6, "logout.jfif");
            imageList1.Images.SetKeyName(7, "dashbord.jfif");
            imageList1.Images.SetKeyName(8, "");
            imageList1.Images.SetKeyName(9, "");
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(102, 18);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 52);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Cornsilk;
            label1.Location = new Point(63, 73);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(134, 20);
            label1.TabIndex = 1;
            label1.Text = "Electric Shop";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Cornsilk;
            label2.Location = new Point(63, 101);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(139, 19);
            label2.TabIndex = 2;
            label2.Text = "Management System";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCustomers
            // 
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.ForeColor = Color.White;
            btnCustomers.ImageIndex = 1;
            btnCustomers.ImageList = imageList1;
            btnCustomers.Location = new Point(36, 250);
            btnCustomers.Margin = new Padding(2);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(155, 37);
            btnCustomers.TabIndex = 4;
            btnCustomers.Text = "   Customers";
            btnCustomers.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomer_Click;
            // 
            // btnItems
            // 
            btnItems.FlatStyle = FlatStyle.Flat;
            btnItems.ForeColor = Color.White;
            btnItems.ImageIndex = 0;
            btnItems.ImageList = imageList1;
            btnItems.Location = new Point(36, 307);
            btnItems.Margin = new Padding(2);
            btnItems.Name = "btnItems";
            btnItems.Size = new Size(155, 37);
            btnItems.TabIndex = 5;
            btnItems.Text = "   Items";
            btnItems.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnItems.UseVisualStyleBackColor = true;
            btnItems.Click += btnItems_Click;
            // 
            // btnBilling
            // 
            btnBilling.FlatStyle = FlatStyle.Flat;
            btnBilling.ForeColor = Color.White;
            btnBilling.ImageIndex = 2;
            btnBilling.ImageList = imageList1;
            btnBilling.Location = new Point(36, 365);
            btnBilling.Margin = new Padding(2);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(155, 37);
            btnBilling.TabIndex = 6;
            btnBilling.Text = "   Billing";
            btnBilling.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBilling.UseVisualStyleBackColor = true;
            btnBilling.Click += btnBilling_Click;
            // 
            // btnLogout
            // 
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.ImageIndex = 6;
            btnLogout.ImageList = imageList1;
            btnLogout.Location = new Point(34, 501);
            btnLogout.Margin = new Padding(2);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(157, 44);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "   Logout";
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.ImageIndex = 0;
            btnDashboard.ImageList = imageList1;
            btnDashboard.Location = new Point(36, 198);
            btnDashboard.Margin = new Padding(2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(155, 37);
            btnDashboard.TabIndex = 10;
            btnDashboard.Text = "   Dash board";
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(24, 30, 54);
            pnlSidebar.Controls.Add(restockpanel15);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnBilling);
            pnlSidebar.Controls.Add(btnItems);
            pnlSidebar.Controls.Add(btnCustomers);
            pnlSidebar.Controls.Add(label2);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Controls.Add(pictureBox1);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(2);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(244, 628);
            pnlSidebar.TabIndex = 0;
            // 
            // restockpanel15
            // 
            restockpanel15.Controls.Add(panel16);
            restockpanel15.Controls.Add(Restocklabel34);
            restockpanel15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            restockpanel15.Location = new Point(34, 423);
            restockpanel15.Name = "restockpanel15";
            restockpanel15.Size = new Size(157, 55);
            restockpanel15.TabIndex = 13;
            // 
            // panel16
            // 
            panel16.BackgroundImage = (Image)resources.GetObject("panel16.BackgroundImage");
            panel16.BackgroundImageLayout = ImageLayout.Stretch;
            panel16.Location = new Point(0, 3);
            panel16.Name = "panel16";
            panel16.Size = new Size(54, 61);
            panel16.TabIndex = 7;
            // 
            // Restocklabel34
            // 
            Restocklabel34.AutoSize = true;
            Restocklabel34.ForeColor = SystemColors.ButtonFace;
            Restocklabel34.Location = new Point(60, 23);
            Restocklabel34.Name = "Restocklabel34";
            Restocklabel34.Size = new Size(68, 20);
            Restocklabel34.TabIndex = 6;
            Restocklabel34.Text = "Restock ";
            Restocklabel34.Click += Restocklabel34_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(58, 29);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(114, 28);
            label3.TabIndex = 0;
            label3.Text = "Dashboard";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(18, 29);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(26, 26);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pbNotification
            // 
            pbNotification.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pbNotification.Image = (Image)resources.GetObject("pbNotification.Image");
            pbNotification.Location = new Point(945, 29);
            pbNotification.Margin = new Padding(2);
            pbNotification.Name = "pbNotification";
            pbNotification.Size = new Size(41, 33);
            pbNotification.SizeMode = PictureBoxSizeMode.StretchImage;
            pbNotification.TabIndex = 2;
            pbNotification.TabStop = false;
            // 
            // lblUserName
            // 
            lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.Black;
            lblUserName.Location = new Point(1064, 22);
            lblUserName.Margin = new Padding(2, 0, 2, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(81, 19);
            lblUserName.TabIndex = 3;
            lblUserName.Text = "Admin User";
            lblUserName.Click += label4_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(1001, 22);
            pictureBox4.Margin = new Padding(2);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(50, 40);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 4;
            pictureBox4.TabStop = false;
            // 
            // lblRole
            // 
            lblRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.ForeColor = Color.Black;
            lblRole.Location = new Point(1064, 45);
            lblRole.Margin = new Padding(2, 0, 2, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(49, 19);
            lblRole.TabIndex = 5;
            lblRole.Text = "Admin";
            // 
            // lblNotificationBadge
            // 
            lblNotificationBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNotificationBadge.BackColor = Color.Red;
            lblNotificationBadge.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblNotificationBadge.ForeColor = Color.White;
            lblNotificationBadge.Location = new Point(971, 29);
            lblNotificationBadge.Margin = new Padding(2, 0, 2, 0);
            lblNotificationBadge.Name = "lblNotificationBadge";
            lblNotificationBadge.Size = new Size(16, 16);
            lblNotificationBadge.TabIndex = 6;
            lblNotificationBadge.Text = "5";
            lblNotificationBadge.TextAlign = ContentAlignment.TopRight;
            lblNotificationBadge.Click += lblNotificationBadge_Print;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblNotificationBadge);
            pnlHeader.Controls.Add(lblRole);
            pnlHeader.Controls.Add(pictureBox4);
            pnlHeader.Controls.Add(lblUserName);
            pnlHeader.Controls.Add(pbNotification);
            pnlHeader.Controls.Add(pictureBox2);
            pnlHeader.Controls.Add(label3);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(244, 0);
            pnlHeader.Margin = new Padding(2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1190, 80);
            pnlHeader.TabIndex = 1;
            // 
            // pnlMainContent
            // 
            pnlMainContent.Controls.Add(pnlDashboard);
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(0, 0);
            pnlMainContent.Margin = new Padding(2);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(1434, 628);
            pnlMainContent.TabIndex = 2;
            // 
            // pnlDashboard
            // 
            pnlDashboard.Controls.Add(dvgRecentSales);
            pnlDashboard.Controls.Add(panel1);
            pnlDashboard.Controls.Add(panel3);
            pnlDashboard.Controls.Add(pnlVisitors);
            pnlDashboard.Controls.Add(pnlOrders);
            pnlDashboard.Controls.Add(flpStats);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(0, 0);
            pnlDashboard.Margin = new Padding(2);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(1434, 628);
            pnlDashboard.TabIndex = 0;
            // 
            // dvgRecentSales
            // 
            dvgRecentSales.AllowUserToAddRows = false;
            dvgRecentSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgRecentSales.BackgroundColor = Color.White;
            dvgRecentSales.BorderStyle = BorderStyle.None;
            dvgRecentSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgRecentSales.Columns.AddRange(new DataGridViewColumn[] { colID, colDate, colAmount });
            dvgRecentSales.Enabled = false;
            dvgRecentSales.Location = new Point(244, 349);
            dvgRecentSales.Margin = new Padding(2);
            dvgRecentSales.Name = "dvgRecentSales";
            dvgRecentSales.ReadOnly = true;
            dvgRecentSales.RowHeadersVisible = false;
            dvgRecentSales.RowHeadersWidth = 62;
            dvgRecentSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgRecentSales.Size = new Size(1144, 242);
            dvgRecentSales.TabIndex = 10;
            // 
            // colID
            // 
            colID.HeaderText = "Order ID";
            colID.MinimumWidth = 8;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.HeaderText = "Order Date";
            colDate.MinimumWidth = 8;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Revenue";
            colAmount.MinimumWidth = 8;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lbNewAlert);
            panel1.Controls.Add(lblAlertValues);
            panel1.Controls.Add(lblAlert);
            panel1.Controls.Add(pictureBox7);
            panel1.ForeColor = Color.CornflowerBlue;
            panel1.Location = new Point(1037, 161);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(278, 156);
            panel1.TabIndex = 9;
            // 
            // lbNewAlert
            // 
            lbNewAlert.AutoSize = true;
            lbNewAlert.FlatStyle = FlatStyle.Flat;
            lbNewAlert.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNewAlert.ForeColor = Color.Red;
            lbNewAlert.Location = new Point(102, 102);
            lbNewAlert.Margin = new Padding(2, 0, 2, 0);
            lbNewAlert.Name = "lbNewAlert";
            lbNewAlert.Size = new Size(110, 25);
            lbNewAlert.TabIndex = 6;
            lbNewAlert.Text = "5 New Alert";
            // 
            // lblAlertValues
            // 
            lblAlertValues.AutoSize = true;
            lblAlertValues.FlatStyle = FlatStyle.Flat;
            lblAlertValues.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAlertValues.ForeColor = Color.Red;
            lblAlertValues.Location = new Point(165, 73);
            lblAlertValues.Margin = new Padding(2, 0, 2, 0);
            lblAlertValues.Name = "lblAlertValues";
            lblAlertValues.Size = new Size(32, 25);
            lblAlertValues.TabIndex = 5;
            lblAlertValues.Text = "58";
            // 
            // lblAlert
            // 
            lblAlert.AutoSize = true;
            lblAlert.BackColor = Color.White;
            lblAlert.FlatStyle = FlatStyle.Flat;
            lblAlert.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAlert.ForeColor = Color.Red;
            lblAlert.Location = new Point(146, 40);
            lblAlert.Margin = new Padding(2, 0, 2, 0);
            lblAlert.Name = "lblAlert";
            lblAlert.Size = new Size(60, 28);
            lblAlert.TabIndex = 4;
            lblAlert.Text = "Alert";
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.Red;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(-8, 0);
            pictureBox7.Margin = new Padding(2);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(86, 156);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 3;
            pictureBox7.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(pictureBox6);
            panel3.Controls.Add(lbNewUser);
            panel3.Controls.Add(lblUserValues);
            panel3.Controls.Add(lblUsers);
            panel3.Location = new Point(783, 161);
            panel3.Margin = new Padding(2);
            panel3.Name = "panel3";
            panel3.Size = new Size(249, 156);
            panel3.TabIndex = 8;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.Yellow;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(0, 0);
            pictureBox6.Margin = new Padding(2);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(86, 156);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 2;
            pictureBox6.TabStop = false;
            // 
            // lbNewUser
            // 
            lbNewUser.AutoSize = true;
            lbNewUser.FlatStyle = FlatStyle.Flat;
            lbNewUser.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNewUser.ForeColor = Color.Orange;
            lbNewUser.Location = new Point(113, 99);
            lbNewUser.Margin = new Padding(2, 0, 2, 0);
            lbNewUser.Name = "lbNewUser";
            lbNewUser.Size = new Size(118, 25);
            lbNewUser.TabIndex = 4;
            lbNewUser.Text = "25 New User";
            // 
            // lblUserValues
            // 
            lblUserValues.AutoSize = true;
            lblUserValues.FlatStyle = FlatStyle.Flat;
            lblUserValues.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserValues.ForeColor = Color.Orange;
            lblUserValues.Location = new Point(183, 75);
            lblUserValues.Margin = new Padding(2, 0, 2, 0);
            lblUserValues.Name = "lblUserValues";
            lblUserValues.Size = new Size(42, 25);
            lblUserValues.TabIndex = 3;
            lblUserValues.Text = "120";
            // 
            // lblUsers
            // 
            lblUsers.AutoSize = true;
            lblUsers.BackColor = Color.White;
            lblUsers.FlatStyle = FlatStyle.Flat;
            lblUsers.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUsers.ForeColor = Color.Orange;
            lblUsers.Location = new Point(162, 44);
            lblUsers.Margin = new Padding(2, 0, 2, 0);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(63, 28);
            lblUsers.TabIndex = 2;
            lblUsers.Text = "Users";
            // 
            // pnlVisitors
            // 
            pnlVisitors.BackColor = Color.White;
            pnlVisitors.Controls.Add(pictureBox5);
            pnlVisitors.Controls.Add(lblBounceRate);
            pnlVisitors.Controls.Add(lblVisitorValues);
            pnlVisitors.Controls.Add(lblVisitors);
            pnlVisitors.Location = new Point(519, 161);
            pnlVisitors.Margin = new Padding(2);
            pnlVisitors.Name = "pnlVisitors";
            pnlVisitors.Size = new Size(244, 156);
            pnlVisitors.TabIndex = 7;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Green;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(0, -2);
            pictureBox5.Margin = new Padding(2);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(86, 156);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 1;
            pictureBox5.TabStop = false;
            // 
            // lblBounceRate
            // 
            lblBounceRate.AutoSize = true;
            lblBounceRate.FlatStyle = FlatStyle.Flat;
            lblBounceRate.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBounceRate.ForeColor = Color.Green;
            lblBounceRate.Location = new Point(90, 97);
            lblBounceRate.Margin = new Padding(2, 0, 2, 0);
            lblBounceRate.Name = "lblBounceRate";
            lblBounceRate.Size = new Size(158, 25);
            lblBounceRate.TabIndex = 3;
            lblBounceRate.Text = "Bounce Rate 25%";
            // 
            // lblVisitorValues
            // 
            lblVisitorValues.AutoSize = true;
            lblVisitorValues.FlatStyle = FlatStyle.Flat;
            lblVisitorValues.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVisitorValues.ForeColor = Color.Green;
            lblVisitorValues.Location = new Point(152, 73);
            lblVisitorValues.Margin = new Padding(2, 0, 2, 0);
            lblVisitorValues.Name = "lblVisitorValues";
            lblVisitorValues.Size = new Size(42, 25);
            lblVisitorValues.TabIndex = 2;
            lblVisitorValues.Text = "250";
            // 
            // lblVisitors
            // 
            lblVisitors.AutoSize = true;
            lblVisitors.BackColor = Color.White;
            lblVisitors.FlatStyle = FlatStyle.Flat;
            lblVisitors.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVisitors.ForeColor = Color.Green;
            lblVisitors.Location = new Point(141, 44);
            lblVisitors.Margin = new Padding(2, 0, 2, 0);
            lblVisitors.Name = "lblVisitors";
            lblVisitors.Size = new Size(83, 28);
            lblVisitors.TabIndex = 1;
            lblVisitors.Text = "Visitors";
            // 
            // pnlOrders
            // 
            pnlOrders.BackColor = Color.White;
            pnlOrders.Controls.Add(lbNewOrder);
            pnlOrders.Controls.Add(lblOrderValues);
            pnlOrders.Controls.Add(lblOrderTitle);
            pnlOrders.Controls.Add(pictureBox3);
            pnlOrders.ForeColor = Color.White;
            pnlOrders.Location = new Point(262, 161);
            pnlOrders.Margin = new Padding(8);
            pnlOrders.Name = "pnlOrders";
            pnlOrders.Size = new Size(235, 156);
            pnlOrders.TabIndex = 6;
            // 
            // lbNewOrder
            // 
            lbNewOrder.AutoSize = true;
            lbNewOrder.Font = new Font("Segoe UI", 11F);
            lbNewOrder.ForeColor = Color.Blue;
            lbNewOrder.Location = new Point(95, 97);
            lbNewOrder.Margin = new Padding(2, 0, 2, 0);
            lbNewOrder.Name = "lbNewOrder";
            lbNewOrder.Size = new Size(137, 25);
            lbNewOrder.TabIndex = 2;
            lbNewOrder.Text = "15 New Orders";
            // 
            // lblOrderValues
            // 
            lblOrderValues.AutoSize = true;
            lblOrderValues.FlatStyle = FlatStyle.Flat;
            lblOrderValues.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOrderValues.ForeColor = Color.Blue;
            lblOrderValues.Location = new Point(158, 73);
            lblOrderValues.Margin = new Padding(2, 0, 2, 0);
            lblOrderValues.Name = "lblOrderValues";
            lblOrderValues.Size = new Size(56, 25);
            lblOrderValues.TabIndex = 1;
            lblOrderValues.Text = "1,875";
            // 
            // lblOrderTitle
            // 
            lblOrderTitle.AutoSize = true;
            lblOrderTitle.BackColor = Color.White;
            lblOrderTitle.FlatStyle = FlatStyle.Flat;
            lblOrderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblOrderTitle.ForeColor = Color.Blue;
            lblOrderTitle.Location = new Point(150, 42);
            lblOrderTitle.Margin = new Padding(2, 0, 2, 0);
            lblOrderTitle.Name = "lblOrderTitle";
            lblOrderTitle.Size = new Size(75, 28);
            lblOrderTitle.TabIndex = 0;
            lblOrderTitle.Text = "Orders";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Blue;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 0);
            pictureBox3.Margin = new Padding(2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(86, 156);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // flpStats
            // 
            flpStats.Dock = DockStyle.Top;
            flpStats.Location = new Point(0, 0);
            flpStats.Margin = new Padding(2);
            flpStats.Name = "flpStats";
            flpStats.Size = new Size(1434, 120);
            flpStats.TabIndex = 0;
            flpStats.Paint += flpStats_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1434, 628);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlMainContent);
            Margin = new Padding(2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Electric Shop Management System";
            Activated += Form1_Activated;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            restockpanel15.ResumeLayout(false);
            restockpanel15.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbNotification).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMainContent.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dvgRecentSales).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            pnlVisitors.ResumeLayout(false);
            pnlVisitors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            pnlOrders.ResumeLayout(false);
            pnlOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ImageList imageList1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Button btnCustomers;
        private Button btnItems;
        private Button btnBilling;
        private Button btnLogout;
        private Button btnDashboard;
        private Panel pnlSidebar;
        private Label label3;
        private PictureBox pictureBox2;
        private PictureBox pbNotification;
        private Label lblUserName;
        private PictureBox pictureBox4;
        private Label lblRole;
        private Label lblNotificationBadge;
        private Panel pnlHeader;
        private Panel pnlMainContent;
        private Panel pnlDashboard;
        private Panel panel1;
        private Label lbNewAlert;
        private Label lblAlertValues;
        private Label lblAlert;
        private PictureBox pictureBox7;
        private Panel panel3;
        private PictureBox pictureBox6;
        private Label lbNewUser;
        private Label lblUserValues;
        private Label lblUsers;
        private Panel pnlVisitors;
        private PictureBox pictureBox5;
        private Label lblBounceRate;
        private Label lblVisitorValues;
        private Label lblVisitors;
        private Panel pnlOrders;
        private Label lbNewOrder;
        private Label lblOrderValues;
        private Label lblOrderTitle;
        private PictureBox pictureBox3;
        private FlowLayoutPanel flpStats;
        private DataGridView dvgRecentSales;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colAmount;
        private Panel restockpanel15;
        private Panel panel16;
        private Label Restocklabel34;
    }
}
