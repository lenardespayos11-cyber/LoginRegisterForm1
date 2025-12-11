namespace LoginRegisterForm1
{
    partial class SignIn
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.WelcomeBack = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.UsernameTB1 = new System.Windows.Forms.TextBox();
            this.PasswordTB1 = new System.Windows.Forms.TextBox();
            this.SignInB1 = new System.Windows.Forms.Button();
            this.ShowPassCB1 = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::LoginRegisterForm1.Properties.Resources._8b19a43a_41b2_4c97_8928_0f8bbedac057;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.WelcomeBack);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(-5, -4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(516, 516);
            this.panel1.TabIndex = 0;
            // 
            // WelcomeBack
            // 
            this.WelcomeBack.AutoSize = true;
            this.WelcomeBack.BackColor = System.Drawing.Color.Transparent;
            this.WelcomeBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WelcomeBack.ForeColor = System.Drawing.Color.White;
            this.WelcomeBack.Location = new System.Drawing.Point(119, 220);
            this.WelcomeBack.Name = "WelcomeBack";
            this.WelcomeBack.Size = new System.Drawing.Size(258, 38);
            this.WelcomeBack.TabIndex = 0;
            this.WelcomeBack.Text = "Welcome Back!";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(128, 260);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(212, 48);
            this.label2.TabIndex = 1;
            this.label2.Text = "You can sign in to access with your\r\nexisting account.\r\n ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(546, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 31);
            this.label3.TabIndex = 2;
            this.label3.Text = "Sign In";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(555, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 14);
            this.label4.TabIndex = 3;
            this.label4.Text = "Username";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(555, 224);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 14);
            this.label5.TabIndex = 4;
            this.label5.Text = "Password";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(570, 470);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 12);
            this.label6.TabIndex = 5;
            this.label6.Text = "New here?";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label7.Location = new System.Drawing.Point(632, 470);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 12);
            this.label7.TabIndex = 6;
            this.label7.Text = "Create an Accont";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // UsernameTB1
            // 
            this.UsernameTB1.Location = new System.Drawing.Point(558, 173);
            this.UsernameTB1.Name = "UsernameTB1";
            this.UsernameTB1.Size = new System.Drawing.Size(204, 20);
            this.UsernameTB1.TabIndex = 8;
            this.UsernameTB1.TextChanged += new System.EventHandler(this.UsernameTB1_TextChanged);
            // 
            // PasswordTB1
            // 
            this.PasswordTB1.Location = new System.Drawing.Point(558, 241);
            this.PasswordTB1.Name = "PasswordTB1";
            this.PasswordTB1.Size = new System.Drawing.Size(204, 20);
            this.PasswordTB1.TabIndex = 9;
            this.PasswordTB1.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // SignInB1
            // 
            this.SignInB1.BackColor = System.Drawing.Color.Transparent;
            this.SignInB1.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.c6efb3bd_16ae_4dfb_a7c6_41b30336ab42;
            this.SignInB1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.SignInB1.FlatAppearance.BorderSize = 0;
            this.SignInB1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SignInB1.ForeColor = System.Drawing.Color.Black;
            this.SignInB1.Location = new System.Drawing.Point(558, 319);
            this.SignInB1.Name = "SignInB1";
            this.SignInB1.Size = new System.Drawing.Size(204, 35);
            this.SignInB1.TabIndex = 10;
            this.SignInB1.Text = "Sign In";
            this.SignInB1.UseVisualStyleBackColor = false;
            this.SignInB1.Click += new System.EventHandler(this.SignInB1_Click);
            // 
            // ShowPassCB1
            // 
            this.ShowPassCB1.AutoSize = true;
            this.ShowPassCB1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShowPassCB1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ShowPassCB1.Location = new System.Drawing.Point(651, 267);
            this.ShowPassCB1.Name = "ShowPassCB1";
            this.ShowPassCB1.Size = new System.Drawing.Size(117, 16);
            this.ShowPassCB1.TabIndex = 11;
            this.ShowPassCB1.Text = "Show Password?";
            this.ShowPassCB1.UseVisualStyleBackColor = true;
            this.ShowPassCB1.CheckedChanged += new System.EventHandler(this.ShowPassCB1_CheckedChanged);
            // 
            // SignIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 508);
            this.Controls.Add(this.ShowPassCB1);
            this.Controls.Add(this.SignInB1);
            this.Controls.Add(this.PasswordTB1);
            this.Controls.Add(this.UsernameTB1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Name = "SignIn";
            this.Text = "Sign In";
            this.Load += new System.EventHandler(this.SignIn_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label WelcomeBack;
        private System.Windows.Forms.TextBox UsernameTB1;
        private System.Windows.Forms.TextBox PasswordTB1;
        private System.Windows.Forms.Button SignInB1;
        private System.Windows.Forms.CheckBox ShowPassCB1;
    }
}

