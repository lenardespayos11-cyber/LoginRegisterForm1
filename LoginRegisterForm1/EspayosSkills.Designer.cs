namespace LoginRegisterForm1
{
    partial class EspayosSkills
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
            this.SkillsEspayos = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ExitSKEspayos = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "label2";
            // 
            // SkillsEspayos
            // 
            this.SkillsEspayos.AutoSize = true;
            this.SkillsEspayos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SkillsEspayos.Location = new System.Drawing.Point(53, 58);
            this.SkillsEspayos.Name = "SkillsEspayos";
            this.SkillsEspayos.Size = new System.Drawing.Size(64, 25);
            this.SkillsEspayos.TabIndex = 9;
            this.SkillsEspayos.Text = "Skills";
            this.SkillsEspayos.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.image__49_;
            this.pictureBox1.Location = new System.Drawing.Point(521, 174);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(259, 258);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // ExitSKEspayos
            // 
            this.ExitSKEspayos.BackColor = System.Drawing.Color.Transparent;
            this.ExitSKEspayos.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitSKEspayos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitSKEspayos.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitSKEspayos.FlatAppearance.BorderSize = 0;
            this.ExitSKEspayos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitSKEspayos.ForeColor = System.Drawing.Color.Black;
            this.ExitSKEspayos.Location = new System.Drawing.Point(12, 12);
            this.ExitSKEspayos.Name = "ExitSKEspayos";
            this.ExitSKEspayos.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitSKEspayos.Size = new System.Drawing.Size(27, 23);
            this.ExitSKEspayos.TabIndex = 37;
            this.ExitSKEspayos.UseVisualStyleBackColor = false;
            // 
            // EspayosSkills
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitSKEspayos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SkillsEspayos);
            this.Controls.Add(this.pictureBox1);
            this.Name = "EspayosSkills";
            this.Text = "EspayosSkills";
            this.Load += new System.EventHandler(this.EspayosSkills_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label SkillsEspayos;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button ExitSKEspayos;
    }
}