namespace LoginRegisterForm1
{
    partial class EspayosHobbies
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
            this.HobbiesEspayos = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ExitHBEspayos = new System.Windows.Forms.Button();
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
            // HobbiesEspayos
            // 
            this.HobbiesEspayos.AutoSize = true;
            this.HobbiesEspayos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HobbiesEspayos.Location = new System.Drawing.Point(53, 58);
            this.HobbiesEspayos.Name = "HobbiesEspayos";
            this.HobbiesEspayos.Size = new System.Drawing.Size(91, 25);
            this.HobbiesEspayos.TabIndex = 13;
            this.HobbiesEspayos.Text = "Hobbies";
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
            // ExitHBEspayos
            // 
            this.ExitHBEspayos.BackColor = System.Drawing.Color.Transparent;
            this.ExitHBEspayos.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitHBEspayos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitHBEspayos.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitHBEspayos.FlatAppearance.BorderSize = 0;
            this.ExitHBEspayos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitHBEspayos.ForeColor = System.Drawing.Color.Black;
            this.ExitHBEspayos.Location = new System.Drawing.Point(12, 12);
            this.ExitHBEspayos.Name = "ExitHBEspayos";
            this.ExitHBEspayos.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitHBEspayos.Size = new System.Drawing.Size(27, 23);
            this.ExitHBEspayos.TabIndex = 37;
            this.ExitHBEspayos.UseVisualStyleBackColor = false;
            // 
            // EspayosHobbies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitHBEspayos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.HobbiesEspayos);
            this.Controls.Add(this.pictureBox1);
            this.Name = "EspayosHobbies";
            this.Text = "EspayosHobbies";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label HobbiesEspayos;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button ExitHBEspayos;
    }
}