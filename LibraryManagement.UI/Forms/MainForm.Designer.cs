#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.UI.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel panelSidebar = null!;
        private Panel panelHeader = null!;
        private Panel panelMainHost = null!;
        private Panel panelDashboard = null!;
        private Panel panelChildHost = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblStatusDb = null!;
        private ToolStripStatusLabel lblStatusUser = null!;

        private Button btnAnaSayfa = null!;
        private Button btnKitaplar = null!;
        private Button btnKullanicilar = null!;
        private Button btnKatalog = null!;
        private Button btnOdunc = null!;
        private Button btnFinans = null!;
        private Button btnEtkilesim = null!;
        private Button btnRaporlar = null!;
        private Button btnTumTablolar = null!;
        private Button btnYenile = null!;
        private Button btnBaglantiTest = null!;
        private Button btnHesapAyarlari = null!;

        private Label lblTitle = null!;
        private Label lblKitapSayisi = null!;
        private Label lblUyeSayisi = null!;
        private Label lblAktifOdunc = null!;
        private Label lblOdenmemisCeza = null!;
        private DataGridView dgvSonOduncler = null!;
        private DataGridView dgvSonLoglar = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Kütüphane Yönetim Sistemi — Visual Studio WinForms & MySQL (library_db)";
            Size = new Size(1380, 860);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 250, 252);

            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(12)
            };

            var lblBrand = new Label
            {
                Text = "KÜTÜPHANE\nYÖNETİM SİSTEMİ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 68,
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnAnaSayfa = CreateNavButton("Ana Sayfa (Özet)", btnAnaSayfa_Click);
            btnKitaplar = CreateNavButton("Kitap & Katalog Detay", btnKitaplar_Click);
            btnKullanicilar = CreateNavButton("Üye & Personel", btnKullanicilar_Click);
            btnKatalog = CreateNavButton("Yazar / Yayınevi / Raf", btnKatalog_Click);
            btnOdunc = CreateNavButton("Ödünç / İade / Yenileme", btnOdunc_Click);
            btnFinans = CreateNavButton("Ceza / Ödeme / Rezervasyon", btnFinans_Click);
            btnEtkilesim = CreateNavButton("İnceleme / Liste / Bildirim", btnEtkilesim_Click);
            btnRaporlar = CreateNavButton("Raporlar / Log / Ayarlar", btnRaporlar_Click);
            btnTumTablolar = CreateNavButton("Tüm 31 Tablo (Birebir)", btnTumTablolar_Click);

            panelSidebar.Controls.AddRange(new Control[]
            {
                btnTumTablolar, btnRaporlar, btnEtkilesim, btnFinans, btnOdunc,
                btnKatalog, btnKullanicilar, btnKitaplar, btnAnaSayfa, lblBrand
            });

            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 12)
            };

            lblTitle = new Label
            {
                Text = "library_db — Katmanlı Mimari Kontrol Paneli",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Left,
                AutoSize = true
            };

            var headerActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 410,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };

            btnYenile = new Button
            {
                Text = "Özeti Yenile",
                Width = 115,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White
            };
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += btnYenile_Click;

            btnBaglantiTest = new Button
            {
                Text = "MySQL Test Et",
                Width = 115,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(0, 0, 8, 0)
            };
            btnBaglantiTest.Click += btnBaglantiTest_Click;

            btnHesapAyarlari = new Button
            {
                Text = "Hesap / Şifre",
                Width = 115,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(0, 0, 8, 0)
            };
            btnHesapAyarlari.Click += btnHesapAyarlari_Click;

            headerActions.Controls.AddRange(new Control[] { btnYenile, btnBaglantiTest, btnHesapAyarlari });
            panelHeader.Controls.AddRange(new Control[] { lblTitle, headerActions });

            panelMainHost = new Panel { Dock = DockStyle.Fill };

            panelDashboard = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                AutoScroll = true
            };

            var flowStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 116,
                WrapContents = false
            };

            lblKitapSayisi = new Label { Text = "0", Font = new Font("Segoe UI", 21F, FontStyle.Bold), AutoSize = true };
            lblUyeSayisi = new Label { Text = "0", Font = new Font("Segoe UI", 21F, FontStyle.Bold), AutoSize = true };
            lblAktifOdunc = new Label { Text = "0", Font = new Font("Segoe UI", 21F, FontStyle.Bold), AutoSize = true };
            lblOdenmemisCeza = new Label { Text = "0", Font = new Font("Segoe UI", 21F, FontStyle.Bold), AutoSize = true };

            flowStats.Controls.Add(CreateStatCard("Katalogdaki Kitap", lblKitapSayisi));
            flowStats.Controls.Add(CreateStatCard("Kayıtlı Üye", lblUyeSayisi));
            flowStats.Controls.Add(CreateStatCard("Aktif Ödünç İşlemi", lblAktifOdunc));
            flowStats.Controls.Add(CreateStatCard("Ödenmemiş Ceza", lblOdenmemisCeza));

            var splitOverview = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 12, 0, 0)
            };
            splitOverview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            splitOverview.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            splitOverview.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            dgvSonOduncler = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = Color.White
            };
            dgvSonLoglar = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = Color.White
            };

            var pnlOduncOverview = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 8) };
            var lblOduncBaslik = new Label { Text = "Son Ödünç İşlemleri", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            pnlOduncOverview.Controls.AddRange(new Control[] { dgvSonOduncler, lblOduncBaslik });

            var pnlLogOverview = new Panel { Dock = DockStyle.Fill };
            var lblLogBaslik = new Label { Text = "Son Sistem İşlem Logları", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            pnlLogOverview.Controls.AddRange(new Control[] { dgvSonLoglar, lblLogBaslik });

            splitOverview.Controls.Add(pnlOduncOverview, 0, 0);
            splitOverview.Controls.Add(pnlLogOverview, 0, 1);

            panelDashboard.Controls.AddRange(new Control[] { splitOverview, flowStats });

            panelChildHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 14, 12, 8),
                BackColor = Color.FromArgb(248, 250, 252),
                Visible = false
            };

            panelMainHost.Controls.AddRange(new Control[] { panelChildHost, panelDashboard });

            statusStrip = new StatusStrip();
            lblStatusDb = new ToolStripStatusLabel("Sunucu: localhost | Veritabanı: library_db | Kullanıcı: root") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            lblStatusUser = new ToolStripStatusLabel("Aktif Giriş: admin");
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusDb, lblStatusUser });

            Controls.AddRange(new Control[] { panelMainHost, panelHeader, panelSidebar, statusStrip });
        }

        private Button CreateNavButton(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(226, 232, 240),
                BackColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Margin = new Padding(0, 0, 0, 5),
                Font = new Font("Segoe UI", 9F)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private Panel CreateStatCard(string caption, Label valueLabel)
        {
            var card = new Panel
            {
                Width = 240,
                Height = 96,
                BackColor = Color.White,
                Padding = new Padding(14),
                Margin = new Padding(0, 0, 14, 0),
                BorderStyle = BorderStyle.FixedSingle
            };
            var lblCaption = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 24
            };
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.ForeColor = Color.FromArgb(15, 23, 42);
            card.Controls.AddRange(new Control[] { valueLabel, lblCaption });
            return card;
        }
    }
}
