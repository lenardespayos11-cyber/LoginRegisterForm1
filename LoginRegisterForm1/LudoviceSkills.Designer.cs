namespace LoginRegisterForm1
{
    partial class LudoviceSkills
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
            this.SkillsLudovice = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ExitSKLudovice = new System.Windows.Forms.Button();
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
            // SkillsLudovice
            // 
            this.SkillsLudovice.AutoSize = true;
            this.SkillsLudovice.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SkillsLudovice.Location = new System.Drawing.Point(53, 58);
            this.SkillsLudovice.Name = "SkillsLudovice";
            this.SkillsLudovice.Size = new System.Drawing.Size(64, 25);
            this.SkillsLudovice.TabIndex = 13;
            this.SkillsLudovice.Text = "Skills";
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
            // ExitSKLudovice
            // 
            this.ExitSKLudovice.BackColor = System.Drawing.Color.Transparent;
            this.ExitSKLudovice.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitSKLudovice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitSKLudovice.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitSKLudovice.FlatAppearance.BorderSize = 0;
            this.ExitSKLudovice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitSKLudovice.ForeColor = System.Drawing.Color.Black;
            this.ExitSKLudovice.Location = new System.Drawing.Point(12, 12);
            this.ExitSKLudovice.Name = "ExitSKLudovice";
            this.ExitSKLudovice.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitSKLudovice.Size = new System.Drawing.Size(27, 23);
            this.ExitSKLudovice.TabIndex = 38;
            this.ExitSKLudovice.UseVisualStyleBackColor = false;
            // 
            // LudoviceSkills
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitSKLudovice);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SkillsLudovice);
            this.Controls.Add(this.pictureBox1);
            this.Name = "LudoviceSkills";
            this.Text = "LudoviceSkills";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label SkillsLudovice;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button ExitSKLudovice;
    }
}