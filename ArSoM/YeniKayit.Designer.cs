namespace ArSoM
{
    partial class YeniKayit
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
            this.Ekle_BT = new System.Windows.Forms.Button();
            this.Bilgi_RTB = new System.Windows.Forms.RichTextBox();
            this.isim_TB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Durum_TB = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // Ekle_BT

            this.Ekle_BT.BackColor = System.Drawing.Color.Silver;
            this.Ekle_BT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Ekle_BT.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.Ekle_BT.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.Ekle_BT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Ekle_BT.Location = new System.Drawing.Point(274, 12);
            this.Ekle_BT.Name = "Ekle_BT";
            this.Ekle_BT.Size = new System.Drawing.Size(118, 23);
            this.Ekle_BT.TabIndex = 0;
            this.Ekle_BT.Text = "Ekle";
            this.Ekle_BT.UseVisualStyleBackColor = false;
            this.Ekle_BT.Click += new System.EventHandler(this.Ekle_BT_Click);

            // Bilgi_RTB

            this.Bilgi_RTB.Location = new System.Drawing.Point(12, 41);
            this.Bilgi_RTB.Name = "Bilgi_RTB";
            this.Bilgi_RTB.Size = new System.Drawing.Size(380, 243);
            this.Bilgi_RTB.TabIndex = 1;
            this.Bilgi_RTB.Text = "";

            // isim_TB

            this.isim_TB.Location = new System.Drawing.Point(49, 14);
            this.isim_TB.Name = "isim_TB";
            this.isim_TB.Size = new System.Drawing.Size(219, 20);
            this.isim_TB.TabIndex = 2;

            // label1

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "�sim : ";

            // Durum_TB

            this.Durum_TB.Location = new System.Drawing.Point(12, 290);
            this.Durum_TB.Name = "Durum_TB";
            this.Durum_TB.ReadOnly = true;
            this.Durum_TB.Size = new System.Drawing.Size(380, 20);
            this.Durum_TB.TabIndex = 4;

            // YeniKayit

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(405, 317);
            this.Controls.Add(this.Durum_TB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.isim_TB);
            this.Controls.Add(this.Bilgi_RTB);
            this.Controls.Add(this.Ekle_BT);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "YeniKayit";
            this.Text = "ArSoM - YeniKayit";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Ekle_BT;
        private System.Windows.Forms.RichTextBox Bilgi_RTB;
        private System.Windows.Forms.TextBox isim_TB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Durum_TB;
    }
}