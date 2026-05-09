namespace project
{
    partial class Form2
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
            this.btnRandevu = new System.Windows.Forms.Button();
            this.ürünComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.hizmetLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.panel1.Controls.Add(this.btnRandevu);
            this.panel1.Controls.Add(this.ürünComboBox);
            this.panel1.Location = new System.Drawing.Point(52, 113);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(675, 301);
            this.panel1.TabIndex = 0;
            // 
            // btnRandevu
            // 
            this.btnRandevu.BackColor = System.Drawing.Color.Maroon;
            this.btnRandevu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRandevu.ForeColor = System.Drawing.Color.White;
            this.btnRandevu.Location = new System.Drawing.Point(522, 205);
            this.btnRandevu.Name = "btnRandevu";
            this.btnRandevu.Size = new System.Drawing.Size(150, 93);
            this.btnRandevu.TabIndex = 1;
            this.btnRandevu.Text = "Randevu Oluştur ->";
            this.btnRandevu.UseVisualStyleBackColor = false;
            this.btnRandevu.Click += new System.EventHandler(this.btnRandevu_Click);
            // 
            // ürünComboBox
            // 
            this.ürünComboBox.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ürünComboBox.FormattingEnabled = true;
            this.ürünComboBox.Location = new System.Drawing.Point(136, 36);
            this.ürünComboBox.Name = "ürünComboBox";
            this.ürünComboBox.Size = new System.Drawing.Size(432, 36);
            this.ürünComboBox.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(412, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 37);
            this.label1.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(181, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(411, 40);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tercih Ettiğiniz Ürünü Seçiniz";
            // 
            // hizmetLabel
            // 
            this.hizmetLabel.AutoSize = true;
            this.hizmetLabel.Font = new System.Drawing.Font("Calibri", 16.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.hizmetLabel.Location = new System.Drawing.Point(16, 21);
            this.hizmetLabel.Name = "hizmetLabel";
            this.hizmetLabel.Size = new System.Drawing.Size(0, 35);
            this.hizmetLabel.TabIndex = 4;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.hizmetLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label hizmetLabel;
        private System.Windows.Forms.ComboBox ürünComboBox;
        private System.Windows.Forms.Button btnRandevu;
    }
}