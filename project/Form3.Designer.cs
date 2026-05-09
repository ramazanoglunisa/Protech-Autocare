namespace project
{
    partial class Form3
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
            this.gunComboBox = new System.Windows.Forms.ComboBox();
            this.ayComboBox = new System.Windows.Forms.ComboBox();
            this.kisiLabel = new System.Windows.Forms.Label();
            this.saatComboBox = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.onaylaButton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gunComboBox
            // 
            this.gunComboBox.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gunComboBox.FormattingEnabled = true;
            this.gunComboBox.Location = new System.Drawing.Point(27, 88);
            this.gunComboBox.Name = "gunComboBox";
            this.gunComboBox.Size = new System.Drawing.Size(155, 36);
            this.gunComboBox.TabIndex = 0;
            // 
            // ayComboBox
            // 
            this.ayComboBox.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ayComboBox.FormattingEnabled = true;
            this.ayComboBox.Location = new System.Drawing.Point(281, 88);
            this.ayComboBox.Name = "ayComboBox";
            this.ayComboBox.Size = new System.Drawing.Size(155, 36);
            this.ayComboBox.TabIndex = 1;
            // 
            // kisiLabel
            // 
            this.kisiLabel.AutoSize = true;
            this.kisiLabel.Font = new System.Drawing.Font("Calibri", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kisiLabel.Location = new System.Drawing.Point(45, 52);
            this.kisiLabel.Name = "kisiLabel";
            this.kisiLabel.Size = new System.Drawing.Size(0, 21);
            this.kisiLabel.TabIndex = 2;
            // 
            // saatComboBox
            // 
            this.saatComboBox.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.saatComboBox.FormattingEnabled = true;
            this.saatComboBox.Location = new System.Drawing.Point(531, 88);
            this.saatComboBox.Name = "saatComboBox";
            this.saatComboBox.Size = new System.Drawing.Size(155, 36);
            this.saatComboBox.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.panel1.Controls.Add(this.onaylaButton);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.gunComboBox);
            this.panel1.Controls.Add(this.saatComboBox);
            this.panel1.Controls.Add(this.ayComboBox);
            this.panel1.Location = new System.Drawing.Point(34, 144);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(736, 270);
            this.panel1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(22, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 28);
            this.label1.TabIndex = 4;
            this.label1.Text = "Gün:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(285, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 28);
            this.label2.TabIndex = 5;
            this.label2.Text = "Ay:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(526, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 28);
            this.label3.TabIndex = 6;
            this.label3.Text = "Saat:";
            // 
            // onaylaButton
            // 
            this.onaylaButton.BackColor = System.Drawing.Color.DarkRed;
            this.onaylaButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.onaylaButton.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.onaylaButton.Location = new System.Drawing.Point(571, 191);
            this.onaylaButton.Name = "onaylaButton";
            this.onaylaButton.Size = new System.Drawing.Size(162, 67);
            this.onaylaButton.TabIndex = 7;
            this.onaylaButton.Text = "Randevu Sorgula";
            this.onaylaButton.UseVisualStyleBackColor = false;
            this.onaylaButton.Click += new System.EventHandler(this.onaylaButton_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.kisiLabel);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox gunComboBox;
        private System.Windows.Forms.ComboBox ayComboBox;
        private System.Windows.Forms.Label kisiLabel;
        private System.Windows.Forms.ComboBox saatComboBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button onaylaButton;
    }
}