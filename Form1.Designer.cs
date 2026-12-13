namespace Translator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlUst = new Panel();
            flpHedef = new FlowLayoutPanel();
            cmbHedef = new ComboBox();
            btnDegistir = new Button();
            flpKaynak = new FlowLayoutPanel();
            cmbKaynak = new ComboBox();
            lblLogo = new Label();
            btnCevir = new Button();
            pnlCizgiUst = new Panel();
            tblIcerik = new TableLayoutPanel();
            pnlKaynak = new Panel();
            txtKaynak = new TextBox();
            lblKarakter = new Label();
            pnlDikeyCizgi = new Panel();
            pnlHedef = new Panel();
            txtHedef = new TextBox();
            pnlHedefAlt = new Panel();
            lblHedefBilgi = new Label();
            btnKopyala = new Button();
            pnlGecmis = new Panel();
            lstGecmis = new ListBox();
            pnlGecmisUst = new Panel();
            lblGecmisBaslik = new Label();
            btnGecmisTemizle = new Button();
            pnlCizgiAlt = new Panel();
            pnlAlt = new Panel();
            lblDurum = new Label();
            btnGecmis = new Button();
            lblIpucu = new Label();
            pnlUst.SuspendLayout();
            flpHedef.SuspendLayout();
            flpKaynak.SuspendLayout();
            tblIcerik.SuspendLayout();
            pnlKaynak.SuspendLayout();
            pnlHedef.SuspendLayout();
            pnlHedefAlt.SuspendLayout();
            pnlGecmis.SuspendLayout();
            pnlGecmisUst.SuspendLayout();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.Controls.Add(flpHedef);
            pnlUst.Controls.Add(btnDegistir);
            pnlUst.Controls.Add(flpKaynak);
            pnlUst.Controls.Add(lblLogo);
            pnlUst.Controls.Add(btnCevir);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new Padding(16, 12, 16, 12);
            pnlUst.Size = new Size(1000, 60);
            pnlUst.TabIndex = 0;
            // 
            // flpHedef
            // 
            flpHedef.Controls.Add(cmbHedef);
            flpHedef.Dock = DockStyle.Left;
            flpHedef.Location = new Point(436, 12);
            flpHedef.Name = "flpHedef";
            flpHedef.Size = new Size(300, 36);
            flpHedef.TabIndex = 3;
            flpHedef.WrapContents = false;
            // 
            // cmbHedef
            // 
            cmbHedef.BackColor = Color.FromArgb(42, 45, 52);
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.FlatStyle = FlatStyle.Flat;
            cmbHedef.ForeColor = Color.FromArgb(184, 188, 198);
            cmbHedef.Location = new Point(0, 5);
            cmbHedef.Margin = new Padding(0, 5, 0, 0);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(110, 29);
            cmbHedef.TabIndex = 0;
            // 
            // btnDegistir
            // 
            btnDegistir.Cursor = Cursors.Hand;
            btnDegistir.Dock = DockStyle.Left;
            btnDegistir.FlatAppearance.BorderSize = 0;
            btnDegistir.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 60, 69);
            btnDegistir.FlatStyle = FlatStyle.Flat;
            btnDegistir.Font = new Font("Segoe UI", 13F);
            btnDegistir.ForeColor = Color.FromArgb(184, 188, 198);
            btnDegistir.Location = new Point(392, 12);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(44, 36);
            btnDegistir.TabIndex = 2;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = false;
            // 
            // flpKaynak
            // 
            flpKaynak.Controls.Add(cmbKaynak);
            flpKaynak.Dock = DockStyle.Left;
            flpKaynak.Location = new Point(92, 12);
            flpKaynak.Name = "flpKaynak";
            flpKaynak.Size = new Size(300, 36);
            flpKaynak.TabIndex = 1;
            flpKaynak.WrapContents = false;
            // 
            // cmbKaynak
            // 
            cmbKaynak.BackColor = Color.FromArgb(42, 45, 52);
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FlatStyle = FlatStyle.Flat;
            cmbKaynak.ForeColor = Color.FromArgb(184, 188, 198);
            cmbKaynak.Location = new Point(0, 5);
            cmbKaynak.Margin = new Padding(0, 5, 0, 0);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(110, 29);
            cmbKaynak.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Left;
            lblLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(230, 230, 234);
            lblLogo.Location = new Point(16, 12);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(76, 36);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "çevir.";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCevir
            // 
            btnCevir.BackColor = Color.FromArgb(226, 160, 63);
            btnCevir.Cursor = Cursors.Hand;
            btnCevir.Dock = DockStyle.Right;
            btnCevir.FlatAppearance.BorderSize = 0;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCevir.ForeColor = Color.FromArgb(42, 28, 5);
            btnCevir.Location = new Point(874, 12);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(110, 36);
            btnCevir.TabIndex = 4;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = false;
            // 
            // pnlCizgiUst
            // 
            pnlCizgiUst.BackColor = Color.FromArgb(44, 47, 54);
            pnlCizgiUst.Dock = DockStyle.Top;
            pnlCizgiUst.Location = new Point(0, 60);
            pnlCizgiUst.Name = "pnlCizgiUst";
            pnlCizgiUst.Size = new Size(1000, 1);
            pnlCizgiUst.TabIndex = 1;
            // 
            // tblIcerik
            // 
            tblIcerik.ColumnCount = 3;
            tblIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1F));
            tblIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblIcerik.Controls.Add(pnlKaynak, 0, 0);
            tblIcerik.Controls.Add(pnlDikeyCizgi, 1, 0);
            tblIcerik.Controls.Add(pnlHedef, 2, 0);
            tblIcerik.Dock = DockStyle.Fill;
            tblIcerik.Location = new Point(0, 61);
            tblIcerik.Name = "tblIcerik";
            tblIcerik.RowCount = 1;
            tblIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblIcerik.Size = new Size(1000, 342);
            tblIcerik.TabIndex = 2;
            // 
            // pnlKaynak
            // 
            pnlKaynak.Controls.Add(txtKaynak);
            pnlKaynak.Controls.Add(lblKarakter);
            pnlKaynak.Dock = DockStyle.Fill;
            pnlKaynak.Location = new Point(0, 0);
            pnlKaynak.Margin = new Padding(0);
            pnlKaynak.Name = "pnlKaynak";
            pnlKaynak.Padding = new Padding(20, 18, 20, 10);
            pnlKaynak.Size = new Size(499, 342);
            pnlKaynak.TabIndex = 0;
            // 
            // txtKaynak
            // 
            txtKaynak.AcceptsReturn = true;
            txtKaynak.BackColor = Color.FromArgb(27, 29, 34);
            txtKaynak.BorderStyle = BorderStyle.None;
            txtKaynak.Dock = DockStyle.Fill;
            txtKaynak.Font = new Font("Segoe UI", 15F);
            txtKaynak.ForeColor = Color.FromArgb(230, 230, 234);
            txtKaynak.Location = new Point(20, 18);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.PlaceholderText = "Çevrilecek metni yazın…";
            txtKaynak.Size = new Size(459, 288);
            txtKaynak.TabIndex = 0;
            // 
            // lblKarakter
            // 
            lblKarakter.Dock = DockStyle.Bottom;
            lblKarakter.ForeColor = Color.FromArgb(109, 113, 123);
            lblKarakter.Location = new Point(20, 306);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Size = new Size(459, 26);
            lblKarakter.TabIndex = 1;
            lblKarakter.Text = "0 / 500";
            lblKarakter.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlDikeyCizgi
            // 
            pnlDikeyCizgi.BackColor = Color.FromArgb(44, 47, 54);
            pnlDikeyCizgi.Dock = DockStyle.Fill;
            pnlDikeyCizgi.Location = new Point(499, 0);
            pnlDikeyCizgi.Margin = new Padding(0);
            pnlDikeyCizgi.Name = "pnlDikeyCizgi";
            pnlDikeyCizgi.Size = new Size(1, 342);
            pnlDikeyCizgi.TabIndex = 1;
            // 
            // pnlHedef
            // 
            pnlHedef.Controls.Add(txtHedef);
            pnlHedef.Controls.Add(pnlHedefAlt);
            pnlHedef.Dock = DockStyle.Fill;
            pnlHedef.Location = new Point(500, 0);
            pnlHedef.Margin = new Padding(0);
            pnlHedef.Name = "pnlHedef";
            pnlHedef.Padding = new Padding(20, 18, 20, 10);
            pnlHedef.Size = new Size(500, 342);
            pnlHedef.TabIndex = 2;
            // 
            // txtHedef
            // 
            txtHedef.BackColor = Color.FromArgb(27, 29, 34);
            txtHedef.BorderStyle = BorderStyle.None;
            txtHedef.Dock = DockStyle.Fill;
            txtHedef.Font = new Font("Segoe UI", 15F);
            txtHedef.ForeColor = Color.FromArgb(226, 160, 63);
            txtHedef.Location = new Point(20, 18);
            txtHedef.Multiline = true;
            txtHedef.Name = "txtHedef";
            txtHedef.ReadOnly = true;
            txtHedef.Size = new Size(460, 286);
            txtHedef.TabIndex = 0;
            txtHedef.TabStop = false;
            // 
            // pnlHedefAlt
            // 
            pnlHedefAlt.Controls.Add(lblHedefBilgi);
            pnlHedefAlt.Controls.Add(btnKopyala);
            pnlHedefAlt.Dock = DockStyle.Bottom;
            pnlHedefAlt.Location = new Point(20, 304);
            pnlHedefAlt.Name = "pnlHedefAlt";
            pnlHedefAlt.Size = new Size(460, 28);
            pnlHedefAlt.TabIndex = 1;
            // 
            // lblHedefBilgi
            // 
            lblHedefBilgi.Dock = DockStyle.Fill;
            lblHedefBilgi.ForeColor = Color.FromArgb(109, 113, 123);
            lblHedefBilgi.Location = new Point(0, 0);
            lblHedefBilgi.Name = "lblHedefBilgi";
            lblHedefBilgi.Size = new Size(374, 28);
            lblHedefBilgi.TabIndex = 0;
            lblHedefBilgi.TextAlign = ContentAlignment.BottomLeft;
            // 
            // btnKopyala
            // 
            btnKopyala.Cursor = Cursors.Hand;
            btnKopyala.Dock = DockStyle.Right;
            btnKopyala.FlatAppearance.BorderSize = 0;
            btnKopyala.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 45, 52);
            btnKopyala.FlatStyle = FlatStyle.Flat;
            btnKopyala.ForeColor = Color.FromArgb(184, 188, 198);
            btnKopyala.Location = new Point(374, 0);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(86, 28);
            btnKopyala.TabIndex = 1;
            btnKopyala.Text = "Kopyala";
            btnKopyala.UseVisualStyleBackColor = false;
            // 
            // pnlGecmis
            // 
            pnlGecmis.Controls.Add(lstGecmis);
            pnlGecmis.Controls.Add(pnlGecmisUst);
            pnlGecmis.Dock = DockStyle.Bottom;
            pnlGecmis.Location = new Point(0, 403);
            pnlGecmis.Name = "pnlGecmis";
            pnlGecmis.Padding = new Padding(16, 4, 16, 8);
            pnlGecmis.Size = new Size(1000, 180);
            pnlGecmis.TabIndex = 3;
            pnlGecmis.Visible = false;
            // 
            // lstGecmis
            // 
            lstGecmis.BackColor = Color.FromArgb(27, 29, 34);
            lstGecmis.BorderStyle = BorderStyle.None;
            lstGecmis.Cursor = Cursors.Hand;
            lstGecmis.Dock = DockStyle.Fill;
            lstGecmis.ForeColor = Color.FromArgb(184, 188, 198);
            lstGecmis.IntegralHeight = false;
            lstGecmis.Location = new Point(16, 36);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(968, 136);
            lstGecmis.TabIndex = 1;
            // 
            // pnlGecmisUst
            // 
            pnlGecmisUst.Controls.Add(lblGecmisBaslik);
            pnlGecmisUst.Controls.Add(btnGecmisTemizle);
            pnlGecmisUst.Dock = DockStyle.Top;
            pnlGecmisUst.Location = new Point(16, 4);
            pnlGecmisUst.Name = "pnlGecmisUst";
            pnlGecmisUst.Size = new Size(968, 32);
            pnlGecmisUst.TabIndex = 0;
            // 
            // lblGecmisBaslik
            // 
            lblGecmisBaslik.Dock = DockStyle.Fill;
            lblGecmisBaslik.ForeColor = Color.FromArgb(109, 113, 123);
            lblGecmisBaslik.Location = new Point(0, 0);
            lblGecmisBaslik.Name = "lblGecmisBaslik";
            lblGecmisBaslik.Size = new Size(838, 32);
            lblGecmisBaslik.TabIndex = 0;
            lblGecmisBaslik.Text = "Geçmiş";
            lblGecmisBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnGecmisTemizle
            // 
            btnGecmisTemizle.Cursor = Cursors.Hand;
            btnGecmisTemizle.Dock = DockStyle.Right;
            btnGecmisTemizle.FlatAppearance.BorderSize = 0;
            btnGecmisTemizle.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 45, 52);
            btnGecmisTemizle.FlatStyle = FlatStyle.Flat;
            btnGecmisTemizle.ForeColor = Color.FromArgb(184, 188, 198);
            btnGecmisTemizle.Location = new Point(838, 0);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(130, 32);
            btnGecmisTemizle.TabIndex = 1;
            btnGecmisTemizle.Text = "Geçmişi temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = false;
            // 
            // pnlCizgiAlt
            // 
            pnlCizgiAlt.BackColor = Color.FromArgb(44, 47, 54);
            pnlCizgiAlt.Dock = DockStyle.Bottom;
            pnlCizgiAlt.Location = new Point(0, 583);
            pnlCizgiAlt.Name = "pnlCizgiAlt";
            pnlCizgiAlt.Size = new Size(1000, 1);
            pnlCizgiAlt.TabIndex = 4;
            // 
            // pnlAlt
            // 
            pnlAlt.Controls.Add(lblDurum);
            pnlAlt.Controls.Add(btnGecmis);
            pnlAlt.Controls.Add(lblIpucu);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 584);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Padding = new Padding(16, 0, 16, 0);
            pnlAlt.Size = new Size(1000, 36);
            pnlAlt.TabIndex = 5;
            // 
            // lblDurum
            // 
            lblDurum.Dock = DockStyle.Fill;
            lblDurum.ForeColor = Color.FromArgb(109, 113, 123);
            lblDurum.Location = new Point(196, 0);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(648, 36);
            lblDurum.TabIndex = 1;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGecmis
            // 
            btnGecmis.Cursor = Cursors.Hand;
            btnGecmis.Dock = DockStyle.Right;
            btnGecmis.FlatAppearance.BorderSize = 0;
            btnGecmis.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 45, 52);
            btnGecmis.FlatStyle = FlatStyle.Flat;
            btnGecmis.ForeColor = Color.FromArgb(184, 188, 198);
            btnGecmis.Location = new Point(844, 0);
            btnGecmis.Name = "btnGecmis";
            btnGecmis.Size = new Size(140, 36);
            btnGecmis.TabIndex = 2;
            btnGecmis.Text = "Geçmiş (0) ▾";
            btnGecmis.TextAlign = ContentAlignment.MiddleRight;
            btnGecmis.UseVisualStyleBackColor = false;
            // 
            // lblIpucu
            // 
            lblIpucu.Dock = DockStyle.Left;
            lblIpucu.ForeColor = Color.FromArgb(109, 113, 123);
            lblIpucu.Location = new Point(16, 0);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new Size(180, 36);
            lblIpucu.TabIndex = 0;
            lblIpucu.Text = "Ctrl+Enter ile çevir";
            lblIpucu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(27, 29, 34);
            ClientSize = new Size(1000, 620);
            Controls.Add(tblIcerik);
            Controls.Add(pnlGecmis);
            Controls.Add(pnlCizgiAlt);
            Controls.Add(pnlAlt);
            Controls.Add(pnlCizgiUst);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(230, 230, 234);
            KeyPreview = true;
            MinimumSize = new Size(900, 480);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "çevir.";
            pnlUst.ResumeLayout(false);
            flpHedef.ResumeLayout(false);
            flpKaynak.ResumeLayout(false);
            tblIcerik.ResumeLayout(false);
            pnlKaynak.ResumeLayout(false);
            pnlKaynak.PerformLayout();
            pnlHedef.ResumeLayout(false);
            pnlHedef.PerformLayout();
            pnlHedefAlt.ResumeLayout(false);
            pnlGecmis.ResumeLayout(false);
            pnlGecmisUst.ResumeLayout(false);
            pnlAlt.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private FlowLayoutPanel flpHedef;
        private ComboBox cmbHedef;
        private Button btnDegistir;
        private FlowLayoutPanel flpKaynak;
        private ComboBox cmbKaynak;
        private Label lblLogo;
        private Button btnCevir;
        private Panel pnlCizgiUst;
        private TableLayoutPanel tblIcerik;
        private Panel pnlKaynak;
        private TextBox txtKaynak;
        private Label lblKarakter;
        private Panel pnlDikeyCizgi;
        private Panel pnlHedef;
        private TextBox txtHedef;
        private Panel pnlHedefAlt;
        private Label lblHedefBilgi;
        private Button btnKopyala;
        private Panel pnlGecmis;
        private ListBox lstGecmis;
        private Panel pnlGecmisUst;
        private Label lblGecmisBaslik;
        private Button btnGecmisTemizle;
        private Panel pnlCizgiAlt;
        private Panel pnlAlt;
        private Label lblDurum;
        private Button btnGecmis;
        private Label lblIpucu;
    }
}
