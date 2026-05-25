namespace ElectricShopTest
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            label6 = new Label();
            panel2 = new Panel();
            label1 = new Label();
            UserNametextBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            PasswordtextBox2 = new TextBox();
            Loginbutton1 = new Button();
            Registerbutton1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(313, 467);
            panel1.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.SaddleBrown;
            label6.Location = new Point(75, 96);
            label6.Name = "label6";
            label6.Size = new Size(116, 28);
            label6.TabIndex = 21;
            label6.Text = "Login Page";
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(26, 175);
            panel2.Name = "panel2";
            panel2.Size = new Size(238, 106);
            panel2.TabIndex = 6;
            panel2.Paint += panel2_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(84, 137);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 1;
            label1.Text = "Electric Shop";
            // 
            // UserNametextBox1
            // 
            UserNametextBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            UserNametextBox1.Location = new Point(449, 141);
            UserNametextBox1.Name = "UserNametextBox1";
            UserNametextBox1.Size = new Size(218, 27);
            UserNametextBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(449, 118);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 3;
            label2.Text = "User Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(449, 187);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 5;
            label3.Text = "Password";
            // 
            // PasswordtextBox2
            // 
            PasswordtextBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PasswordtextBox2.Location = new Point(449, 210);
            PasswordtextBox2.Name = "PasswordtextBox2";
            PasswordtextBox2.PasswordChar = '*';
            PasswordtextBox2.Size = new Size(218, 27);
            PasswordtextBox2.TabIndex = 4;
            // 
            // Loginbutton1
            // 
            Loginbutton1.BackColor = SystemColors.Info;
            Loginbutton1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Loginbutton1.Location = new Point(418, 289);
            Loginbutton1.Name = "Loginbutton1";
            Loginbutton1.Size = new Size(114, 48);
            Loginbutton1.TabIndex = 7;
            Loginbutton1.Text = "Login";
            Loginbutton1.UseVisualStyleBackColor = false;
            Loginbutton1.Click += Loginbutton1_Click_1;
            Loginbutton1.MouseLeave += button1_MouseLeave;
            Loginbutton1.MouseHover += button1_MouseHover;
            // 
            // Registerbutton1
            // 
            Registerbutton1.BackColor = SystemColors.Info;
            Registerbutton1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Registerbutton1.Location = new Point(583, 289);
            Registerbutton1.Name = "Registerbutton1";
            Registerbutton1.Size = new Size(114, 48);
            Registerbutton1.TabIndex = 8;
            Registerbutton1.Text = "Register";
            Registerbutton1.UseVisualStyleBackColor = false;
            Registerbutton1.Click += Registerbutton1_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 469);
            Controls.Add(Registerbutton1);
            Controls.Add(Loginbutton1);
            Controls.Add(label3);
            Controls.Add(PasswordtextBox2);
            Controls.Add(label2);
            Controls.Add(UserNametextBox1);
            Controls.Add(panel1);
            Name = "Login";
            Text = "Login";
            MouseClick += Login_MouseClick;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox UserNametextBox1;
        private Label label2;
        private Label label3;
        private TextBox PasswordtextBox2;
        private Panel panel2;
        private Button Loginbutton1;
        private Button Registerbutton1;
        private Label label6;
    }
}