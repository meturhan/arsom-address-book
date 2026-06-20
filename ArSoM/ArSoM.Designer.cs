namespace ArSoM
{
    partial class ArSoMet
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
            this.YeniKayit_BT = new System.Windows.Forms.Button();
            this.Guncelle_BT = new System.Windows.Forms.Button();
            this.Bul_BT = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // YeniKayit_BT

            this.YeniKayit_BT.BackColor = System.Drawing.Color.Silver;
            this.YeniKayit_BT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.YeniKayit_BT.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.YeniKayit_BT.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.YeniKayit_BT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.YeniKayit_BT.Location = new System.Drawing.Point(12, 12);
            this.YeniKayit_BT.Name = "YeniKayit_BT";
            this.YeniKayit_BT.Size = new System.Drawing.Size(117, 23);
            this.YeniKayit_BT.TabIndex = 0;
            this.YeniKayit_BT.Text = "Yeni Kay�t";
            this.YeniKayit_BT.UseVisualStyleBackColor = false;
            this.YeniKayit_BT.Click += new System.EventHandler(this.YeniKayit_BT_Click);

            // Guncelle_BT

            this.Guncelle_BT.BackColor = System.Drawing.Color.Silver;
            this.Guncelle_BT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Guncelle_BT.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.Guncelle_BT.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.Guncelle_BT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Guncelle_BT.Location = new System.Drawing.Point(12, 41);
            this.Guncelle_BT.Name = "Guncelle_BT";
            this.Guncelle_BT.Size = new System.Drawing.Size(117, 23);
            this.Guncelle_BT.TabIndex = 1;
            this.Guncelle_BT.Text = "G�ncelle";
            this.Guncelle_BT.UseVisualStyleBackColor = false;
            this.Guncelle_BT.Click += new System.EventHandler(this.Guncelle_BT_Click);

            // Bul_BT

            this.Bul_BT.BackColor = System.Drawing.Color.Silver;
            this.Bul_BT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Bul_BT.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.Bul_BT.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.Bul_BT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Bul_BT.Location = new System.Drawing.Point(12, 70);
            this.Bul_BT.Name = "Bul_BT";
            this.Bul_BT.Size = new System.Drawing.Size(117, 23);
            this.Bul_BT.TabIndex = 2;
            this.Bul_BT.Text = "Bul";
            this.Bul_BT.UseVisualStyleBackColor = false;
            this.Bul_BT.Click += new System.EventHandler(this.Bul_BT_Click);

            // ArSoMet

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(141, 106);
            this.Controls.Add(this.Bul_BT);
            this.Controls.Add(this.Guncelle_BT);
            this.Controls.Add(this.YeniKayit_BT);
            this.Name = "ArSoMet";
            this.Text = "ArSoM";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button YeniKayit_BT;
        private System.Windows.Forms.Button Guncelle_BT;
        private System.Windows.Forms.Button Bul_BT;
    }
}