namespace ArSoM
{
    partial class Guncelle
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
            this.Arama = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ARA_BT = new System.Windows.Forms.Button();
            this.ARA_TB = new System.Windows.Forms.TextBox();
            this.Bulunan_CB = new System.Windows.Forms.ComboBox();
            this.Guncelle_BT = new System.Windows.Forms.Button();
            this.bilgi_RTB = new System.Windows.Forms.RichTextBox();
            this.isim_TB = new System.Windows.Forms.TextBox();
            this.Durum_TB = new System.Windows.Forms.TextBox();
            this.Arama.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();

            // Arama

            this.Arama.Controls.Add(this.ARA_TB);
            this.Arama.Controls.Add(this.ARA_BT);
            this.Arama.Location = new System.Drawing.Point(12, 12);
            this.Arama.Name = "Arama";
            this.Arama.Size = new System.Drawing.Size(337, 49);
            this.Arama.TabIndex = 0;
            this.Arama.TabStop = false;
            this.Arama.Text = "Arama";

            // groupBox2

            this.groupBox2.Controls.Add(this.Durum_TB);
            this.groupBox2.Controls.Add(this.isim_TB);
            this.groupBox2.Controls.Add(this.bilgi_RTB);
            this.groupBox2.Controls.Add(this.Guncelle_BT);
            this.groupBox2.Location = new System.Drawing.Point(12, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(504, 323);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "G�ncelle";

            // ARA_BT

            this.ARA_BT.BackColor = System.Drawing.Color.Silver;
            this.ARA_BT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ARA_BT.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.ARA_BT.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ARA_BT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ARA_BT.Location = new System.Drawing.Point(200, 17);
            this.ARA_BT.Name = "ARA_BT";
            this.ARA_BT.Size = new System.Drawing.Size(117, 23);
            this.ARA_BT.TabIndex = 0;
            this.ARA_BT.Text = "ARA";
            this.ARA_BT.UseVisualStyleBackColor = false;
            this.ARA_BT.Click += new System.EventHandler(this.ARA_BT_Click);

            // ARA_TB

            this.ARA_TB.Location = new System.Drawing.Point(6, 19);
            this.ARA_TB.Name = "ARA_TB";
            this.ARA_TB.Size = new System.Drawing.Size(188, 20);
            this.ARA_TB.TabIndex = 1;

            // Bulunan_CB

            this.Bulunan_CB.FormattingEnabled = true;
            this.Bulunan_CB.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Bulunan_CB.Location = new System.Drawing.Point(355, 31);
            this.Bulunan_CB.Name = "Bulunan_CB";
            this.Bulunan_CB.Size = new System.Drawing.Size(161, 21);
            this.Bulunan_CB.TabIndex = 1;
            this.Bulunan_CB.Text = "Bulunan Kay�tlar";
            this.Bulunan_CB.SelectedIndexChanged += new System.EventHandler(this.Bulunan_CB_SelectedIndexChanged);

            // Guncelle_BT

            this.Guncelle_BT.BackColor = System.Drawing.Color.Silver;
            this.Guncelle_BT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Guncelle_BT.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.Guncelle_BT.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.Guncelle_BT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Guncelle_BT.Location = new System.Drawing.Point(381, 22);
            this.Guncelle_BT.Name = "Guncelle_BT";
            this.Guncelle_BT.Size = new System.Drawing.Size(117, 23);
            this.Guncelle_BT.TabIndex = 0;
            this.Guncelle_BT.Text = "G�ncelle";
            this.Guncelle_BT.UseVisualStyleBackColor = false;
            this.Guncelle_BT.Click += new System.EventHandler(this.Guncelle_BT_Click);

            // bilgi_RTB

            this.bilgi_RTB.Location = new System.Drawing.Point(6, 48);
            this.bilgi_RTB.Name = "bilgi_RTB";
            this.bilgi_RTB.Size = new System.Drawing.Size(492, 243);
            this.bilgi_RTB.TabIndex = 1;
            this.bilgi_RTB.Text = "";

            // isim_TB

            this.isim_TB.Location = new System.Drawing.Point(6, 24);
            this.isim_TB.Name = "isim_TB";
            this.isim_TB.ReadOnly = true;
            this.isim_TB.Size = new System.Drawing.Size(369, 20);
            this.isim_TB.TabIndex = 2;

            // Durum_TB

            this.Durum_TB.Location = new System.Drawing.Point(6, 297);
            this.Durum_TB.Name = "Durum_TB";
            this.Durum_TB.ReadOnly = true;
            this.Durum_TB.Size = new System.Drawing.Size(492, 20);
            this.Durum_TB.TabIndex = 3;

            // Guncelle

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 402);
            this.Controls.Add(this.Bulunan_CB);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.Arama);
            this.Name = "Guncelle";
            this.Text = "ArSoM - Guncelle";
            this.Arama.ResumeLayout(false);
            this.Arama.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Arama;
        private System.Windows.Forms.TextBox ARA_TB;
        private System.Windows.Forms.Button ARA_BT;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox Bulunan_CB;
        private System.Windows.Forms.TextBox Durum_TB;
        private System.Windows.Forms.TextBox isim_TB;
        private System.Windows.Forms.RichTextBox bilgi_RTB;
        private System.Windows.Forms.Button Guncelle_BT;
    }
}