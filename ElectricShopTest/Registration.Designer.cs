namespace ElectricShopTest
{
    partial class Registration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registration));
            label3 = new Label();
            PasswordtextBox3 = new TextBox();
            label2 = new Label();
            UserNametextBox2 = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            label5 = new Label();
            label1 = new Label();
            ConfirmPasswordBox1 = new TextBox();
            label4 = new Label();
            Registerbutton1 = new Button();
            Cancelbutton2 = new Button();
            RoleBox2 = new ComboBox();
            label6 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(395, 103);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 9;
            label3.Text = "Password";
            // 
            // PasswordtextBox3
            // 
            PasswordtextBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PasswordtextBox3.Location = new Point(395, 126);
            PasswordtextBox3.Name = "PasswordtextBox3";
            PasswordtextBox3.PasswordChar = '*';
            PasswordtextBox3.Size = new Size(218, 27);
            PasswordtextBox3.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(395, 34);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 7;
            label2.Text = "UserName";
            // 
            // UserNametextBox2
            // 
            UserNametextBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            UserNametextBox2.Location = new Point(395, 57);
            UserNametextBox2.Name = "UserNametextBox2";
            UserNametextBox2.Size = new Size(218, 27);
            UserNametextBox2.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 448);
            panel1.TabIndex = 10;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(20, 147);
            panel2.Name = "panel2";
            panel2.Size = new Size(186, 127);
            panel2.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(47, 103);
            label5.Name = "label5";
            label5.Size = new Size(98, 20);
            label5.TabIndex = 18;
            label5.Text = "Electric Shop";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(395, 172);
            label1.Name = "label1";
            label1.Size = new Size(137, 20);
            label1.TabIndex = 12;
            label1.Text = "Confirm Password";
            // 
            // ConfirmPasswordBox1
            // 
            ConfirmPasswordBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ConfirmPasswordBox1.Location = new Point(395, 195);
            ConfirmPasswordBox1.Name = "ConfirmPasswordBox1";
            ConfirmPasswordBox1.PasswordChar = '*';
            ConfirmPasswordBox1.Size = new Size(218, 27);
            ConfirmPasswordBox1.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(395, 233);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 14;
            label4.Text = "Role";
            // 
            // Registerbutton1
            // 
            Registerbutton1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Registerbutton1.Location = new Point(384, 341);
            Registerbutton1.Name = "Registerbutton1";
            Registerbutton1.Size = new Size(94, 43);
            Registerbutton1.TabIndex = 15;
            Registerbutton1.Text = "Register";
            Registerbutton1.UseVisualStyleBackColor = true;
            Registerbutton1.Click += Registerbutton1_Click;
            // 
            // Cancelbutton2
            // 
            Cancelbutton2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Cancelbutton2.Location = new Point(531, 341);
            Cancelbutton2.Name = "Cancelbutton2";
            Cancelbutton2.Size = new Size(94, 43);
            Cancelbutton2.TabIndex = 16;
            Cancelbutton2.Text = "Cancel";
            Cancelbutton2.UseVisualStyleBackColor = true;
            Cancelbutton2.Click += Cancelbutton2_Click;
            // 
            // RoleBox2
            // 
            RoleBox2.FormattingEnabled = true;
            RoleBox2.Location = new Point(395, 267);
            RoleBox2.Name = "RoleBox2";
            RoleBox2.Size = new Size(218, 28);
            RoleBox2.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.SaddleBrown;
            label6.Location = new Point(26, 34);
            label6.Name = "label6";
            label6.Size = new Size(180, 28);
            label6.TabIndex = 20;
            label6.Text = "Registration Page";
            // 
            // Registration
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(RoleBox2);
            Controls.Add(Cancelbutton2);
            Controls.Add(Registerbutton1);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(ConfirmPasswordBox1);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(PasswordtextBox3);
            Controls.Add(label2);
            Controls.Add(UserNametextBox2);
            Name = "Registration";
            Text = "Registration";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private TextBox PasswordtextBox3;
        private Label label2;
        private TextBox UserNametextBox2;
        private Panel panel1;
        private Label label1;
        private TextBox ConfirmPasswordBox1;
        private Label label4;
        private Button Registerbutton1;
        private Button Cancelbutton2;
        private ComboBox RoleBox2;
        private Label label5;
        private Panel panel2;
        private Label label6;
    }
}