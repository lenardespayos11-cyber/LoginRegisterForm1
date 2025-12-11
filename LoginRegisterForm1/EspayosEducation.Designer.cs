namespace LoginRegisterForm1
{
    partial class EspayosEducation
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
            this.EducationEspayos = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ExitEDUEspayos = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(68, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(237, 119);
            this.label2.TabIndex = 14;
            this.label2.Text = "Junior High \r\nMaysan National High-school \r\n2018-2022\r\n\r\nSenior High\r\nSt. jude ma" +
    "linta National High-school\r\n2022-2024";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // EducationEspayos
            // 
            this.EducationEspayos.AutoSize = true;
            this.EducationEspayos.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EducationEspayos.Location = new System.Drawing.Point(50, 59);
            this.EducationEspayos.Name = "EducationEspayos";
            this.EducationEspayos.Size = new System.Drawing.Size(144, 31);
            this.EducationEspayos.TabIndex = 13;
            this.EducationEspayos.Text = "Education";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.image__49_;
            this.pictureBox1.Location = new System.Drawing.Point(502, 174);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(278, 258);
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // ExitEDUEspayos
            // 
            this.ExitEDUEspayos.BackColor = System.Drawing.Color.Transparent;
            this.ExitEDUEspayos.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitEDUEspayos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitEDUEspayos.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitEDUEspayos.FlatAppearance.BorderSize = 0;
            this.ExitEDUEspayos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitEDUEspayos.ForeColor = System.Drawing.Color.Black;
            this.ExitEDUEspayos.Location = new System.Drawing.Point(12, 12);
            this.ExitEDUEspayos.Name = "ExitEDUEspayos";
            this.ExitEDUEspayos.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitEDUEspayos.Size = new System.Drawing.Size(27, 23);
            this.ExitEDUEspayos.TabIndex = 37;
            this.ExitEDUEspayos.UseVisualStyleBackColor = false;
            // 
            // EspayosEducation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitEDUEspayos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.EducationEspayos);
            this.Controls.Add(this.pictureBox1);
            this.Name = "EspayosEducation";
            this.Text = "EspayosEducation";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label EducationEspayos;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button ExitEDUEspayos;
    }
}