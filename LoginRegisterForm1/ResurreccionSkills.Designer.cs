namespace LoginRegisterForm1
{
    partial class ResurreccionSkills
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
            this.SkillsLance = new System.Windows.Forms.Label();
            this.ExitSKResurreccion = new System.Windows.Forms.Button();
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
            // SkillsLance
            // 
            this.SkillsLance.AutoSize = true;
            this.SkillsLance.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SkillsLance.Location = new System.Drawing.Point(53, 58);
            this.SkillsLance.Name = "SkillsLance";
            this.SkillsLance.Size = new System.Drawing.Size(64, 25);
            this.SkillsLance.TabIndex = 13;
            this.SkillsLance.Text = "Skills";
            // 
            // ExitSKResurreccion
            // 
            this.ExitSKResurreccion.BackColor = System.Drawing.Color.Transparent;
            this.ExitSKResurreccion.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitSKResurreccion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitSKResurreccion.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitSKResurreccion.FlatAppearance.BorderSize = 0;
            this.ExitSKResurreccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitSKResurreccion.ForeColor = System.Drawing.Color.Black;
            this.ExitSKResurreccion.Location = new System.Drawing.Point(12, 12);
            this.ExitSKResurreccion.Name = "ExitSKResurreccion";
            this.ExitSKResurreccion.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitSKResurreccion.Size = new System.Drawing.Size(27, 23);
            this.ExitSKResurreccion.TabIndex = 38;
            this.ExitSKResurreccion.UseVisualStyleBackColor = false;
            // 
            // ResurreccionSkills
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitSKResurreccion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SkillsLance);
            this.Name = "ResurreccionSkills";
            this.Text = "ResurreccionSkills";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label SkillsLance;
        private System.Windows.Forms.Button ExitSKResurreccion;
    }
}