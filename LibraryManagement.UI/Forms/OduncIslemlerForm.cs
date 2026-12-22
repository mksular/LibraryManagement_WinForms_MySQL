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
    public class OduncIslemlerForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly OduncIslemService _oduncService;
        private readonly GenericService<Yenileme> _yenilemeService;

        private readonly DataGridView _dgvOdunc = new() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
        private readonly DataGridView _dgvYenileme = new() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };

        private readonly TextBox _txtAra = new() { PlaceholderText = "Üye adı, kitap başlığı veya barkod ara...", Width = 250 };
        private readonly ComboBox _cmbDurumFiltre = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly ComboBox _cmbUye = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private readonly ComboBox _cmbKopya = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        private readonly ComboBox _cmbPersonel = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
        private readonly NumericUpDown _numGun = new() { Minimum = 1, Maximum = 90, Value = 14, Width = 70 };
        private readonly TextBox _txtOduncNot = new() { Width = 180 };
        private readonly TextBox _txtIadeNot = new() { Width = 180 };
        private readonly CheckBox _chkOtomatikYenile = new() { Text = "Oto. Yenileme", Width = 115 };
        private int _seciliIslemId;

        public OduncIslemlerForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _oduncService = new OduncIslemService(unitOfWork);
            _yenilemeService = new GenericService<Yenileme>(unitOfWork);

            Text = "Ödünç Verme, İade ve Yenileme Geçmişi";
            Padding = new Padding(14, 16, 14, 12);
            BackColor = Color.White;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildOduncTab());
            tabs.TabPages.Add(BuildYenilemeTab());
            UiTabHelper.ApplyTabSpacing(tabs);
            Controls.Add(tabs);

            LoadLookups();
            LoadOduncGrid();
            LoadYenilemeGrid();
        }

        private TabPage BuildOduncTab()
        {
            var page = new TabPage("Ödünç & İade İşlemleri");

            _cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Ödünçte", "İade Edildi", "Gecikmeli İade" });
            _cmbDurumFiltre.SelectedIndex = 0;

            var filterBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            var btnFiltrele = new Button { Text = "Filtrele / Ara", Width = 110 };
            btnFiltrele.Click += (_, _) => LoadOduncGrid();
            var btnTemizleFiltre = new Button { Text = "Tümü", Width = 75 };
            btnTemizleFiltre.Click += (_, _) => { _txtAra.Clear(); _cmbDurumFiltre.SelectedIndex = 0; LoadOduncGrid(); };
            filterBar.Controls.AddRange(new Control[] { _txtAra, _cmbDurumFiltre, btnFiltrele, btnTemizleFiltre });

            var topForm = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 110, AutoScroll = true, Padding = new Padding(0, 4, 0, 4) };
            topForm.Controls.AddRange(new Control[]
            {
                Labeled("Üye *", _cmbUye),
                Labeled("Kopya *", _cmbKopya),
                Labeled("Görevli Personel *", _cmbPersonel),
                Labeled("Gün", _numGun),
                Labeled("odunc_notlari", _txtOduncNot),
                Labeled("iade_notlari", _txtIadeNot),
                Labeled("otomatik_yenileme", _chkOtomatikYenile)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnOduncVer = new Button { Text = "Ödünç Ver", Width = 105, Height = 32, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnIadeAl = new Button { Text = "Seçiliyi İade Al", Width = 130, Height = 32, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnUzat = new Button { Text = "+7 Gün Uzat", Width = 110, Height = 32, BackColor = Color.FromArgb(217, 119, 6), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "İşlemi Sil", Width = 95, Height = 32, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnOduncVer.Click += BtnOduncVer_Click;
            btnIadeAl.Click += BtnIadeAl_Click;
            btnUzat.Click += BtnUzat_Click;
            btnSil.Click += BtnSil_Click;
            actionBar.Controls.AddRange(new Control[] { btnOduncVer, btnIadeAl, btnUzat, btnSil });

            _dgvOdunc.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = _dgvOdunc.Rows[e.RowIndex];
                if (int.TryParse(row.Cells["IslemId"].Value?.ToString(), out var id))
                    _seciliIslemId = id;
                _txtOduncNot.Text = row.Cells["OduncNotlari"].Value?.ToString() ?? "";
                _txtIadeNot.Text = row.Cells["IadeNotlari"].Value?.ToString() ?? "";
                _chkOtomatikYenile.Checked = row.Cells["OtomatikYenileme"].Value is bool b && b;
            };

            page.Controls.AddRange(new Control[] { _dgvOdunc, actionBar, topForm, filterBar });
            return page;
        }

        private TabPage BuildYenilemeTab()
        {
            var page = new TabPage("Yenileme Geçmişi (Yenileme)");
            var cmbIslem = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
            var cmbPersonel = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
            var txtSebep = new TextBox { Text = "Kullanıcı Talebi", Width = 160 };
            var numEkGun = new NumericUpDown { Minimum = 1, Maximum = 60, Value = 7, Width = 70 };
            var btnEkle = new Button { Text = "Süre Uzat (Yenile)", Width = 140, Height = 30, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Seçili Kaydı Sil", Width = 120, Height = 30, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            void ReloadCombos()
            {
                cmbIslem.DataSource = _oduncService.Find(o => o.GercekIadeTarihi == null)
                    .Select(o => new { o.IslemId, Etiket = $"İşlem #{o.IslemId} (Üye #{o.KullaniciId} - Kopya #{o.KopyaId})" }).ToList();
                cmbIslem.DisplayMember = "Etiket";
                cmbIslem.ValueMember = "IslemId";

                cmbPersonel.DataSource = _unitOfWork.Repository<Personel>().GetAll()
                    .Select(p => new { p.PersonelId, Etiket = $"{p.PersonelNo} - {p.Pozisyon}" }).ToList();
                cmbPersonel.DisplayMember = "Etiket";
                cmbPersonel.ValueMember = "PersonelId";
            }

            btnEkle.Click += (_, _) =>
            {
                if (cmbIslem.SelectedValue is not int islemId) { MessageBox.Show("Aktif bir ödünç işlemi seçin."); return; }
                var pid = cmbPersonel.SelectedValue as int?;
                var res = _oduncService.SureUzat(islemId, (int)numEkGun.Value, pid, txtSebep.Text.Trim());
                MessageBox.Show(res.Message);
                if (res.Success) { LoadOduncGrid(); LoadYenilemeGrid(); ReloadCombos(); }
            };

            btnSil.Click += (_, _) =>
            {
                if (_dgvYenileme.CurrentRow == null || !int.TryParse(_dgvYenileme.CurrentRow.Cells["YenilemeId"].Value?.ToString(), out var yid)) return;
                if (MessageBox.Show("Seçili yenileme kaydı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_yenilemeService.Delete(yid).Message);
                LoadYenilemeGrid();
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, AutoScroll = true };
            bar.Controls.AddRange(new Control[]
            {
                Labeled("Aktif Ödünç İşlemi", cmbIslem),
                Labeled("Personel", cmbPersonel),
                Labeled("Ek Gün", numEkGun),
                Labeled("yenileme_sebebi", txtSebep),
                btnEkle,
                btnSil
            });

            page.Controls.AddRange(new Control[] { _dgvYenileme, bar });
            ReloadCombos();
            return page;
        }

        private void LoadLookups()
        {
            _cmbUye.DataSource = _unitOfWork.Repository<Kullanici>().GetAll()
                .Select(u => new { u.KullaniciId, AdSoyad = $"{u.KullaniciId} - {u.Ad} {u.Soyad}" }).ToList();
            _cmbUye.DisplayMember = "AdSoyad";
            _cmbUye.ValueMember = "KullaniciId";

            var kitapMap = _unitOfWork.Repository<Kitap>().GetAll().ToDictionary(k => k.KitapId, k => k.Baslik);
            _cmbKopya.DataSource = _unitOfWork.Repository<KitapKopyasi>().GetAll()
                .Select(k => new
                {
                    k.KopyaId,
                    Etiket = $"{k.Barkod} - {(kitapMap.TryGetValue(k.KitapId, out var ad) ? ad : $"Kitap #{k.KitapId}")} ({k.KopyaDurumu})"
                }).ToList();
            _cmbKopya.DisplayMember = "Etiket";
            _cmbKopya.ValueMember = "KopyaId";

            _cmbPersonel.DataSource = _unitOfWork.Repository<Personel>().GetAll()
                .Select(p => new { p.PersonelId, Etiket = $"{p.PersonelNo} - {p.Pozisyon}" }).ToList();
            _cmbPersonel.DisplayMember = "Etiket";
            _cmbPersonel.ValueMember = "PersonelId";
        }

        private void LoadOduncGrid()
        {
            var filtre = _cmbDurumFiltre.SelectedItem?.ToString() ?? "Tümü";
            var arama = _txtAra.Text.Trim().ToLowerInvariant();

            var kayitlar = _unitOfWork.Repository<OduncIslem>()
                .GetAllIncluding(o => o.Kullanici, o => o.Kopya, o => o.Kopya.Kitap, o => o.Personel)
                .OrderByDescending(o => o.IslemId)
                .AsEnumerable();

            if (filtre != "Tümü")
                kayitlar = kayitlar.Where(o => string.Equals(o.IslemDurumu, filtre, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(arama))
            {
                kayitlar = kayitlar.Where(o =>
                    (o.Kullanici != null && ($"{o.Kullanici.Ad} {o.Kullanici.Soyad}").ToLowerInvariant().Contains(arama)) ||
                    (o.Kopya?.Kitap != null && o.Kopya.Kitap.Baslik.ToLowerInvariant().Contains(arama)) ||
                    (o.Kopya != null && o.Kopya.Barkod.ToLowerInvariant().Contains(arama)));
            }

            _dgvOdunc.DataSource = kayitlar.Select(o => new
            {
                o.IslemId,
                UyeAdSoyad = o.Kullanici != null ? $"{o.Kullanici.Ad} {o.Kullanici.Soyad}" : $"#{o.KullaniciId}",
                KitapBaslik = o.Kopya?.Kitap?.Baslik ?? "—",
                Barkod = o.Kopya?.Barkod ?? "—",
                Personel = o.Personel != null ? o.Personel.PersonelNo : $"#{o.PersonelId}",
                o.OduncTarihi,
                o.PlanlananIadeTarihi,
                o.GercekIadeTarihi,
                o.YenilemeSayisi,
                o.GecikmeCezasi,
                o.IslemDurumu,
                o.OtomatikYenileme,
                o.OduncNotlari,
                o.IadeNotlari
            }).ToList();
        }

        private void LoadYenilemeGrid()
        {
            _dgvYenileme.DataSource = _yenilemeService.GetAll()
                .OrderByDescending(y => y.YenilemeId)
                .Select(y => new
                {
                    y.YenilemeId,
                    y.IslemId,
                    y.YenilemeTarihi,
                    y.OncekiIadeTarihi,
                    y.YeniIadeTarihi,
                    y.YenilemeSebebi,
                    y.YenileyenPersonelId,
                    y.OtomatikMi
                }).ToList();
        }

        private void BtnOduncVer_Click(object? sender, EventArgs e)
        {
            if (_cmbUye.SelectedValue is not int uid || _cmbKopya.SelectedValue is not int kid || _cmbPersonel.SelectedValue is not int pid)
            {
                MessageBox.Show("Üye, kopya ve personel seçimi zorunludur.");
                return;
            }
            var res = _oduncService.OduncVer(
                uid, kid, pid, (int)_numGun.Value,
                string.IsNullOrWhiteSpace(_txtOduncNot.Text) ? null : _txtOduncNot.Text.Trim(),
                _chkOtomatikYenile.Checked);
            MessageBox.Show(res.Message);
            if (res.Success) { _txtOduncNot.Clear(); LoadLookups(); LoadOduncGrid(); }
        }

        private void BtnIadeAl_Click(object? sender, EventArgs e)
        {
            if (_seciliIslemId <= 0 || _cmbPersonel.SelectedValue is not int pid)
            {
                MessageBox.Show("İade alınacak işlemi tablodan seçin.");
                return;
            }
            var res = _oduncService.IadeAl(
                _seciliIslemId, pid,
                string.IsNullOrWhiteSpace(_txtIadeNot.Text) ? null : _txtIadeNot.Text.Trim());
            MessageBox.Show(res.Message);
            if (res.Success) { _txtIadeNot.Clear(); LoadLookups(); LoadOduncGrid(); }
        }

        private void BtnUzat_Click(object? sender, EventArgs e)
        {
            if (_seciliIslemId <= 0) { MessageBox.Show("Süresi uzatılacak işlemi seçin."); return; }
            var pid = _cmbPersonel.SelectedValue as int?;
            var res = _oduncService.SureUzat(_seciliIslemId, 7, pid);
            MessageBox.Show(res.Message);
            if (res.Success) { LoadOduncGrid(); LoadYenilemeGrid(); }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (_seciliIslemId <= 0) { MessageBox.Show("Silinecek ödünç işlemini seçin."); return; }
            if (MessageBox.Show($"İşlem #{_seciliIslemId} kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            var res = _oduncService.Delete(_seciliIslemId);
            MessageBox.Show(res.Message);
            if (res.Success) { _seciliIslemId = 0; LoadLookups(); LoadOduncGrid(); }
        }

        private static Panel Labeled(string label, Control ctrl)
        {
            var p = new Panel { Width = ctrl.Width + 10, Height = 50, Margin = new Padding(0, 0, 8, 4) };
            var lbl = new Label { Text = label, Dock = DockStyle.Top, Height = 17, Font = new Font("Segoe UI", 8F) };
            ctrl.Dock = DockStyle.Bottom;
            p.Controls.AddRange(new Control[] { ctrl, lbl });
            return p;
        }
    }
}
