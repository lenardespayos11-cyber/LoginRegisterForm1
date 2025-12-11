namespace LoginRegisterForm1
{
    partial class CruzEducation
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
            this.EducationCruz = new System.Windows.Forms.Label();
            this.ExitEduCruz = new System.Windows.Forms.Button();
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
            this.label2.TabIndex = 6;
            this.label2.Text = "label2";
            // 
            // EducationCruz
            // 
            this.EducationCruz.AutoSize = true;
            this.EducationCruz.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EducationCruz.Location = new System.Drawing.Point(53, 58);
            this.EducationCruz.Name = "EducationCruz";
            this.EducationCruz.Size = new System.Drawing.Size(108, 25);
            this.EducationCruz.TabIndex = 5;
            this.EducationCruz.Text = "Education";
            // 
            // ExitEduCruz
            // 
            this.ExitEduCruz.BackColor = System.Drawing.Color.Transparent;
            this.ExitEduCruz.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.left;
            this.ExitEduCruz.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ExitEduCruz.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitEduCruz.FlatAppearance.BorderSize = 0;
            this.ExitEduCruz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitEduCruz.ForeColor = System.Drawing.Color.Black;
            this.ExitEduCruz.Location = new System.Drawing.Point(12, 12);
            this.ExitEduCruz.Name = "ExitEduCruz";
            this.ExitEduCruz.Padding = new System.Windows.Forms.Padding(1, 2, 3, 4);
            this.ExitEduCruz.Size = new System.Drawing.Size(27, 23);
            this.ExitEduCruz.TabIndex = 36;
            this.ExitEduCruz.UseVisualStyleBackColor = false;
            // 
            // CruzPC
            // 
            this.CruzPC.BackgroundImage = global::LoginRegisterForm1.Properties.Resources.image__49_;
            this.CruzPC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CruzPC.Location = new System.Drawing.Point(397, 0);
            this.CruzPC.Name = "CruzPC";
            this.CruzPC.Size = new System.Drawing.Size(403, 454);
            this.CruzPC.TabIndex = 37;
            this.CruzPC.TabStop = false;
            // 
            // CruzEducation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.CruzPC);
            this.Controls.Add(this.ExitEduCruz);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.EducationCruz);
            this.Name = "CruzEducation";
            this.Text = "CruzEducation";
            ((System.ComponentModel.ISupportInitialize)(this.CruzPC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label EducationCruz;
        private System.Windows.Forms.Button ExitEduCruz;
        private System.Windows.Forms.PictureBox CruzPC;
    }
}