namespace LoginRegisterForm1
{
    partial class CruzSkills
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
            this.SkillsCruz = new System.Windows.Forms.Label();
            this.ExitSKCruz = new System.Windows.Forms.Button();
            this.CruzPC = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.CruzPC)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 18;
            this.label2.Text = "label2";
            // 
            // SkillsCruz
            // 
            this.SkillsCruz.AutoSize = true;
            this.SkillsCruz.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SkillsCruz.Location = new System.Drawing.Point(53, 58);
            this.SkillsCruz.Name = "SkillsCruz";
            this.SkillsCruz.Size = new System.Drawing.Size(64, 25);
            this.SkillsCruz.TabIndex = 17;
            this.SkillsCruz.Text = "Skills";
            // 
            // ExitSKCruz
            // 
            this.ExitSKCruz.BackColor = System.Drawing.Color.Transparent;
            this.ExitSKCruz.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitSKCruz.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitSKCruz.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitSKCruz.FlatAppearance.BorderSize = 0;
            this.ExitSKCruz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitSKCruz.ForeColor = System.Drawing.Color.Black;
            this.ExitSKCruz.Location = new System.Drawing.Point(12, 12);
            this.ExitSKCruz.Name = "ExitSKCruz";
            this.ExitSKCruz.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitSKCruz.Size = new System.Drawing.Size(27, 23);
            this.ExitSKCruz.TabIndex = 36;
            this.ExitSKCruz.UseVisualStyleBackColor = false;
            // 
            // CruzPC
            // 
            this.CruzPC.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.image__49_;
            this.CruzPC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CruzPC.Location = new System.Drawing.Point(399, -2);
            this.CruzPC.Name = "CruzPC";
            this.CruzPC.Size = new System.Drawing.Size(403, 454);
            this.CruzPC.TabIndex = 37;
            this.CruzPC.TabStop = false;
            // 
            // CruzSkills
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.CruzPC);
            this.Controls.Add(this.ExitSKCruz);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SkillsCruz);
            this.Name = "CruzSkills";
            this.Text = "CruzSkills";
            ((System.ComponentModel.ISupportInitialize)(this.CruzPC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label SkillsCruz;
        private System.Windows.Forms.Button ExitSKCruz;
        private System.Windows.Forms.PictureBox CruzPC;
    }
}