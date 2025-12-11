namespace LoginRegisterForm1
{
    partial class LudoviceHobbies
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
            this.label2 = new System.Windows.Forms.Label();
            this.HobbiesLudovice = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ExitHBLudovice = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 14;
            this.label2.Text = "label2";
            // 
            // HobbiesLudovice
            // 
            this.HobbiesLudovice.AutoSize = true;
            this.HobbiesLudovice.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HobbiesLudovice.Location = new System.Drawing.Point(53, 58);
            this.HobbiesLudovice.Name = "HobbiesLudovice";
            this.HobbiesLudovice.Size = new System.Drawing.Size(91, 25);
            this.HobbiesLudovice.TabIndex = 13;
            this.HobbiesLudovice.Text = "Hobbies";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.image__49_;
            this.pictureBox1.Location = new System.Drawing.Point(521, 174);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(259, 258);
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // ExitHBLudovice
            // 
            this.ExitHBLudovice.BackColor = System.Drawing.Color.Transparent;
            this.ExitHBLudovice.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitHBLudovice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitHBLudovice.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitHBLudovice.FlatAppearance.BorderSize = 0;
            this.ExitHBLudovice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitHBLudovice.ForeColor = System.Drawing.Color.Black;
            this.ExitHBLudovice.Location = new System.Drawing.Point(12, 12);
            this.ExitHBLudovice.Name = "ExitHBLudovice";
            this.ExitHBLudovice.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitHBLudovice.Size = new System.Drawing.Size(27, 23);
            this.ExitHBLudovice.TabIndex = 38;
            this.ExitHBLudovice.UseVisualStyleBackColor = false;
            // 
            // LudoviceHobbies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitHBLudovice);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.HobbiesLudovice);
            this.Controls.Add(this.pictureBox1);
            this.Name = "LudoviceHobbies";
            this.Text = "LudoviceHobbies";
            this.Load += new System.EventHandler(this.LudoviceHobbies_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label HobbiesLudovice;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button ExitHBLudovice;
    }
}