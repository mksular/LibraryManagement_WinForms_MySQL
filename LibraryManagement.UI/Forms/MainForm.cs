using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagement.BLL.Services;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;

namespace LibraryManagement.UI.Forms
{
    public partial class MainForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuthService _authService;
        private Button? _activeNavButton;
        private string _aktifKullanici;

        public MainForm(IUnitOfWork unitOfWork, string aktifKullanici = "admin")
        {
            _unitOfWork = unitOfWork;
            _authService = new AuthService(unitOfWork);
            _aktifKullanici = aktifKullanici;
            InitializeComponent();
            lblStatusUser.Text = $"Aktif Giriş: {_aktifKullanici}";
            SetActiveNav(btnAnaSayfa);
            LoadDashboardSummary();
        }

        private void LoadDashboardSummary()
        {
            try
            {
                lblKitapSayisi.Text = _unitOfWork.Repository<Kitap>().GetAll().Count.ToString();
                lblUyeSayisi.Text = _unitOfWork.Repository<Kullanici>().GetAll().Count.ToString();
                lblAktifOdunc.Text = _unitOfWork.Repository<OduncIslem>()
                    .Find(o => o.GercekIadeTarihi == null).Count.ToString();
                lblOdenmemisCeza.Text = _unitOfWork.Repository<Ceza>()
                    .Find(c => c.CezaDurumu != "Ödendi" && c.CezaDurumu != "Affedildi").Count.ToString();

                dgvSonOduncler.DataSource = _unitOfWork.Repository<OduncIslem>()
                    .GetAllIncluding(o => o.Kullanici, o => o.Kopya, o => o.Kopya.Kitap)
                    .OrderByDescending(o => o.IslemId)
                    .Take(15)
                    .Select(o => new
                    {
                        o.IslemId,
                        Uye = o.Kullanici != null ? $"{o.Kullanici.Ad} {o.Kullanici.Soyad}" : $"#{o.KullaniciId}",
                        Kitap = o.Kopya?.Kitap?.Baslik ?? "—",
                        Barkod = o.Kopya?.Barkod ?? "—",
                        o.OduncTarihi,
                        o.PlanlananIadeTarihi,
                        o.IslemDurumu
                    })
                    .ToList();

                dgvSonLoglar.DataSource = _unitOfWork.Repository<IslemLog>()
                    .GetAll()
                    .OrderByDescending(l => l.LogId)
                    .Take(15)
                    .Select(l => new
                    {
                        l.LogId,
                        l.IslemTipi,
                        l.IslemDetayi,
                        l.IlgiliTablo,
                        l.IslemTarihi,
                        l.BasariliMi
                    })
                    .ToList();

                lblStatusDb.Text = "MySQL Bağlantısı Aktif (localhost / library_db)";
            }
            catch (Exception ex)
            {
                lblKitapSayisi.Text = "—";
                lblUyeSayisi.Text = "—";
                lblAktifOdunc.Text = "—";
                lblOdenmemisCeza.Text = "—";
                lblStatusDb.Text = $"Bağlantı Hatası: {ex.Message}";
            }
        }

        private void SetActiveNav(Button active)
        {
            var navButtons = new[]
            {
                btnAnaSayfa, btnKitaplar, btnKullanicilar, btnKatalog,
                btnOdunc, btnFinans, btnEtkilesim, btnRaporlar, btnTumTablolar
            };
            foreach (var btn in navButtons)
            {
                btn.BackColor = Color.FromArgb(30, 41, 59);
                btn.ForeColor = Color.FromArgb(226, 232, 240);
            }
            active.BackColor = Color.FromArgb(37, 99, 235);
            active.ForeColor = Color.White;
            _activeNavButton = active;
        }

        private void ShowDashboard()
        {
            SetActiveNav(btnAnaSayfa);
            lblTitle.Text = "library_db — Katmanlı Mimari Kontrol Paneli";
            panelChildHost.Visible = false;
            panelChildHost.Controls.Clear();
            panelDashboard.Visible = true;
            LoadDashboardSummary();
        }

        private void OpenChildForm(Button navBtn, Form child)
        {
            SetActiveNav(navBtn);
            lblTitle.Text = child.Text;
            panelDashboard.Visible = false;
            panelChildHost.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            panelChildHost.Controls.Add(child);
            panelChildHost.Visible = true;
            child.Show();
        }

        private void btnAnaSayfa_Click(object? sender, EventArgs e) => ShowDashboard();
        private void btnKitaplar_Click(object? sender, EventArgs e) => OpenChildForm(btnKitaplar, new KitaplarForm(_unitOfWork));
        private void btnKullanicilar_Click(object? sender, EventArgs e) => OpenChildForm(btnKullanicilar, new KullanicilarForm(_unitOfWork));
        private void btnKatalog_Click(object? sender, EventArgs e) => OpenChildForm(btnKatalog, new KatalogYardimciForm(_unitOfWork));
        private void btnOdunc_Click(object? sender, EventArgs e) => OpenChildForm(btnOdunc, new OduncIslemlerForm(_unitOfWork));
        private void btnFinans_Click(object? sender, EventArgs e) => OpenChildForm(btnFinans, new FinansVeSistemForm(_unitOfWork));
        private void btnEtkilesim_Click(object? sender, EventArgs e) => OpenChildForm(btnEtkilesim, new EtkilesimForm(_unitOfWork));
        private void btnRaporlar_Click(object? sender, EventArgs e) => OpenChildForm(btnRaporlar, new RaporVeLogForm(_unitOfWork));
        private void btnTumTablolar_Click(object? sender, EventArgs e) => OpenChildForm(btnTumTablolar, new TumTablolarCrudForm(_unitOfWork));

        private void btnYenile_Click(object? sender, EventArgs e)
        {
            if (_activeNavButton == btnAnaSayfa) LoadDashboardSummary();
            else ShowDashboard();
        }

        private void btnBaglantiTest_Click(object? sender, EventArgs e)
        {
            try
            {
                var ok = _unitOfWork.Context.Database.CanConnect();
                MessageBox.Show(
                    ok ? "MySQL (localhost / library_db) bağlantısı başarılı." : "MySQL sunucusuna bağlanılamadı.",
                    "Bağlantı Testi",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHesapAyarlari_Click(object? sender, EventArgs e)
        {
            using var frm = new HesapAyarlariForm(_authService);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _aktifKullanici = frm.UpdatedUsername;
                lblStatusUser.Text = $"Aktif Giriş: {_aktifKullanici}";
                if (_activeNavButton == btnAnaSayfa) LoadDashboardSummary();
            }
        }
    }
}
