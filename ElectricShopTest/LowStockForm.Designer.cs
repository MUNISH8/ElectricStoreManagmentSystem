namespace ElectricShopTest
{
    partial class LowStockForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ItemStockdataGridView1 = new DataGridView();
            ItemId = new DataGridViewTextBoxColumn();
            ItemName = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Stock = new DataGridViewTextBoxColumn();
            Manufacturer = new DataGridViewTextBoxColumn();
            label10 = new Label();
            ItemIdBox1 = new TextBox();
            label8 = new Label();
            ItemNameBox2 = new TextBox();
            label1 = new Label();
            CategoryBox1 = new TextBox();
            label2 = new Label();
            PriceBox2 = new TextBox();
            label3 = new Label();
            StockBox3 = new TextBox();
            label4 = new Label();
            ManufacturerBox4 = new TextBox();
            label5 = new Label();
            AddStockbutton2 = new Button();
            LowStockbutton1 = new Button();
            Clearbutton = new Button();
            Backbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)ItemStockdataGridView1).BeginInit();
            SuspendLayout();
            // 
            // ItemStockdataGridView1
            // 
            ItemStockdataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ItemStockdataGridView1.Columns.AddRange(new DataGridViewColumn[] { ItemId, ItemName, Category, Price, Stock, Manufacturer });
            ItemStockdataGridView1.Location = new Point(481, 50);
            ItemStockdataGridView1.Name = "ItemStockdataGridView1";
            ItemStockdataGridView1.RowHeadersWidth = 51;
            ItemStockdataGridView1.Size = new Size(732, 390);
            ItemStockdataGridView1.TabIndex = 0;
            ItemStockdataGridView1.CellDoubleClick += ItemStockdataGridView1_CellDoubleClick;
            // 
            // ItemId
            // 
            ItemId.DataPropertyName = "ItemId";
            ItemId.HeaderText = "Item Id";
            ItemId.MinimumWidth = 6;
            ItemId.Name = "ItemId";
            ItemId.Width = 125;
            // 
            // ItemName
            // 
            ItemName.DataPropertyName = "ItemName";
            ItemName.HeaderText = "Item Name";
            ItemName.MinimumWidth = 6;
            ItemName.Name = "ItemName";
            ItemName.Width = 125;
            // 
            // Category
            // 
            Category.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Category.DataPropertyName = "Category";
            Category.HeaderText = "Category";
            Category.MinimumWidth = 6;
            Category.Name = "Category";
            // 
            // Price
            // 
            Price.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Price.DataPropertyName = "Price";
            Price.HeaderText = "Price";
            Price.MinimumWidth = 6;
            Price.Name = "Price";
            // 
            // Stock
            // 
            Stock.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Stock.DataPropertyName = "Stock";
            Stock.HeaderText = "Stock";
            Stock.MinimumWidth = 6;
            Stock.Name = "Stock";
            // 
            // Manufacturer
            // 
            Manufacturer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Manufacturer.DataPropertyName = "Manufacturer";
            Manufacturer.HeaderText = "Manufacturer";
            Manufacturer.MinimumWidth = 6;
            Manufacturer.Name = "Manufacturer";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.Location = new Point(24, 50);
            label10.Name = "label10";
            label10.Size = new Size(60, 20);
            label10.TabIndex = 51;
            label10.Text = "Item Id";
            // 
            // ItemIdBox1
            // 
            ItemIdBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ItemIdBox1.Location = new Point(24, 81);
            ItemIdBox1.Name = "ItemIdBox1";
            ItemIdBox1.Size = new Size(174, 27);
            ItemIdBox1.TabIndex = 50;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(265, 50);
            label8.Name = "label8";
            label8.Size = new Size(88, 20);
            label8.TabIndex = 47;
            label8.Text = "Item Name";
            // 
            // ItemNameBox2
            // 
            ItemNameBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ItemNameBox2.Location = new Point(265, 81);
            ItemNameBox2.Name = "ItemNameBox2";
            ItemNameBox2.Size = new Size(174, 27);
            ItemNameBox2.TabIndex = 46;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(24, 167);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 55;
            // 
            // CategoryBox1
            // 
            CategoryBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            CategoryBox1.Location = new Point(24, 147);
            CategoryBox1.Name = "CategoryBox1";
            CategoryBox1.Size = new Size(174, 27);
            CategoryBox1.TabIndex = 54;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(265, 124);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 53;
            label2.Text = "Price";
            // 
            // PriceBox2
            // 
            PriceBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PriceBox2.Location = new Point(265, 147);
            PriceBox2.Name = "PriceBox2";
            PriceBox2.Size = new Size(174, 27);
            PriceBox2.TabIndex = 52;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(24, 189);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 59;
            label3.Text = "Stock";
            // 
            // StockBox3
            // 
            StockBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            StockBox3.Location = new Point(24, 220);
            StockBox3.Name = "StockBox3";
            StockBox3.Size = new Size(174, 27);
            StockBox3.TabIndex = 58;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(265, 189);
            label4.Name = "label4";
            label4.Size = new Size(105, 20);
            label4.TabIndex = 57;
            label4.Text = "Manufacturer";
            // 
            // ManufacturerBox4
            // 
            ManufacturerBox4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ManufacturerBox4.Location = new Point(265, 220);
            ManufacturerBox4.Name = "ManufacturerBox4";
            ManufacturerBox4.Size = new Size(174, 27);
            ManufacturerBox4.TabIndex = 56;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(24, 124);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 60;
            label5.Text = "Category";
            // 
            // AddStockbutton2
            // 
            AddStockbutton2.BackColor = SystemColors.Highlight;
            AddStockbutton2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            AddStockbutton2.Location = new Point(294, 408);
            AddStockbutton2.Name = "AddStockbutton2";
            AddStockbutton2.Size = new Size(126, 48);
            AddStockbutton2.TabIndex = 62;
            AddStockbutton2.Text = "Add Stock";
            AddStockbutton2.UseVisualStyleBackColor = false;
            AddStockbutton2.Click += AddStockbutton2_Click;
            // 
            // LowStockbutton1
            // 
            LowStockbutton1.BackColor = SystemColors.Highlight;
            LowStockbutton1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LowStockbutton1.Location = new Point(37, 408);
            LowStockbutton1.Name = "LowStockbutton1";
            LowStockbutton1.Size = new Size(114, 48);
            LowStockbutton1.TabIndex = 61;
            LowStockbutton1.Text = "Low Stock";
            LowStockbutton1.UseVisualStyleBackColor = false;
            LowStockbutton1.Click += LowStockbutton1_Click;
            // 
            // Clearbutton
            // 
            Clearbutton.BackColor = Color.Red;
            Clearbutton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Clearbutton.Location = new Point(294, 322);
            Clearbutton.Name = "Clearbutton";
            Clearbutton.Size = new Size(126, 48);
            Clearbutton.TabIndex = 64;
            Clearbutton.Text = "Clear";
            Clearbutton.UseVisualStyleBackColor = false;
            Clearbutton.Click += Clearbutton_Click;
            // 
            // Backbutton
            // 
            Backbutton.BackColor = Color.IndianRed;
            Backbutton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Backbutton.Location = new Point(37, 322);
            Backbutton.Name = "Backbutton";
            Backbutton.Size = new Size(114, 48);
            Backbutton.TabIndex = 65;
            Backbutton.Text = "Back";
            Backbutton.UseVisualStyleBackColor = false;
            Backbutton.Click += Backbutton_Click;
            // 
            // LowStockForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1242, 533);
            Controls.Add(Backbutton);
            Controls.Add(Clearbutton);
            Controls.Add(AddStockbutton2);
            Controls.Add(LowStockbutton1);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(StockBox3);
            Controls.Add(label4);
            Controls.Add(ManufacturerBox4);
            Controls.Add(label1);
            Controls.Add(CategoryBox1);
            Controls.Add(label2);
            Controls.Add(PriceBox2);
            Controls.Add(label10);
            Controls.Add(ItemIdBox1);
            Controls.Add(label8);
            Controls.Add(ItemNameBox2);
            Controls.Add(ItemStockdataGridView1);
            Name = "LowStockForm";
            Text = "LowStockForm";
            ((System.ComponentModel.ISupportInitialize)ItemStockdataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView ItemStockdataGridView1;
        private Label label10;
        private TextBox ItemIdBox1;
        private Label label8;
        private TextBox ItemNameBox2;
        private Label label1;
        private TextBox CategoryBox1;
        private Label label2;
        private TextBox PriceBox2;
        private Label label3;
        private TextBox StockBox3;
        private Label label4;
        private TextBox ManufacturerBox4;
        private Label label5;
        private Button AddStockbutton2;
        private Button LowStockbutton1;
        private Button Clearbutton;
        private Button Backbutton;
        private DataGridViewTextBoxColumn ItemId;
        private DataGridViewTextBoxColumn ItemName;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Stock;
        private DataGridViewTextBoxColumn Manufacturer;
    }
}