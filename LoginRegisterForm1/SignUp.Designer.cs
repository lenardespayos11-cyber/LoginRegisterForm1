namespace LoginRegisterForm1
{
    partial class SignUp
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
            this.ShowPasswordCB2 = new System.Windows.Forms.CheckBox();
            this.SignUpB2 = new System.Windows.Forms.Button();
            this.ConfirmPasswordTB1 = new System.Windows.Forms.TextBox();
            this.UsernameTB2 = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.GetStarted = new System.Windows.Forms.Label();
            this.Joinus = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.UsernameLabel2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ConfirmPassSignup = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.PasswordTB2 = new System.Windows.Forms.TextBox();
            this.PasswordSignup = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ShowPasswordCB2
            // 
            this.ShowPasswordCB2.AutoSize = true;
            this.ShowPasswordCB2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShowPasswordCB2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ShowPasswordCB2.Location = new System.Drawing.Point(656, 270);
            this.ShowPasswordCB2.Name = "ShowPasswordCB2";
            this.ShowPasswordCB2.Size = new System.Drawing.Size(117, 16);
            this.ShowPasswordCB2.TabIndex = 21;
            this.ShowPasswordCB2.Text = "Show Password?";
            this.ShowPasswordCB2.UseVisualStyleBackColor = true;
            this.ShowPasswordCB2.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // SignUpB2
            // 
            this.SignUpB2.BackColor = System.Drawing.Color.Transparent;
            this.SignUpB2.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.c6efb3bd_16ae_4dfb_a7c6_41b30336ab42;
            this.SignUpB2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.SignUpB2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SignUpB2.ForeColor = System.Drawing.Color.Black;
            this.SignUpB2.Location = new System.Drawing.Point(563, 322);
            this.SignUpB2.Name = "SignUpB2";
            this.SignUpB2.Size = new System.Drawing.Size(204, 37);
            this.SignUpB2.TabIndex = 20;
            this.SignUpB2.Text = "Sign Up";
            this.SignUpB2.UseVisualStyleBackColor = false;
            this.SignUpB2.Click += new System.EventHandler(this.button1_Click);
            // 
            // ConfirmPasswordTB1
            // 
            this.ConfirmPasswordTB1.Location = new System.Drawing.Point(563, 244);
            this.ConfirmPasswordTB1.Name = "ConfirmPasswordTB1";
            this.ConfirmPasswordTB1.Size = new System.Drawing.Size(204, 20);
            this.ConfirmPasswordTB1.TabIndex = 19;
            this.ConfirmPasswordTB1.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // UsernameTB2
            // 
            this.UsernameTB2.Location = new System.Drawing.Point(563, 137);
            this.UsernameTB2.Name = "UsernameTB2";
            this.UsernameTB2.Size = new System.Drawing.Size(204, 20);
            this.UsernameTB2.TabIndex = 18;
            this.UsernameTB2.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::LoginRegisterForm1.Properties.Resources._8b19a43a_41b2_4c97_8928_0f8bbedac057;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.GetStarted);
            this.panel1.Controls.Add(this.Joinus);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(516, 516);
            this.panel1.TabIndex = 12;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // GetStarted
            // 
            this.GetStarted.AutoSize = true;
            this.GetStarted.BackColor = System.Drawing.Color.Transparent;
            this.GetStarted.Font = new System.Drawing.Font("Microsoft Sans Serif", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GetStarted.ForeColor = System.Drawing.Color.White;
            this.GetStarted.Location = new System.Drawing.Point(119, 220);
            this.GetStarted.Name = "GetStarted";
            this.GetStarted.Size = new System.Drawing.Size(205, 38);
            this.GetStarted.TabIndex = 0;
            this.GetStarted.Text = "Get Started!";
            // 
            // Joinus
            // 
            this.Joinus.AutoSize = true;
            this.Joinus.BackColor = System.Drawing.Color.Transparent;
            this.Joinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Joinus.ForeColor = System.Drawing.Color.White;
            this.Joinus.Location = new System.Drawing.Point(128, 260);
            this.Joinus.Name = "Joinus";
            this.Joinus.Size = new System.Drawing.Size(156, 32);
            this.Joinus.TabIndex = 1;
            this.Joinus.Text = "Join us today and create \r\naccount";
            this.Joinus.Click += new System.EventHandler(this.label2_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label7.Location = new System.Drawing.Point(702, 472);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 12);
            this.label7.TabIndex = 17;
            this.label7.Text = "Sign in here";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // UsernameLabel2
            // 
            this.UsernameLabel2.AutoSize = true;
            this.UsernameLabel2.BackColor = System.Drawing.Color.Transparent;
            this.UsernameLabel2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UsernameLabel2.Location = new System.Drawing.Point(560, 120);
            this.UsernameLabel2.Name = "UsernameLabel2";
            this.UsernameLabel2.Size = new System.Drawing.Size(67, 14);
            this.UsernameLabel2.TabIndex = 14;
            this.UsernameLabel2.Text = "Username";
            this.UsernameLabel2.Click += new System.EventHandler(this.label4_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(554, 472);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(150, 12);
            this.label6.TabIndex = 16;
            this.label6.Text = "Already have an account?";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // ConfirmPassSignup
            // 
            this.ConfirmPassSignup.AutoSize = true;
            this.ConfirmPassSignup.BackColor = System.Drawing.Color.Transparent;
            this.ConfirmPassSignup.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConfirmPassSignup.Location = new System.Drawing.Point(560, 227);
            this.ConfirmPassSignup.Name = "ConfirmPassSignup";
            this.ConfirmPassSignup.Size = new System.Drawing.Size(115, 14);
            this.ConfirmPassSignup.TabIndex = 15;
            this.ConfirmPassSignup.Text = "Confirm Password";
            this.ConfirmPassSignup.Click += new System.EventHandler(this.label5_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(550, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 31);
            this.label3.TabIndex = 13;
            this.label3.Text = "Sign Up";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // PasswordTB2
            // 
            this.PasswordTB2.Location = new System.Drawing.Point(563, 192);
            this.PasswordTB2.Name = "PasswordTB2";
            this.PasswordTB2.Size = new System.Drawing.Size(204, 20);
            this.PasswordTB2.TabIndex = 23;
            // 
            // PasswordSignup
            // 
            this.PasswordSignup.AutoSize = true;
            this.PasswordSignup.BackColor = System.Drawing.Color.Transparent;
            this.PasswordSignup.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PasswordSignup.Location = new System.Drawing.Point(560, 175);
            this.PasswordSignup.Name = "PasswordSignup";
            this.PasswordSignup.Size = new System.Drawing.Size(66, 14);
            this.PasswordSignup.TabIndex = 22;
            this.PasswordSignup.Text = "Password";
            this.PasswordSignup.Click += new System.EventHandler(this.label1_Click);
            // 
            // SignUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 508);
            this.Controls.Add(this.PasswordTB2);
            this.Controls.Add(this.PasswordSignup);
            this.Controls.Add(this.ShowPasswordCB2);
            this.Controls.Add(this.SignUpB2);
            this.Controls.Add(this.ConfirmPasswordTB1);
            this.Controls.Add(this.UsernameTB2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.UsernameLabel2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.ConfirmPassSignup);
            this.Controls.Add(this.label3);
            this.Name = "SignUp";
            this.Text = "SignUp";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox ShowPasswordCB2;
        private System.Windows.Forms.Button SignUpB2;
        private System.Windows.Forms.TextBox ConfirmPasswordTB1;
        private System.Windows.Forms.TextBox UsernameTB2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label GetStarted;
        private System.Windows.Forms.Label Joinus;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label UsernameLabel2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label ConfirmPassSignup;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox PasswordTB2;
        private System.Windows.Forms.Label PasswordSignup;
    }
}