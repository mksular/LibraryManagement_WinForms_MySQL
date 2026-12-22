using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagement.BLL.Services;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;
using LibraryManagement.UI.Helpers;

namespace LibraryManagement.UI.Forms
{
    public class KullanicilarForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly KullaniciService _kullaniciService;
        private readonly PersonelService _personelService;

        private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
        private readonly TextBox _txtAra = new() { PlaceholderText = "Ad, soyad, e-posta veya TC ara...", Width = 260 };
        private readonly TextBox _txtId = new() { ReadOnly = true, Width = 70 };
        private readonly TextBox _txtTc = new() { MaxLength = 11, Width = 110 };
        private readonly TextBox _txtAd = new() { Width = 120 };
        private readonly TextBox _txtSoyad = new() { Width = 120 };
        private readonly TextBox _txtEposta = new() { Width = 180 };
        private readonly TextBox _txtTelefon = new() { Width = 110 };
        private readonly TextBox _txtAdres = new() { Width = 180 };
        private readonly TextBox _txtLimit = new() { Text = "5", Width = 65 };
        private readonly TextBox _txtBelgeNo = new() { Width = 110 };
        private readonly TextBox _txtDogum = new() { PlaceholderText = "yyyy-AA-gg", Width = 100 };
        private readonly TextBox _txtUyelikBitis = new() { PlaceholderText = "yyyy-AA-gg", Width = 100 };
        private readonly TextBox _txtCinsiyet = new() { Width = 90 };
        private readonly TextBox _txtEgitim = new() { Width = 120 };
        private readonly TextBox _txtKurum = new() { Width = 150 };
        private readonly TextBox _txtUnvan = new() { Width = 110 };
        private readonly TextBox _txtNotlar = new() { Width = 180 };
        private readonly ComboBox _cmbTip = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
        private readonly ComboBox _cmbDurum = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };

        public KullanicilarForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _kullaniciService = new KullaniciService(unitOfWork);
            _personelService = new PersonelService(unitOfWork);

            Text = "Üye & Personel Yönetimi";
            Padding = new Padding(14, 16, 14, 12);
            BackColor = Color.White;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildKullaniciTab());
            tabs.TabPages.Add(BuildPersonelTab());
            UiTabHelper.ApplyTabSpacing(tabs);
            Controls.Add(tabs);
        }

        private TabPage BuildKullaniciTab()
        {
            var page = new TabPage("Üyeler (21 Kolon)");
            _cmbTip.Items.AddRange(new object[] { "Standart Üye", "Öğrenci", "Akademisyen", "Personel" });
            _cmbTip.SelectedIndex = 0;
            _cmbDurum.Items.AddRange(new object[] { "Aktif", "Askıda", "Pasif" });
            _cmbDurum.SelectedIndex = 0;

            var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            var btnAra = new Button { Text = "Ara", Width = 80 };
            btnAra.Click += (_, _) => _dgv.DataSource = _kullaniciService.Search(_txtAra.Text);
            var btnTumu = new Button { Text = "Tümü", Width = 80 };
            btnTumu.Click += (_, _) => { _txtAra.Clear(); LoadGrid(); };
            topBar.Controls.AddRange(new Control[] { _txtAra, btnAra, btnTumu });

            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 175, AutoScroll = true, Padding = new Padding(0, 8, 0, 8) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("kullanici_id", _txtId), Labeled("tc_kimlik_no", _txtTc), Labeled("ad *", _txtAd),
                Labeled("soyad *", _txtSoyad), Labeled("eposta *", _txtEposta), Labeled("telefon", _txtTelefon),
                Labeled("adres", _txtAdres), Labeled("kullanici_tipi", _cmbTip), Labeled("uyelik_bitis_tarihi", _txtUyelikBitis),
                Labeled("durum", _cmbDurum), Labeled("max_odunc_limit", _txtLimit), Labeled("kayit_belge_no", _txtBelgeNo),
                Labeled("dogum_tarihi", _txtDogum), Labeled("cinsiyet", _txtCinsiyet), Labeled("egitim_durumu", _txtEgitim),
                Labeled("calistigi_kurum", _txtKurum), Labeled("unvan", _txtUnvan), Labeled("notlar", _txtNotlar)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnEkle = new Button { Text = "Ekle", Width = 100, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnGuncelle = new Button { Text = "Güncelle", Width = 100, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 100, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnTemizle = new Button { Text = "Temizle", Width = 100 };

            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += (_, _) => ClearInputs();
            actionBar.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });

            _dgv.CellClick += Dgv_CellClick;
            page.Controls.AddRange(new Control[] { _dgv, actionBar, formPanel, topBar });
            LoadGrid();
            return page;
        }

        private TabPage BuildPersonelTab()
        {
            var page = new TabPage("Personel (Tam CRUD)");
            var dgvP = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            var txtPid = new TextBox { ReadOnly = true, Width = 65 };
            var cmbKullanici = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            var txtNo = new TextBox { Width = 100 };
            var txtDep = new TextBox { Width = 140 };
            var txtPoz = new TextBox { Width = 140 };
            var txtMaas = new TextBox { Width = 75 };
            var txtYetki = new TextBox { Text = "Görevli", Width = 100 };
            var txtDurum = new TextBox { Text = "Aktif", Width = 90 };
            var txtGorev = new TextBox { Width = 180 };

            void ReloadP()
            {
                cmbKullanici.DataSource = _unitOfWork.Repository<Kullanici>().GetAll()
                    .Select(u => new { u.KullaniciId, AdSoyad = $"{u.KullaniciId} - {u.Ad} {u.Soyad}" }).ToList();
                cmbKullanici.DisplayMember = "AdSoyad";
                cmbKullanici.ValueMember = "KullaniciId";

                dgvP.DataSource = _personelService.GetAll().Select(p => new
                {
                    p.PersonelId, p.KullaniciId, p.PersonelNo, p.Departman, p.Pozisyon,
                    p.IseBaslamaTarihi, p.MaasDerecesi, p.AmirId, p.CalismaDurumu, p.YetkiSeviyesi, p.GorevTanimi
                }).ToList();
            }

            dgvP.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvP.Rows[e.RowIndex];
                txtPid.Text = row.Cells["PersonelId"].Value?.ToString() ?? "";
                if (row.Cells["KullaniciId"].Value is int kid) cmbKullanici.SelectedValue = kid;
                txtNo.Text = row.Cells["PersonelNo"].Value?.ToString() ?? "";
                txtDep.Text = row.Cells["Departman"].Value?.ToString() ?? "";
                txtPoz.Text = row.Cells["Pozisyon"].Value?.ToString() ?? "";
                txtMaas.Text = row.Cells["MaasDerecesi"].Value?.ToString() ?? "";
                txtYetki.Text = row.Cells["YetkiSeviyesi"].Value?.ToString() ?? "";
                txtDurum.Text = row.Cells["CalismaDurumu"].Value?.ToString() ?? "";
                txtGorev.Text = row.Cells["GorevTanimi"].Value?.ToString() ?? "";
            };

            var formP = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120, AutoScroll = true };
            formP.Controls.AddRange(new Control[]
            {
                Labeled("personel_id", txtPid), Labeled("kullanici_id", cmbKullanici), Labeled("personel_no *", txtNo),
                Labeled("departman *", txtDep), Labeled("pozisyon *", txtPoz), Labeled("maas_derecesi", txtMaas),
                Labeled("yetki_seviyesi", txtYetki), Labeled("calisma_durumu", txtDurum), Labeled("gorev_tanimi", txtGorev)
            });

            var barP = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnEkle = new Button { Text = "Ekle", Width = 95, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnGuncelle = new Button { Text = "Güncelle", Width = 95, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 95, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnEkle.Click += (_, _) =>
            {
                var res = _personelService.Create(new Personel
                {
                    KullaniciId = cmbKullanici.SelectedValue as int?,
                    PersonelNo = txtNo.Text.Trim(), Departman = txtDep.Text.Trim(), Pozisyon = txtPoz.Text.Trim(),
                    MaasDerecesi = int.TryParse(txtMaas.Text, out var m) ? m : null,
                    YetkiSeviyesi = txtYetki.Text.Trim(), CalismaDurumu = txtDurum.Text.Trim(),
                    GorevTanimi = txtGorev.Text.Trim(), IseBaslamaTarihi = DateTime.Today
                });
                MessageBox.Show(res.Message);
                if (res.Success) ReloadP();
            };

            btnGuncelle.Click += (_, _) =>
            {
                if (!int.TryParse(txtPid.Text, out var id)) return;
                var p = _personelService.GetById(id);
                if (p == null) return;
                p.KullaniciId = cmbKullanici.SelectedValue as int?;
                p.PersonelNo = txtNo.Text.Trim(); p.Departman = txtDep.Text.Trim(); p.Pozisyon = txtPoz.Text.Trim();
                p.MaasDerecesi = int.TryParse(txtMaas.Text, out var m) ? m : null;
                p.YetkiSeviyesi = txtYetki.Text.Trim(); p.CalismaDurumu = txtDurum.Text.Trim();
                p.GorevTanimi = txtGorev.Text.Trim();
                MessageBox.Show(_personelService.Update(p).Message);
                ReloadP();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtPid.Text, out var id)) return;
                if (MessageBox.Show("Personel kaydı silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                MessageBox.Show(_personelService.Delete(id).Message);
                ReloadP();
            };

            barP.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil });
            page.Controls.AddRange(new Control[] { dgvP, barP, formP });
            ReloadP();
            return page;
        }

        private void LoadGrid()
        {
            _dgv.DataSource = _kullaniciService.GetAll()
                .Select(u => new
                {
                    u.KullaniciId, u.TcKimlikNo, u.Ad, u.Soyad, u.Eposta, u.Telefon, u.Adres,
                    u.KullaniciTipi, u.KayitTarihi, u.UyelikBitisTarihi, u.Durum, u.MaxOduncLimit,
                    u.KayitBelgeNo, u.DogumTarihi, u.Cinsiyet, u.EgitimDurumu, u.CalistigiKurum,
                    u.Unvan, u.Notlar, u.OlusturulmaTarihi, u.GuncellenmeTarihi
                })
                .ToList();
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _dgv.Rows[e.RowIndex];
            _txtId.Text = row.Cells["KullaniciId"].Value?.ToString() ?? "";
            _txtTc.Text = row.Cells["TcKimlikNo"].Value?.ToString() ?? "";
            _txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
            _txtSoyad.Text = row.Cells["Soyad"].Value?.ToString() ?? "";
            _txtEposta.Text = row.Cells["Eposta"].Value?.ToString() ?? "";
            _txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
            _txtAdres.Text = row.Cells["Adres"].Value?.ToString() ?? "";
            _txtLimit.Text = row.Cells["MaxOduncLimit"].Value?.ToString() ?? "5";
            _txtBelgeNo.Text = row.Cells["KayitBelgeNo"].Value?.ToString() ?? "";
            _txtDogum.Text = row.Cells["DogumTarihi"].Value is DateTime dt ? dt.ToString("yyyy-MM-dd") : "";
            _txtUyelikBitis.Text = row.Cells["UyelikBitisTarihi"].Value is DateTime ub ? ub.ToString("yyyy-MM-dd") : "";
            _txtCinsiyet.Text = row.Cells["Cinsiyet"].Value?.ToString() ?? "";
            _txtEgitim.Text = row.Cells["EgitimDurumu"].Value?.ToString() ?? "";
            _txtKurum.Text = row.Cells["CalistigiKurum"].Value?.ToString() ?? "";
            _txtUnvan.Text = row.Cells["Unvan"].Value?.ToString() ?? "";
            _txtNotlar.Text = row.Cells["Notlar"].Value?.ToString() ?? "";
            _cmbTip.SelectedItem = row.Cells["KullaniciTipi"].Value?.ToString() ?? "Standart Üye";
            _cmbDurum.SelectedItem = row.Cells["Durum"].Value?.ToString() ?? "Aktif";
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            var uye = new Kullanici
            {
                TcKimlikNo = string.IsNullOrWhiteSpace(_txtTc.Text) ? null : _txtTc.Text.Trim(),
                Ad = _txtAd.Text.Trim(), Soyad = _txtSoyad.Text.Trim(), Eposta = _txtEposta.Text.Trim(),
                Telefon = string.IsNullOrWhiteSpace(_txtTelefon.Text) ? null : _txtTelefon.Text.Trim(),
                Adres = string.IsNullOrWhiteSpace(_txtAdres.Text) ? null : _txtAdres.Text.Trim(),
                KullaniciTipi = _cmbTip.SelectedItem?.ToString(),
                UyelikBitisTarihi = DateTime.TryParse(_txtUyelikBitis.Text, out var ub) ? ub : null,
                Durum = _cmbDurum.SelectedItem?.ToString(),
                MaxOduncLimit = int.TryParse(_txtLimit.Text, out var lim) ? lim : 5,
                KayitBelgeNo = string.IsNullOrWhiteSpace(_txtBelgeNo.Text) ? null : _txtBelgeNo.Text.Trim(),
                DogumTarihi = DateTime.TryParse(_txtDogum.Text, out var dg) ? dg : null,
                Cinsiyet = string.IsNullOrWhiteSpace(_txtCinsiyet.Text) ? null : _txtCinsiyet.Text.Trim(),
                EgitimDurumu = string.IsNullOrWhiteSpace(_txtEgitim.Text) ? null : _txtEgitim.Text.Trim(),
                CalistigiKurum = string.IsNullOrWhiteSpace(_txtKurum.Text) ? null : _txtKurum.Text.Trim(),
                Unvan = string.IsNullOrWhiteSpace(_txtUnvan.Text) ? null : _txtUnvan.Text.Trim(),
                Notlar = string.IsNullOrWhiteSpace(_txtNotlar.Text) ? null : _txtNotlar.Text.Trim(),
                KayitTarihi = DateTime.Today
            };
            var res = _kullaniciService.Create(uye);
            MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
            if (res.Success) { ClearInputs(); LoadGrid(); }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out var id)) return;
            var uye = _kullaniciService.GetById(id);
            if (uye == null) return;

            uye.TcKimlikNo = string.IsNullOrWhiteSpace(_txtTc.Text) ? null : _txtTc.Text.Trim();
            uye.Ad = _txtAd.Text.Trim(); uye.Soyad = _txtSoyad.Text.Trim(); uye.Eposta = _txtEposta.Text.Trim();
            uye.Telefon = string.IsNullOrWhiteSpace(_txtTelefon.Text) ? null : _txtTelefon.Text.Trim();
            uye.Adres = string.IsNullOrWhiteSpace(_txtAdres.Text) ? null : _txtAdres.Text.Trim();
            uye.KullaniciTipi = _cmbTip.SelectedItem?.ToString();
            uye.UyelikBitisTarihi = DateTime.TryParse(_txtUyelikBitis.Text, out var ub) ? ub : null;
            uye.Durum = _cmbDurum.SelectedItem?.ToString();
            uye.MaxOduncLimit = int.TryParse(_txtLimit.Text, out var lim) ? lim : 5;
            uye.KayitBelgeNo = string.IsNullOrWhiteSpace(_txtBelgeNo.Text) ? null : _txtBelgeNo.Text.Trim();
            uye.DogumTarihi = DateTime.TryParse(_txtDogum.Text, out var dg) ? dg : null;
            uye.Cinsiyet = string.IsNullOrWhiteSpace(_txtCinsiyet.Text) ? null : _txtCinsiyet.Text.Trim();
            uye.EgitimDurumu = string.IsNullOrWhiteSpace(_txtEgitim.Text) ? null : _txtEgitim.Text.Trim();
            uye.CalistigiKurum = string.IsNullOrWhiteSpace(_txtKurum.Text) ? null : _txtKurum.Text.Trim();
            uye.Unvan = string.IsNullOrWhiteSpace(_txtUnvan.Text) ? null : _txtUnvan.Text.Trim();
            uye.Notlar = string.IsNullOrWhiteSpace(_txtNotlar.Text) ? null : _txtNotlar.Text.Trim();

            var res = _kullaniciService.Update(uye);
            MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
            if (res.Success) { ClearInputs(); LoadGrid(); }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out var id)) return;
            if (MessageBox.Show("Seçili üyeyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var res = _kullaniciService.Delete(id);
            MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
            if (res.Success) { ClearInputs(); LoadGrid(); }
        }

        private void ClearInputs()
        {
            _txtId.Clear(); _txtTc.Clear(); _txtAd.Clear(); _txtSoyad.Clear();
            _txtEposta.Clear(); _txtTelefon.Clear(); _txtAdres.Clear(); _txtLimit.Text = "5";
            _txtBelgeNo.Clear(); _txtDogum.Clear(); _txtUyelikBitis.Clear(); _txtCinsiyet.Clear();
            _txtEgitim.Clear(); _txtKurum.Clear(); _txtUnvan.Clear(); _txtNotlar.Clear();
        }

        private static Panel Labeled(string label, Control ctrl)
        {
            var p = new Panel { Width = ctrl.Width + 12, Height = 50, Margin = new Padding(0, 0, 8, 4) };
            var lbl = new Label { Text = label, Dock = DockStyle.Top, Height = 18, Font = new Font("Segoe UI", 8F) };
            ctrl.Dock = DockStyle.Bottom;
            p.Controls.AddRange(new Control[] { ctrl, lbl });
            return p;
        }
    }
}
