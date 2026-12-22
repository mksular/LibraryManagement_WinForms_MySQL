using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagement.BLL.Services;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;
using LibraryManagement.UI.Helpers;

namespace LibraryManagement.UI.Forms
{
    public class KitaplarForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly KitapService _kitapService;
        private readonly KitapDetayService _detayService;

        // Tab 1: Kitap (16 cols + Yazar, Tür/Kategori, Yayınevi, Konu seçimleri)
        private readonly DataGridView _dgv = new() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
        private readonly TextBox _txtAra = new() { PlaceholderText = "Başlık, ISBN, yazar, tür veya yayınevi ara...", Width = 280 };
        private readonly TextBox _txtId = new() { ReadOnly = true, Width = 65 };
        private readonly TextBox _txtIsbn = new() { Width = 130 };
        private readonly TextBox _txtBaslik = new() { Width = 190 };
        private readonly TextBox _txtAltBaslik = new() { Width = 160 };
        private readonly TextBox _txtOrjinalBaslik = new() { Width = 160 };
        private readonly ComboBox _cmbYazar = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
        private readonly ComboBox _cmbKategori = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 165 };
        private readonly ComboBox _cmbYayinevi = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
        private readonly ComboBox _cmbKonu = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 155 };
        private readonly TextBox _txtBaski = new() { Width = 85 };
        private readonly TextBox _txtYayinYili = new() { Width = 75 };
        private readonly TextBox _txtSayfa = new() { Width = 75 };
        private readonly TextBox _txtDil = new() { Text = "Türkçe", Width = 95 };
        private readonly TextBox _txtAciklama = new() { Width = 200 };
        private readonly TextBox _txtKapakUrl = new() { Width = 160 };
        private readonly TextBox _txtEbookUrl = new() { Width = 160 };
        private readonly TextBox _txtTelif = new() { Width = 120 };
        private readonly ComboBox _cmbErisim = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 135 };

        private Action? _reloadDetayTab;
        private Action? _reloadIliskiTab;

        public KitaplarForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _kitapService = new KitapService(unitOfWork);
            _detayService = new KitapDetayService(unitOfWork);

            Text = "Kitap & Katalog Detay Yönetimi";
            Padding = new Padding(14, 16, 14, 12);
            BackColor = Color.White;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildKitapTab());
            tabs.TabPages.Add(BuildKitapDetayTab());
            tabs.TabPages.Add(BuildKitapIliskiTab());
            UiTabHelper.ApplyTabSpacing(tabs);
            tabs.SelectedIndexChanged += (_, _) =>
            {
                if (tabs.SelectedIndex == 0)
                {
                    LoadKitapLookups();
                    LoadGrid(_txtAra.Text);
                }
                else if (tabs.SelectedIndex == 1)
                {
                    _reloadDetayTab?.Invoke();
                }
                else if (tabs.SelectedIndex == 2)
                {
                    _reloadIliskiTab?.Invoke();
                }
            };
            Controls.Add(tabs);
        }

        private TabPage BuildKitapTab()
        {
            var page = new TabPage("Kitaplar (Eser, Yazar, Tür & Yayınevi)");
            _cmbErisim.Items.AddRange(new object[] { "Açık Erişim", "Üyelere Özel", "Kütüphane İçi" });
            _cmbErisim.SelectedIndex = 0;

            var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            var btnAra = new Button { Text = "Ara", Width = 80 };
            btnAra.Click += (_, _) => LoadGrid(_txtAra.Text);
            var btnTumu = new Button { Text = "Tümünü Göster", Width = 110 };
            btnTumu.Click += (_, _) => { _txtAra.Clear(); LoadKitapLookups(); LoadGrid(); };
            topBar.Controls.AddRange(new Control[] { _txtAra, btnAra, btnTumu });

            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 195, AutoScroll = true, Padding = new Padding(0, 8, 0, 8) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("kitap_id", _txtId),
                Labeled("baslik *", _txtBaslik),
                Labeled("Yazar", _cmbYazar),
                Labeled("Tür / Kategori", _cmbKategori),
                Labeled("Yayınevi", _cmbYayinevi),
                Labeled("Konu", _cmbKonu),
                Labeled("isbn", _txtIsbn),
                Labeled("alt_baslik", _txtAltBaslik),
                Labeled("orjinal_baslik", _txtOrjinalBaslik),
                Labeled("baski", _txtBaski),
                Labeled("yayin_yili", _txtYayinYili),
                Labeled("sayfa_sayisi", _txtSayfa),
                Labeled("dil", _txtDil),
                Labeled("telif_durumu", _txtTelif),
                Labeled("erisim_kisitlamasi", _cmbErisim),
                Labeled("kapak_resmi_url", _txtKapakUrl),
                Labeled("ebook_url", _txtEbookUrl),
                Labeled("aciklama", _txtAciklama)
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

            LoadKitapLookups();
            LoadGrid();
            return page;
        }

        private void LoadKitapLookups()
        {
            var yazarlar = new List<LookupItem> { new LookupItem { Id = null, Label = "(Yazar Seçiniz)" } };
            yazarlar.AddRange(_unitOfWork.Repository<Yazar>().GetAll()
                .OrderBy(y => y.Ad).ThenBy(y => y.Soyad)
                .Select(y => new LookupItem { Id = y.YazarId, Label = !string.IsNullOrWhiteSpace(y.TamAdi) ? y.TamAdi : $"{y.Ad} {y.Soyad}" }));
            _cmbYazar.DataSource = yazarlar;
            _cmbYazar.DisplayMember = "Label";
            _cmbYazar.ValueMember = "Id";

            var kategoriler = new List<LookupItem> { new LookupItem { Id = null, Label = "(Tür / Kategori Seçiniz)" } };
            kategoriler.AddRange(_unitOfWork.Repository<Kategori>().GetAll()
                .OrderBy(k => k.Ad)
                .Select(k => new LookupItem { Id = k.KategoriId, Label = k.Ad }));
            _cmbKategori.DataSource = kategoriler;
            _cmbKategori.DisplayMember = "Label";
            _cmbKategori.ValueMember = "Id";

            var yayinevleri = new List<LookupItem> { new LookupItem { Id = null, Label = "(Yayınevi Seçiniz)" } };
            yayinevleri.AddRange(_unitOfWork.Repository<Yayinevi>().GetAll()
                .OrderBy(y => y.Ad)
                .Select(y => new LookupItem { Id = y.YayineviId, Label = y.Ad }));
            _cmbYayinevi.DataSource = yayinevleri;
            _cmbYayinevi.DisplayMember = "Label";
            _cmbYayinevi.ValueMember = "Id";

            var konular = new List<LookupItem> { new LookupItem { Id = null, Label = "(Konu Seçiniz)" } };
            konular.AddRange(_unitOfWork.Repository<Konu>().GetAll()
                .OrderBy(k => k.KonuAdi)
                .Select(k => new LookupItem { Id = k.KonuId, Label = k.KonuAdi }));
            _cmbKonu.DataSource = konular;
            _cmbKonu.DisplayMember = "Label";
            _cmbKonu.ValueMember = "Id";
        }

        private TabPage BuildKitapDetayTab()
        {
            var page = new TabPage("KitapDetay (Yayınevi & Fiyat)");
            var dgvDetay = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            var txtDetayId = new TextBox { ReadOnly = true, Width = 65 };
            var cmbKitap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var cmbYayinevi = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            var txtYayinYeri = new TextBox { Width = 120 };
            var txtBoyut = new TextBox { Width = 100 };
            var txtAgirlik = new TextBox { Width = 80 };
            var txtSeri = new TextBox { Width = 140 };
            var txtFiyat = new TextBox { Width = 90 };
            var txtPara = new TextBox { Text = "TRY", Width = 60 };
            var txtTemin = new TextBox { Width = 120 };

            void ReloadDetay()
            {
                cmbKitap.DataSource = _unitOfWork.Repository<Kitap>().GetAll().Select(k => new { k.KitapId, k.Baslik }).ToList();
                cmbKitap.DisplayMember = "Baslik";
                cmbKitap.ValueMember = "KitapId";

                cmbYayinevi.DataSource = _unitOfWork.Repository<Yayinevi>().GetAll().Select(y => new { y.YayineviId, y.Ad }).ToList();
                cmbYayinevi.DisplayMember = "Ad";
                cmbYayinevi.ValueMember = "YayineviId";

                var kitapMap = _unitOfWork.Repository<Kitap>().GetAll().ToDictionary(k => k.KitapId, k => k.Baslik);
                var yayineviMap = _unitOfWork.Repository<Yayinevi>().GetAll().ToDictionary(y => y.YayineviId, y => y.Ad);

                dgvDetay.DataSource = _detayService.GetAll()
                    .Select(d => new
                    {
                        d.DetayId,
                        d.KitapId,
                        KitapBaslik = kitapMap.TryGetValue(d.KitapId, out var kb) ? kb : $"#{d.KitapId}",
                        d.YayineviId,
                        YayineviAd = yayineviMap.TryGetValue(d.YayineviId, out var ya) ? ya : $"#{d.YayineviId}",
                        d.YayinYeri,
                        d.Boyutlar,
                        d.Agirlik,
                        d.SeriBilgisi,
                        d.Fiyat,
                        d.ParaBirimi,
                        d.TeminBilgisi
                    }).ToList();
            }

            _reloadDetayTab = ReloadDetay;

            dgvDetay.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvDetay.Rows[e.RowIndex];
                txtDetayId.Text = row.Cells["DetayId"].Value?.ToString() ?? "";
                if (row.Cells["KitapId"].Value is int kid) cmbKitap.SelectedValue = kid;
                if (row.Cells["YayineviId"].Value is int yid) cmbYayinevi.SelectedValue = yid;
                txtYayinYeri.Text = row.Cells["YayinYeri"].Value?.ToString() ?? "";
                txtBoyut.Text = row.Cells["Boyutlar"].Value?.ToString() ?? "";
                txtAgirlik.Text = row.Cells["Agirlik"].Value?.ToString() ?? "";
                txtSeri.Text = row.Cells["SeriBilgisi"].Value?.ToString() ?? "";
                txtFiyat.Text = row.Cells["Fiyat"].Value?.ToString() ?? "";
                txtPara.Text = row.Cells["ParaBirimi"].Value?.ToString() ?? "TRY";
                txtTemin.Text = row.Cells["TeminBilgisi"].Value?.ToString() ?? "";
            };

            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120, AutoScroll = true };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("detay_id", txtDetayId), Labeled("kitap_id *", cmbKitap), Labeled("yayinevi_id *", cmbYayinevi),
                Labeled("yayin_yeri", txtYayinYeri), Labeled("boyutlar", txtBoyut), Labeled("agirlik", txtAgirlik),
                Labeled("seri_bilgisi", txtSeri), Labeled("fiyat", txtFiyat), Labeled("para_birimi", txtPara),
                Labeled("temin_bilgisi", txtTemin)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnEkle = new Button { Text = "Ekle", Width = 95, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnGuncelle = new Button { Text = "Güncelle", Width = 95, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 95, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnEkle.Click += (_, _) =>
            {
                if (cmbKitap.SelectedValue is not int kid || cmbYayinevi.SelectedValue is not int yid) return;
                var res = _detayService.Create(new KitapDetay
                {
                    KitapId = kid, YayineviId = yid,
                    YayinYeri = txtYayinYeri.Text.Trim(), Boyutlar = txtBoyut.Text.Trim(),
                    Agirlik = decimal.TryParse(txtAgirlik.Text, out var ag) ? ag : null,
                    SeriBilgisi = txtSeri.Text.Trim(),
                    Fiyat = decimal.TryParse(txtFiyat.Text, out var fy) ? fy : null,
                    ParaBirimi = txtPara.Text.Trim(), TeminBilgisi = txtTemin.Text.Trim()
                });
                MessageBox.Show(res.Message);
                if (res.Success) ReloadDetay();
            };

            btnGuncelle.Click += (_, _) =>
            {
                if (!int.TryParse(txtDetayId.Text, out var id)) return;
                var d = _detayService.GetById(id);
                if (d == null || cmbKitap.SelectedValue is not int kid || cmbYayinevi.SelectedValue is not int yid) return;
                d.KitapId = kid; d.YayineviId = yid;
                d.YayinYeri = txtYayinYeri.Text.Trim(); d.Boyutlar = txtBoyut.Text.Trim();
                d.Agirlik = decimal.TryParse(txtAgirlik.Text, out var ag) ? ag : null;
                d.SeriBilgisi = txtSeri.Text.Trim();
                d.Fiyat = decimal.TryParse(txtFiyat.Text, out var fy) ? fy : null;
                d.ParaBirimi = txtPara.Text.Trim(); d.TeminBilgisi = txtTemin.Text.Trim();
                MessageBox.Show(_detayService.Update(d).Message);
                ReloadDetay();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtDetayId.Text, out var id)) return;
                if (MessageBox.Show("Seçili detay silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                MessageBox.Show(_detayService.Delete(id).Message);
                ReloadDetay();
            };

            actionBar.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil });
            page.Controls.AddRange(new Control[] { dgvDetay, actionBar, formPanel });
            ReloadDetay();
            return page;
        }

        private TabPage BuildKitapIliskiTab()
        {
            var page = new TabPage("Yazar / Kategori / Konu / Anahtar Eşleştirme");
            var dgvRel = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true };
            var cmbTur = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
            cmbTur.Items.AddRange(new object[] { "KitapYazar", "KitapKategori", "KitapKonu", "KitapAnahtarKelime" });
            cmbTur.SelectedIndex = 0;

            var cmbKitap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var cmbHedef = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var btnAta = new Button { Text = "Eşleştir (Ekle)", Width = 120, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnKaldir = new Button { Text = "Seçiliyi Kaldır", Width = 120, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            void ReloadIliski()
            {
                cmbKitap.DataSource = _unitOfWork.Repository<Kitap>().GetAll().Select(k => new { k.KitapId, k.Baslik }).ToList();
                cmbKitap.DisplayMember = "Baslik";
                cmbKitap.ValueMember = "KitapId";

                var tur = cmbTur.SelectedItem?.ToString() ?? "KitapYazar";
                if (tur == "KitapYazar")
                {
                    cmbHedef.DataSource = _unitOfWork.Repository<Yazar>().GetAll().Select(y => new { Id = y.YazarId, Ad = $"{y.Ad} {y.Soyad}" }).ToList();
                    dgvRel.DataSource = _unitOfWork.Repository<KitapYazar>().GetAll().Select(x => new { x.KitapId, HedefId = x.YazarId, x.YazarSirasi, x.KatkiTipi }).ToList();
                }
                else if (tur == "KitapKategori")
                {
                    cmbHedef.DataSource = _unitOfWork.Repository<Kategori>().GetAll().Select(c => new { Id = c.KategoriId, Ad = c.Ad }).ToList();
                    dgvRel.DataSource = _unitOfWork.Repository<KitapKategori>().GetAll().Select(x => new { x.KitapId, HedefId = x.KategoriId, x.SiniflamaKodu, x.AnaKategoriMi }).ToList();
                }
                else if (tur == "KitapKonu")
                {
                    cmbHedef.DataSource = _unitOfWork.Repository<Konu>().GetAll().Select(k => new { Id = k.KonuId, Ad = k.KonuAdi }).ToList();
                    dgvRel.DataSource = _unitOfWork.Repository<KitapKonu>().GetAll().Select(x => new { x.KitapId, HedefId = x.KonuId, x.AnaKonuMu }).ToList();
                }
                else
                {
                    cmbHedef.DataSource = _unitOfWork.Repository<AnahtarKelime>().GetAll().Select(a => new { Id = a.AnahtarKelimeId, Ad = a.KelimeMetni }).ToList();
                    dgvRel.DataSource = _unitOfWork.Repository<KitapAnahtarKelime>().GetAll().Select(x => new { x.KitapId, HedefId = x.AnahtarKelimeId, x.IlgiPuani }).ToList();
                }
                cmbHedef.DisplayMember = "Ad";
                cmbHedef.ValueMember = "Id";
            }

            _reloadIliskiTab = ReloadIliski;

            cmbTur.SelectedIndexChanged += (_, _) => ReloadIliski();

            btnAta.Click += (_, _) =>
            {
                if (cmbKitap.SelectedValue is not int kid || cmbHedef.SelectedValue is not int hid) return;
                var tur = cmbTur.SelectedItem?.ToString() ?? "KitapYazar";
                try
                {
                    if (tur == "KitapYazar")
                        _unitOfWork.Repository<KitapYazar>().Add(new KitapYazar { KitapId = kid, YazarId = hid, YazarSirasi = 1, KatkiTipi = "Yazar" });
                    else if (tur == "KitapKategori")
                        _unitOfWork.Repository<KitapKategori>().Add(new KitapKategori { KitapId = kid, KategoriId = hid, AnaKategoriMi = true });
                    else if (tur == "KitapKonu")
                        _unitOfWork.Repository<KitapKonu>().Add(new KitapKonu { KitapId = kid, KonuId = hid, AnaKonuMu = true });
                    else
                        _unitOfWork.Repository<KitapAnahtarKelime>().Add(new KitapAnahtarKelime { KitapId = kid, AnahtarKelimeId = hid, IlgiPuani = 100 });

                    _unitOfWork.SaveChanges();
                    ReloadIliski();
                }
                catch (Exception ex) { MessageBox.Show($"Eşleştirme hatası: {ex.InnerException?.Message ?? ex.Message}"); }
            };

            btnKaldir.Click += (_, _) =>
            {
                if (dgvRel.CurrentRow == null) return;
                if (!int.TryParse(dgvRel.CurrentRow.Cells["KitapId"].Value?.ToString(), out var kid) ||
                    !int.TryParse(dgvRel.CurrentRow.Cells["HedefId"].Value?.ToString(), out var hid)) return;

                var tur = cmbTur.SelectedItem?.ToString() ?? "KitapYazar";
                if (tur == "KitapYazar") _unitOfWork.Repository<KitapYazar>().DeleteById(kid, hid);
                else if (tur == "KitapKategori") _unitOfWork.Repository<KitapKategori>().DeleteById(kid, hid);
                else if (tur == "KitapKonu") _unitOfWork.Repository<KitapKonu>().DeleteById(kid, hid);
                else _unitOfWork.Repository<KitapAnahtarKelime>().DeleteById(kid, hid);

                _unitOfWork.SaveChanges();
                ReloadIliski();
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56 };
            bar.Controls.AddRange(new Control[] { Labeled("İlişki Tablosu", cmbTur), Labeled("Kitap", cmbKitap), Labeled("Hedef Kayıt", cmbHedef), btnAta, btnKaldir });
            page.Controls.AddRange(new Control[] { dgvRel, bar });
            ReloadIliski();
            return page;
        }

        private void LoadGrid(string? searchQuery = null)
        {
            var yazarMap = _unitOfWork.Repository<Yazar>().GetAll()
                .ToDictionary(y => y.YazarId, y => !string.IsNullOrWhiteSpace(y.TamAdi) ? y.TamAdi : $"{y.Ad} {y.Soyad}");
            var kategoriMap = _unitOfWork.Repository<Kategori>().GetAll()
                .ToDictionary(k => k.KategoriId, k => k.Ad);
            var yayineviMap = _unitOfWork.Repository<Yayinevi>().GetAll()
                .ToDictionary(y => y.YayineviId, y => y.Ad);
            var konuMap = _unitOfWork.Repository<Konu>().GetAll()
                .ToDictionary(k => k.KonuId, k => k.KonuAdi);

            var kyList = _unitOfWork.Repository<KitapYazar>().GetAll();
            var kkList = _unitOfWork.Repository<KitapKategori>().GetAll();
            var kdList = _unitOfWork.Repository<KitapDetay>().GetAll();
            var kkoList = _unitOfWork.Repository<KitapKonu>().GetAll();

            var rows = _kitapService.GetAll()
                .OrderByDescending(k => k.KitapId)
                .Select(k =>
                {
                    var ky = kyList.Where(x => x.KitapId == k.KitapId).OrderBy(x => x.YazarSirasi).FirstOrDefault();
                    var kk = kkList.Where(x => x.KitapId == k.KitapId).OrderByDescending(x => x.AnaKategoriMi == true).FirstOrDefault();
                    var kd = kdList.FirstOrDefault(x => x.KitapId == k.KitapId);
                    var kko = kkoList.Where(x => x.KitapId == k.KitapId).OrderByDescending(x => x.AnaKonuMu == true).FirstOrDefault();

                    var yazarAd = ky != null && yazarMap.TryGetValue(ky.YazarId, out var ya) ? ya : "—";
                    var kategoriAd = kk != null && kategoriMap.TryGetValue(kk.KategoriId, out var ka) ? ka : "—";
                    var yayineviAd = kd != null && yayineviMap.TryGetValue(kd.YayineviId, out var yva) ? yva : "—";
                    var konuAd = kko != null && konuMap.TryGetValue(kko.KonuId, out var koa) ? koa : "—";

                    return new
                    {
                        k.KitapId,
                        k.Baslik,
                        Yazar = yazarAd,
                        TurKategori = kategoriAd,
                        Yayinevi = yayineviAd,
                        Konu = konuAd,
                        YazarId = ky?.YazarId,
                        KategoriId = kk?.KategoriId,
                        YayineviId = kd?.YayineviId,
                        KonuId = kko?.KonuId,
                        k.Isbn,
                        k.AltBaslik,
                        k.OrjinalBaslik,
                        k.Baski,
                        k.YayinYili,
                        k.SayfaSayisi,
                        k.Dil,
                        k.Aciklama,
                        k.KapakResmiUrl,
                        k.EbookUrl,
                        k.TelifDurumu,
                        k.ErisimKisitlamasi,
                        k.OlusturulmaTarihi,
                        k.GuncellenmeTarihi
                    };
                });

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var q = searchQuery.Trim().ToLowerInvariant();
                rows = rows.Where(r =>
                    r.Baslik.ToLowerInvariant().Contains(q) ||
                    r.Yazar.ToLowerInvariant().Contains(q) ||
                    r.TurKategori.ToLowerInvariant().Contains(q) ||
                    r.Yayinevi.ToLowerInvariant().Contains(q) ||
                    (r.Isbn != null && r.Isbn.ToLowerInvariant().Contains(q)) ||
                    (r.Dil != null && r.Dil.ToLowerInvariant().Contains(q)));
            }

            _dgv.DataSource = rows.ToList();

            foreach (var hiddenCol in new[] { "YazarId", "KategoriId", "YayineviId", "KonuId" })
            {
                var col = _dgv.Columns[hiddenCol];
                if (col != null) col.Visible = false;
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _dgv.Rows[e.RowIndex];
            _txtId.Text = row.Cells["KitapId"].Value?.ToString() ?? "";
            _txtIsbn.Text = row.Cells["Isbn"].Value?.ToString() ?? "";
            _txtBaslik.Text = row.Cells["Baslik"].Value?.ToString() ?? "";
            _txtAltBaslik.Text = row.Cells["AltBaslik"].Value?.ToString() ?? "";
            _txtOrjinalBaslik.Text = row.Cells["OrjinalBaslik"].Value?.ToString() ?? "";
            _txtBaski.Text = row.Cells["Baski"].Value?.ToString() ?? "";
            _txtYayinYili.Text = row.Cells["YayinYili"].Value?.ToString() ?? "";
            _txtSayfa.Text = row.Cells["SayfaSayisi"].Value?.ToString() ?? "";
            _txtDil.Text = row.Cells["Dil"].Value?.ToString() ?? "";
            _txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            _txtKapakUrl.Text = row.Cells["KapakResmiUrl"].Value?.ToString() ?? "";
            _txtEbookUrl.Text = row.Cells["EbookUrl"].Value?.ToString() ?? "";
            _txtTelif.Text = row.Cells["TelifDurumu"].Value?.ToString() ?? "";
            _cmbErisim.SelectedItem = row.Cells["ErisimKisitlamasi"].Value?.ToString() ?? "Açık Erişim";

            if (row.Cells["YazarId"].Value is int yid) _cmbYazar.SelectedValue = yid;
            else if (_cmbYazar.Items.Count > 0) _cmbYazar.SelectedIndex = 0;

            if (row.Cells["KategoriId"].Value is int kid) _cmbKategori.SelectedValue = kid;
            else if (_cmbKategori.Items.Count > 0) _cmbKategori.SelectedIndex = 0;

            if (row.Cells["YayineviId"].Value is int yvid) _cmbYayinevi.SelectedValue = yvid;
            else if (_cmbYayinevi.Items.Count > 0) _cmbYayinevi.SelectedIndex = 0;

            if (row.Cells["KonuId"].Value is int koid) _cmbKonu.SelectedValue = koid;
            else if (_cmbKonu.Items.Count > 0) _cmbKonu.SelectedIndex = 0;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            var kitap = new Kitap
            {
                Isbn = string.IsNullOrWhiteSpace(_txtIsbn.Text) ? null : _txtIsbn.Text.Trim(),
                Baslik = _txtBaslik.Text.Trim(),
                AltBaslik = string.IsNullOrWhiteSpace(_txtAltBaslik.Text) ? null : _txtAltBaslik.Text.Trim(),
                OrjinalBaslik = string.IsNullOrWhiteSpace(_txtOrjinalBaslik.Text) ? null : _txtOrjinalBaslik.Text.Trim(),
                Baski = string.IsNullOrWhiteSpace(_txtBaski.Text) ? null : _txtBaski.Text.Trim(),
                YayinYili = int.TryParse(_txtYayinYili.Text, out var yil) ? yil : null,
                SayfaSayisi = int.TryParse(_txtSayfa.Text, out var sayfa) ? sayfa : null,
                Dil = _txtDil.Text.Trim(),
                Aciklama = string.IsNullOrWhiteSpace(_txtAciklama.Text) ? null : _txtAciklama.Text.Trim(),
                KapakResmiUrl = string.IsNullOrWhiteSpace(_txtKapakUrl.Text) ? null : _txtKapakUrl.Text.Trim(),
                EbookUrl = string.IsNullOrWhiteSpace(_txtEbookUrl.Text) ? null : _txtEbookUrl.Text.Trim(),
                TelifDurumu = string.IsNullOrWhiteSpace(_txtTelif.Text) ? null : _txtTelif.Text.Trim(),
                ErisimKisitlamasi = _cmbErisim.SelectedItem?.ToString()
            };

            var res = _kitapService.SaveWithRelations(
                kitap,
                _cmbYazar.SelectedValue as int?,
                _cmbKategori.SelectedValue as int?,
                _cmbYayinevi.SelectedValue as int?,
                _cmbKonu.SelectedValue as int?,
                isUpdate: false);

            MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
            if (res.Success) { ClearInputs(); LoadGrid(_txtAra.Text); }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out var id)) { MessageBox.Show("Güncellenecek kitabı seçin."); return; }
            var mevcut = _kitapService.GetById(id);
            if (mevcut == null) return;

            mevcut.Isbn = string.IsNullOrWhiteSpace(_txtIsbn.Text) ? null : _txtIsbn.Text.Trim();
            mevcut.Baslik = _txtBaslik.Text.Trim();
            mevcut.AltBaslik = string.IsNullOrWhiteSpace(_txtAltBaslik.Text) ? null : _txtAltBaslik.Text.Trim();
            mevcut.OrjinalBaslik = string.IsNullOrWhiteSpace(_txtOrjinalBaslik.Text) ? null : _txtOrjinalBaslik.Text.Trim();
            mevcut.Baski = string.IsNullOrWhiteSpace(_txtBaski.Text) ? null : _txtBaski.Text.Trim();
            mevcut.YayinYili = int.TryParse(_txtYayinYili.Text, out var yil) ? yil : null;
            mevcut.SayfaSayisi = int.TryParse(_txtSayfa.Text, out var sayfa) ? sayfa : null;
            mevcut.Dil = _txtDil.Text.Trim();
            mevcut.Aciklama = string.IsNullOrWhiteSpace(_txtAciklama.Text) ? null : _txtAciklama.Text.Trim();
            mevcut.KapakResmiUrl = string.IsNullOrWhiteSpace(_txtKapakUrl.Text) ? null : _txtKapakUrl.Text.Trim();
            mevcut.EbookUrl = string.IsNullOrWhiteSpace(_txtEbookUrl.Text) ? null : _txtEbookUrl.Text.Trim();
            mevcut.TelifDurumu = string.IsNullOrWhiteSpace(_txtTelif.Text) ? null : _txtTelif.Text.Trim();
            mevcut.ErisimKisitlamasi = _cmbErisim.SelectedItem?.ToString();

            var res = _kitapService.SaveWithRelations(
                mevcut,
                _cmbYazar.SelectedValue as int?,
                _cmbKategori.SelectedValue as int?,
                _cmbYayinevi.SelectedValue as int?,
                _cmbKonu.SelectedValue as int?,
                isUpdate: true);

            MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
            if (res.Success) { ClearInputs(); LoadGrid(_txtAra.Text); }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out var id)) { MessageBox.Show("Silinecek kitabı seçin."); return; }
            if (MessageBox.Show("Seçili kitabı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var res = _kitapService.Delete(id);
            MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
            if (res.Success) { ClearInputs(); LoadGrid(_txtAra.Text); }
        }

        private void ClearInputs()
        {
            _txtId.Clear(); _txtIsbn.Clear(); _txtBaslik.Clear(); _txtAltBaslik.Clear();
            _txtOrjinalBaslik.Clear(); _txtBaski.Clear(); _txtYayinYili.Clear(); _txtSayfa.Clear();
            _txtDil.Text = "Türkçe"; _txtAciklama.Clear(); _txtKapakUrl.Clear(); _txtEbookUrl.Clear(); _txtTelif.Clear();
            if (_cmbYazar.Items.Count > 0) _cmbYazar.SelectedIndex = 0;
            if (_cmbKategori.Items.Count > 0) _cmbKategori.SelectedIndex = 0;
            if (_cmbYayinevi.Items.Count > 0) _cmbYayinevi.SelectedIndex = 0;
            if (_cmbKonu.Items.Count > 0) _cmbKonu.SelectedIndex = 0;
        }

        private static Panel Labeled(string label, Control ctrl)
        {
            var p = new Panel { Width = ctrl.Width + 12, Height = 50, Margin = new Padding(0, 0, 8, 4) };
            var lbl = new Label { Text = label, Dock = DockStyle.Top, Height = 18, Font = new Font("Segoe UI", 8F) };
            ctrl.Dock = DockStyle.Bottom;
            p.Controls.AddRange(new Control[] { ctrl, lbl });
            return p;
        }

        private sealed class LookupItem
        {
            public int? Id { get; set; }
            public string Label { get; set; } = string.Empty;
        }
    }
}
