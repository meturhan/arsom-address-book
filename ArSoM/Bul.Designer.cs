namespace ArSoM
{
    partial class Bul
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
            this.Bulunan_CB = new System.Windows.Forms.ComboBox();
            this.Arama = new System.Windows.Forms.GroupBox();
            this.ARA_TB = new System.Windows.Forms.TextBox();
            this.ARA_BT = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Durum_TB = new System.Windows.Forms.TextBox();
            this.isim_TB = new System.Windows.Forms.TextBox();
            this.bilgi_RTB = new System.Windows.Forms.RichTextBox();
            this.Arama.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();

            // Bulunan_CB

            this.Bulunan_CB.FormattingEnabled = true;
            this.Bulunan_CB.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Bulunan_CB.Location = new System.Drawing.Point(355, 31);
            this.Bulunan_CB.Name = "Bulunan_CB";
            this.Bulunan_CB.Size = new System.Drawing.Size(161, 21);
            this.Bulunan_CB.TabIndex = 3;
            this.Bulunan_CB.Text = "Bulunan Kay�tlar";
            this.Bulunan_CB.SelectedIndexChanged += new System.EventHandler(this.Bulunan_CB_SelectedIndexChanged);

            // Arama

            this.Arama.Controls.Add(this.ARA_TB);
            this.Arama.Controls.Add(this.ARA_BT);
            this.Arama.Location = new System.Drawing.Point(12, 12);
            this.Arama.Name = "Arama";
            this.Arama.Size = new System.Drawing.Size(337, 49);
            this.Arama.TabIndex = 2;
            this.Arama.TabStop = false;
            this.Arama.Text = "Arama";

            // ARA_TB

            this.ARA_TB.Location = new System.Drawing.Point(6, 19);
            this.ARA_TB.Name = "ARA_TB";
            this.ARA_TB.Size = new System.Drawing.Size(188, 20);
            this.ARA_TB.TabIndex = 1;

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

            // groupBox2

            this.groupBox2.Controls.Add(this.Durum_TB);
            this.groupBox2.Controls.Add(this.isim_TB);
            this.groupBox2.Controls.Add(this.bilgi_RTB);
            this.groupBox2.Location = new System.Drawing.Point(12, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(504, 323);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Bulunan";

            // Durum_TB

            this.Durum_TB.Location = new System.Drawing.Point(6, 297);
            this.Durum_TB.Name = "Durum_TB";
            this.Durum_TB.ReadOnly = true;
            this.Durum_TB.Size = new System.Drawing.Size(492, 20);
            this.Durum_TB.TabIndex = 3;

            // isim_TB

            this.isim_TB.Location = new System.Drawing.Point(6, 24);
            this.isim_TB.Name = "isim_TB";
            this.isim_TB.ReadOnly = true;
            this.isim_TB.Size = new System.Drawing.Size(492, 20);
            this.isim_TB.TabIndex = 2;

            // bilgi_RTB

            this.bilgi_RTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.bilgi_RTB.Location = new System.Drawing.Point(6, 48);
            this.bilgi_RTB.Name = "bilgi_RTB";
            this.bilgi_RTB.ReadOnly = true;
            this.bilgi_RTB.Size = new System.Drawing.Size(492, 243);
            this.bilgi_RTB.TabIndex = 1;
            this.bilgi_RTB.Text = "";

            // Bul

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(525, 400);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.Bulunan_CB);
            this.Controls.Add(this.Arama);
            this.Name = "Bul";
            this.Text = "ArSoM - Bul";
            this.Arama.ResumeLayout(false);
            this.Arama.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox Bulunan_CB;
        private System.Windows.Forms.GroupBox Arama;
        private System.Windows.Forms.TextBox ARA_TB;
        private System.Windows.Forms.Button ARA_BT;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox Durum_TB;
        private System.Windows.Forms.TextBox isim_TB;
        private System.Windows.Forms.RichTextBox bilgi_RTB;
    }
}