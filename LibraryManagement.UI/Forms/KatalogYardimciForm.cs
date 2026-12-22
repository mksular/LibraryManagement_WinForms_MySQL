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
    public class KatalogYardimciForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly YazarService _yazarService;
        private readonly YayineviService _yayineviService;
        private readonly KategoriService _kategoriService;
        private readonly KonuService _konuService;
        private readonly AnahtarKelimeService _anahtarService;
        private readonly KonumService _konumService;
        private readonly KitapKopyasiService _kopyaService;

        public KatalogYardimciForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _yazarService = new YazarService(unitOfWork);
            _yayineviService = new YayineviService(unitOfWork);
            _kategoriService = new KategoriService(unitOfWork);
            _konuService = new KonuService(unitOfWork);
            _anahtarService = new AnahtarKelimeService(unitOfWork);
            _konumService = new KonumService(unitOfWork);
            _kopyaService = new KitapKopyasiService(unitOfWork);

            Text = "Yazar, Yayınevi, Sınıflama, Konum ve Kopya Yönetimi";
            Padding = new Padding(14, 16, 14, 12);
            BackColor = Color.White;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(CreateYazarTab());
            tabs.TabPages.Add(CreateYayineviTab());
            tabs.TabPages.Add(CreateKategoriTab());
            tabs.TabPages.Add(CreateKonuTab());
            tabs.TabPages.Add(CreateAnahtarKelimeTab());
            tabs.TabPages.Add(CreateKonumTab());
            tabs.TabPages.Add(CreateKopyaTab());
            UiTabHelper.ApplyTabSpacing(tabs);
            Controls.Add(tabs);
        }

        private TabPage CreateYazarTab()
        {
            var page = new TabPage("Yazarlar");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "Yazar adı, soyadı veya uyruk ara...", Width = 240 };
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var txtAd = new TextBox { Width = 120 };
            var txtSoyad = new TextBox { Width = 120 };
            var txtTamAdi = new TextBox { Width = 160 };
            var txtDogum = new TextBox { PlaceholderText = "yyyy-AA-gg", Width = 100 };
            var txtOlum = new TextBox { PlaceholderText = "yyyy-AA-gg", Width = 100 };
            var txtDogumYeri = new TextBox { Width = 120 };
            var txtUyruk = new TextBox { Width = 100 };
            var txtTip = new TextBox { Text = "Asıl Yazar", Width = 110 };
            var txtUluslararasiId = new TextBox { Width = 130 };
            var txtWeb = new TextBox { Width = 160 };
            var txtDurum = new TextBox { Text = "Aktif", Width = 90 };
            var txtBiyografi = new TextBox { Width = 220 };

            void Reload(string? filter = null)
            {
                var q = _yazarService.GetAll().AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(y =>
                        y.Ad.ToLowerInvariant().Contains(f) ||
                        y.Soyad.ToLowerInvariant().Contains(f) ||
                        (y.TamAdi != null && y.TamAdi.ToLowerInvariant().Contains(f)) ||
                        (y.Uyruk != null && y.Uyruk.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Select(y => new
                {
                    y.YazarId, y.Ad, y.Soyad, y.TamAdi, y.DogumTarihi, y.OlumTarihi,
                    y.DogumYeri, y.Uyruk, y.YazarTipi, y.UluslararasiId, y.WebsiteUrl, y.Durum, y.Biyografi
                }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtAd.Clear(); txtSoyad.Clear(); txtTamAdi.Clear();
                txtDogum.Clear(); txtOlum.Clear(); txtDogumYeri.Clear(); txtUyruk.Clear();
                txtTip.Text = "Asıl Yazar"; txtUluslararasiId.Clear(); txtWeb.Clear();
                txtDurum.Text = "Aktif"; txtBiyografi.Clear();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["YazarId"].Value?.ToString() ?? "";
                txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
                txtSoyad.Text = row.Cells["Soyad"].Value?.ToString() ?? "";
                txtTamAdi.Text = row.Cells["TamAdi"].Value?.ToString() ?? "";
                txtDogum.Text = row.Cells["DogumTarihi"].Value is DateTime dt ? dt.ToString("yyyy-MM-dd") : "";
                txtOlum.Text = row.Cells["OlumTarihi"].Value is DateTime ot ? ot.ToString("yyyy-MM-dd") : "";
                txtDogumYeri.Text = row.Cells["DogumYeri"].Value?.ToString() ?? "";
                txtUyruk.Text = row.Cells["Uyruk"].Value?.ToString() ?? "";
                txtTip.Text = row.Cells["YazarTipi"].Value?.ToString() ?? "Asıl Yazar";
                txtUluslararasiId.Text = row.Cells["UluslararasiId"].Value?.ToString() ?? "";
                txtWeb.Text = row.Cells["WebsiteUrl"].Value?.ToString() ?? "";
                txtDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Aktif";
                txtBiyografi.Text = row.Cells["Biyografi"].Value?.ToString() ?? "";
            };

            var searchBar = BuildSearchBar(txtAra, () => Reload(txtAra.Text), () => { txtAra.Clear(); Reload(); });
            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 135, AutoScroll = true, Padding = new Padding(0, 6, 0, 6) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("yazar_id", txtId), Labeled("ad *", txtAd), Labeled("soyad *", txtSoyad),
                Labeled("tam_adi", txtTamAdi), Labeled("dogum_tarihi", txtDogum), Labeled("olum_tarihi", txtOlum),
                Labeled("dogum_yeri", txtDogumYeri), Labeled("uyruk", txtUyruk), Labeled("yazar_tipi", txtTip),
                Labeled("uluslararasi_id", txtUluslararasiId), Labeled("website_url", txtWeb), Labeled("durum", txtDurum),
                Labeled("biyografi", txtBiyografi)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    var res = _yazarService.Create(new Yazar
                    {
                        Ad = txtAd.Text.Trim(),
                        Soyad = txtSoyad.Text.Trim(),
                        TamAdi = NullIfEmpty(txtTamAdi.Text),
                        DogumTarihi = ParseDate(txtDogum.Text),
                        OlumTarihi = ParseDate(txtOlum.Text),
                        DogumYeri = NullIfEmpty(txtDogumYeri.Text),
                        Uyruk = NullIfEmpty(txtUyruk.Text),
                        YazarTipi = NullIfEmpty(txtTip.Text) ?? "Asıl Yazar",
                        UluslararasiId = NullIfEmpty(txtUluslararasiId.Text),
                        WebsiteUrl = NullIfEmpty(txtWeb.Text),
                        Durum = NullIfEmpty(txtDurum.Text) ?? "Aktif",
                        Biyografi = NullIfEmpty(txtBiyografi.Text)
                    });
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek yazarı seçin."); return; }
                    var mevcut = _yazarService.GetById(id);
                    if (mevcut == null) return;
                    mevcut.Ad = txtAd.Text.Trim();
                    mevcut.Soyad = txtSoyad.Text.Trim();
                    mevcut.TamAdi = string.IsNullOrWhiteSpace(txtTamAdi.Text) ? $"{mevcut.Ad} {mevcut.Soyad}" : txtTamAdi.Text.Trim();
                    mevcut.DogumTarihi = ParseDate(txtDogum.Text);
                    mevcut.OlumTarihi = ParseDate(txtOlum.Text);
                    mevcut.DogumYeri = NullIfEmpty(txtDogumYeri.Text);
                    mevcut.Uyruk = NullIfEmpty(txtUyruk.Text);
                    mevcut.YazarTipi = NullIfEmpty(txtTip.Text);
                    mevcut.UluslararasiId = NullIfEmpty(txtUluslararasiId.Text);
                    mevcut.WebsiteUrl = NullIfEmpty(txtWeb.Text);
                    mevcut.Durum = NullIfEmpty(txtDurum.Text);
                    mevcut.Biyografi = NullIfEmpty(txtBiyografi.Text);
                    var res = _yazarService.Update(mevcut);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Silinecek yazarı seçin."); return; }
                    if (MessageBox.Show("Seçili yazarı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var res = _yazarService.Delete(id);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                Clear
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formPanel, searchBar });
            Reload();
            return page;
        }

        private TabPage CreateYayineviTab()
        {
            var page = new TabPage("Yayınevleri");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "Yayınevi adı, kısa ad veya yetkili ara...", Width = 240 };
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var txtAd = new TextBox { Width = 180 };
            var txtKisaAd = new TextBox { Width = 110 };
            var txtTel = new TextBox { Width = 120 };
            var txtEposta = new TextBox { Width = 160 };
            var txtWeb = new TextBox { Width = 160 };
            var txtKurulus = new TextBox { Width = 80 };
            var txtTip = new TextBox { Width = 110 };
            var txtVergi = new TextBox { Width = 110 };
            var txtYetkili = new TextBox { Width = 140 };
            var txtAdres = new TextBox { Width = 180 };
            var txtDurum = new TextBox { Text = "Aktif", Width = 90 };

            void Reload(string? filter = null)
            {
                var q = _yayineviService.GetAll().AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(y =>
                        y.Ad.ToLowerInvariant().Contains(f) ||
                        (y.KisaAd != null && y.KisaAd.ToLowerInvariant().Contains(f)) ||
                        (y.YetkiliKisi != null && y.YetkiliKisi.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Select(y => new
                {
                    y.YayineviId, y.Ad, y.KisaAd, y.Telefon, y.Eposta, y.WebsiteUrl,
                    y.KurulusYili, y.YayineviTipi, y.VergiNo, y.YetkiliKisi, y.Adres, y.Durum
                }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtAd.Clear(); txtKisaAd.Clear(); txtTel.Clear(); txtEposta.Clear();
                txtWeb.Clear(); txtKurulus.Clear(); txtTip.Clear(); txtVergi.Clear();
                txtYetkili.Clear(); txtAdres.Clear(); txtDurum.Text = "Aktif";
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["YayineviId"].Value?.ToString() ?? "";
                txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
                txtKisaAd.Text = row.Cells["KisaAd"].Value?.ToString() ?? "";
                txtTel.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
                txtEposta.Text = row.Cells["Eposta"].Value?.ToString() ?? "";
                txtWeb.Text = row.Cells["WebsiteUrl"].Value?.ToString() ?? "";
                txtKurulus.Text = row.Cells["KurulusYili"].Value?.ToString() ?? "";
                txtTip.Text = row.Cells["YayineviTipi"].Value?.ToString() ?? "";
                txtVergi.Text = row.Cells["VergiNo"].Value?.ToString() ?? "";
                txtYetkili.Text = row.Cells["YetkiliKisi"].Value?.ToString() ?? "";
                txtAdres.Text = row.Cells["Adres"].Value?.ToString() ?? "";
                txtDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Aktif";
            };

            var searchBar = BuildSearchBar(txtAra, () => Reload(txtAra.Text), () => { txtAra.Clear(); Reload(); });
            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 135, AutoScroll = true, Padding = new Padding(0, 6, 0, 6) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("yayinevi_id", txtId), Labeled("ad *", txtAd), Labeled("kisa_ad", txtKisaAd),
                Labeled("telefon", txtTel), Labeled("eposta", txtEposta), Labeled("website_url", txtWeb),
                Labeled("kurulus_yili", txtKurulus), Labeled("yayinevi_tipi", txtTip), Labeled("vergi_no", txtVergi),
                Labeled("yetkili_kisi", txtYetkili), Labeled("adres", txtAdres), Labeled("durum", txtDurum)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    var res = _yayineviService.Create(new Yayinevi
                    {
                        Ad = txtAd.Text.Trim(),
                        KisaAd = NullIfEmpty(txtKisaAd.Text),
                        Telefon = NullIfEmpty(txtTel.Text),
                        Eposta = NullIfEmpty(txtEposta.Text),
                        WebsiteUrl = NullIfEmpty(txtWeb.Text),
                        KurulusYili = int.TryParse(txtKurulus.Text, out var ky) ? ky : null,
                        YayineviTipi = NullIfEmpty(txtTip.Text),
                        VergiNo = NullIfEmpty(txtVergi.Text),
                        YetkiliKisi = NullIfEmpty(txtYetkili.Text),
                        Adres = NullIfEmpty(txtAdres.Text),
                        Durum = NullIfEmpty(txtDurum.Text) ?? "Aktif"
                    });
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek yayınevini seçin."); return; }
                    var mevcut = _yayineviService.GetById(id);
                    if (mevcut == null) return;
                    mevcut.Ad = txtAd.Text.Trim();
                    mevcut.KisaAd = NullIfEmpty(txtKisaAd.Text);
                    mevcut.Telefon = NullIfEmpty(txtTel.Text);
                    mevcut.Eposta = NullIfEmpty(txtEposta.Text);
                    mevcut.WebsiteUrl = NullIfEmpty(txtWeb.Text);
                    mevcut.KurulusYili = int.TryParse(txtKurulus.Text, out var ky) ? ky : null;
                    mevcut.YayineviTipi = NullIfEmpty(txtTip.Text);
                    mevcut.VergiNo = NullIfEmpty(txtVergi.Text);
                    mevcut.YetkiliKisi = NullIfEmpty(txtYetkili.Text);
                    mevcut.Adres = NullIfEmpty(txtAdres.Text);
                    mevcut.Durum = NullIfEmpty(txtDurum.Text);
                    var res = _yayineviService.Update(mevcut);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Silinecek yayınevini seçin."); return; }
                    if (MessageBox.Show("Seçili yayınevini silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var res = _yayineviService.Delete(id);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                Clear
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formPanel, searchBar });
            Reload();
            return page;
        }

        private TabPage CreateKategoriTab()
        {
            var page = new TabPage("Kategoriler");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "Kategori adı veya sınıflama kodu ara...", Width = 240 };
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var txtAd = new TextBox { Width = 170 };
            var cmbUst = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
            var txtSistem = new TextBox { Text = "Dewey", Width = 100 };
            var txtKod = new TextBox { Width = 100 };
            var txtRenk = new TextBox { Width = 90 };
            var txtSira = new TextBox { Text = "0", Width = 65 };
            var txtDurum = new TextBox { Text = "Aktif", Width = 90 };
            var txtAciklama = new TextBox { Width = 200 };

            void Reload(string? filter = null)
            {
                var tum = _kategoriService.GetAll();
                var ustList = new List<LookupItem> { new LookupItem { Id = null, Label = "(Üst Kategori Yok)" } };
                ustList.AddRange(tum.Select(k => new LookupItem { Id = k.KategoriId, Label = $"{k.KategoriId} - {k.Ad}" }));
                cmbUst.DataSource = ustList;
                cmbUst.DisplayMember = "Label";
                cmbUst.ValueMember = "Id";

                var q = tum.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(k =>
                        k.Ad.ToLowerInvariant().Contains(f) ||
                        (k.SiniflamaKodu != null && k.SiniflamaKodu.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Select(k => new
                {
                    k.KategoriId, k.Ad, k.UstKategoriId, k.SiniflamaSistemi, k.SiniflamaKodu,
                    k.RenkKodu, k.SiraNo, k.Durum, k.Aciklama
                }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtAd.Clear(); cmbUst.SelectedIndex = 0; txtSistem.Text = "Dewey";
                txtKod.Clear(); txtRenk.Clear(); txtSira.Text = "0"; txtDurum.Text = "Aktif"; txtAciklama.Clear();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["KategoriId"].Value?.ToString() ?? "";
                txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
                if (row.Cells["UstKategoriId"].Value is int uid) cmbUst.SelectedValue = uid;
                else cmbUst.SelectedIndex = 0;
                txtSistem.Text = row.Cells["SiniflamaSistemi"].Value?.ToString() ?? "Dewey";
                txtKod.Text = row.Cells["SiniflamaKodu"].Value?.ToString() ?? "";
                txtRenk.Text = row.Cells["RenkKodu"].Value?.ToString() ?? "";
                txtSira.Text = row.Cells["SiraNo"].Value?.ToString() ?? "0";
                txtDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Aktif";
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            };

            var searchBar = BuildSearchBar(txtAra, () => Reload(txtAra.Text), () => { txtAra.Clear(); Reload(); });
            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 125, AutoScroll = true, Padding = new Padding(0, 6, 0, 6) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("kategori_id", txtId), Labeled("ad *", txtAd), Labeled("ust_kategori_id", cmbUst),
                Labeled("siniflama_sistemi", txtSistem), Labeled("siniflama_kodu", txtKod), Labeled("renk_kodu", txtRenk),
                Labeled("sira_no", txtSira), Labeled("durum", txtDurum), Labeled("aciklama", txtAciklama)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    var res = _kategoriService.Create(new Kategori
                    {
                        Ad = txtAd.Text.Trim(),
                        UstKategoriId = cmbUst.SelectedValue as int?,
                        SiniflamaSistemi = NullIfEmpty(txtSistem.Text) ?? "Dewey",
                        SiniflamaKodu = NullIfEmpty(txtKod.Text),
                        RenkKodu = NullIfEmpty(txtRenk.Text),
                        SiraNo = int.TryParse(txtSira.Text, out var sn) ? sn : 0,
                        Durum = NullIfEmpty(txtDurum.Text) ?? "Aktif",
                        Aciklama = NullIfEmpty(txtAciklama.Text)
                    });
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek kategoriyi seçin."); return; }
                    var mevcut = _kategoriService.GetById(id);
                    if (mevcut == null) return;
                    var ustId = cmbUst.SelectedValue as int?;
                    if (ustId == id) { MessageBox.Show("Bir kategori kendisinin üst kategorisi olamaz."); return; }
                    mevcut.Ad = txtAd.Text.Trim();
                    mevcut.UstKategoriId = ustId;
                    mevcut.SiniflamaSistemi = NullIfEmpty(txtSistem.Text);
                    mevcut.SiniflamaKodu = NullIfEmpty(txtKod.Text);
                    mevcut.RenkKodu = NullIfEmpty(txtRenk.Text);
                    mevcut.SiraNo = int.TryParse(txtSira.Text, out var sn) ? sn : 0;
                    mevcut.Durum = NullIfEmpty(txtDurum.Text);
                    mevcut.Aciklama = NullIfEmpty(txtAciklama.Text);
                    var res = _kategoriService.Update(mevcut);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Silinecek kategoriyi seçin."); return; }
                    if (MessageBox.Show("Seçili kategoriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var res = _kategoriService.Delete(id);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                Clear
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formPanel, searchBar });
            Reload();
            return page;
        }

        private TabPage CreateKonuTab()
        {
            var page = new TabPage("Konular");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "Konu adı veya konu kodu ara...", Width = 240 };
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var txtAdi = new TextBox { Width = 180 };
            var txtKod = new TextBox { Width = 110 };
            var cmbUst = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
            var chkAnaKonu = new CheckBox { Text = "Ana Konu", Width = 100 };
            var txtDurum = new TextBox { Text = "Aktif", Width = 90 };
            var txtAciklama = new TextBox { Width = 210 };

            void Reload(string? filter = null)
            {
                var tum = _konuService.GetAll();
                var ustList = new List<LookupItem> { new LookupItem { Id = null, Label = "(Üst Konu Yok)" } };
                ustList.AddRange(tum.Select(k => new LookupItem { Id = k.KonuId, Label = $"{k.KonuId} - {k.KonuAdi}" }));
                cmbUst.DataSource = ustList;
                cmbUst.DisplayMember = "Label";
                cmbUst.ValueMember = "Id";

                var q = tum.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(k =>
                        k.KonuAdi.ToLowerInvariant().Contains(f) ||
                        (k.KonuKodu != null && k.KonuKodu.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Select(k => new
                {
                    k.KonuId, k.KonuAdi, k.KonuKodu, k.UstKonuId, k.AnaKonuMu, k.Durum, k.Aciklama
                }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtAdi.Clear(); txtKod.Clear(); cmbUst.SelectedIndex = 0;
                chkAnaKonu.Checked = false; txtDurum.Text = "Aktif"; txtAciklama.Clear();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["KonuId"].Value?.ToString() ?? "";
                txtAdi.Text = row.Cells["KonuAdi"].Value?.ToString() ?? "";
                txtKod.Text = row.Cells["KonuKodu"].Value?.ToString() ?? "";
                if (row.Cells["UstKonuId"].Value is int uid) cmbUst.SelectedValue = uid;
                else cmbUst.SelectedIndex = 0;
                chkAnaKonu.Checked = row.Cells["AnaKonuMu"].Value is bool b && b;
                txtDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Aktif";
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            };

            var searchBar = BuildSearchBar(txtAra, () => Reload(txtAra.Text), () => { txtAra.Clear(); Reload(); });
            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120, AutoScroll = true, Padding = new Padding(0, 6, 0, 6) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("konu_id", txtId), Labeled("konu_adi *", txtAdi), Labeled("konu_kodu", txtKod),
                Labeled("ust_konu_id", cmbUst), Labeled("ana_konu_mu", chkAnaKonu),
                Labeled("durum", txtDurum), Labeled("aciklama", txtAciklama)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    var res = _konuService.Create(new Konu
                    {
                        KonuAdi = txtAdi.Text.Trim(),
                        KonuKodu = NullIfEmpty(txtKod.Text),
                        UstKonuId = cmbUst.SelectedValue as int?,
                        AnaKonuMu = chkAnaKonu.Checked,
                        Durum = NullIfEmpty(txtDurum.Text) ?? "Aktif",
                        Aciklama = NullIfEmpty(txtAciklama.Text)
                    });
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek konuyu seçin."); return; }
                    var mevcut = _konuService.GetById(id);
                    if (mevcut == null) return;
                    var ustId = cmbUst.SelectedValue as int?;
                    if (ustId == id) { MessageBox.Show("Bir konu kendisinin üst konusu olamaz."); return; }
                    mevcut.KonuAdi = txtAdi.Text.Trim();
                    mevcut.KonuKodu = NullIfEmpty(txtKod.Text);
                    mevcut.UstKonuId = ustId;
                    mevcut.AnaKonuMu = chkAnaKonu.Checked;
                    mevcut.Durum = NullIfEmpty(txtDurum.Text);
                    mevcut.Aciklama = NullIfEmpty(txtAciklama.Text);
                    var res = _konuService.Update(mevcut);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Silinecek konuyu seçin."); return; }
                    if (MessageBox.Show("Seçili konuyu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var res = _konuService.Delete(id);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                Clear
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formPanel, searchBar });
            Reload();
            return page;
        }

        private TabPage CreateAnahtarKelimeTab()
        {
            var page = new TabPage("Anahtar Kelimeler");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "Anahtar kelime veya tip ara...", Width = 240 };
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var txtMetin = new TextBox { Width = 200 };
            var txtTip = new TextBox { Width = 120 };
            var txtSayi = new TextBox { Text = "0", Width = 80 };
            var txtDurum = new TextBox { Text = "Aktif", Width = 90 };

            void Reload(string? filter = null)
            {
                var q = _anahtarService.GetAll().AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(a =>
                        a.KelimeMetni.ToLowerInvariant().Contains(f) ||
                        (a.KelimeTipi != null && a.KelimeTipi.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Select(a => new
                {
                    a.AnahtarKelimeId, a.KelimeMetni, a.KelimeTipi, a.KullanimSayisi, a.Durum, a.OlusturulmaTarihi
                }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtMetin.Clear(); txtTip.Clear(); txtSayi.Text = "0"; txtDurum.Text = "Aktif";
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["AnahtarKelimeId"].Value?.ToString() ?? "";
                txtMetin.Text = row.Cells["KelimeMetni"].Value?.ToString() ?? "";
                txtTip.Text = row.Cells["KelimeTipi"].Value?.ToString() ?? "";
                txtSayi.Text = row.Cells["KullanimSayisi"].Value?.ToString() ?? "0";
                txtDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Aktif";
            };

            var searchBar = BuildSearchBar(txtAra, () => Reload(txtAra.Text), () => { txtAra.Clear(); Reload(); });
            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 80, AutoScroll = true, Padding = new Padding(0, 6, 0, 6) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("anahtarkelime_id", txtId), Labeled("kelime_metni *", txtMetin),
                Labeled("kelime_tipi", txtTip), Labeled("kullanim_sayisi", txtSayi), Labeled("durum", txtDurum)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    var res = _anahtarService.Create(new AnahtarKelime
                    {
                        KelimeMetni = txtMetin.Text.Trim(),
                        KelimeTipi = NullIfEmpty(txtTip.Text),
                        KullanimSayisi = int.TryParse(txtSayi.Text, out var ks) ? ks : 0,
                        Durum = NullIfEmpty(txtDurum.Text) ?? "Aktif"
                    });
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek anahtar kelimeyi seçin."); return; }
                    var mevcut = _anahtarService.GetById(id);
                    if (mevcut == null) return;
                    mevcut.KelimeMetni = txtMetin.Text.Trim();
                    mevcut.KelimeTipi = NullIfEmpty(txtTip.Text);
                    mevcut.KullanimSayisi = int.TryParse(txtSayi.Text, out var ks) ? ks : 0;
                    mevcut.Durum = NullIfEmpty(txtDurum.Text);
                    var res = _anahtarService.Update(mevcut);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Silinecek anahtar kelimeyi seçin."); return; }
                    if (MessageBox.Show("Seçili anahtar kelimeyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var res = _anahtarService.Delete(id);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                Clear
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formPanel, searchBar });
            Reload();
            return page;
        }

        private TabPage CreateKonumTab()
        {
            var page = new TabPage("Raf Konumları");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "Bina, bölüm veya konum kodu ara...", Width = 240 };
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var txtBina = new TextBox { Width = 120 };
            var txtKat = new TextBox { Width = 65 };
            var txtBolum = new TextBox { Width = 130 };
            var txtRaf = new TextBox { Width = 80 };
            var txtSira = new TextBox { Width = 80 };
            var txtKod = new TextBox { Width = 110 };
            var txtKapasite = new TextBox { Text = "100", Width = 75 };
            var txtMevcut = new TextBox { Text = "0", Width = 75 };
            var txtDurum = new TextBox { Text = "Aktif", Width = 90 };
            var txtTanim = new TextBox { Width = 180 };

            void Reload(string? filter = null)
            {
                var q = _konumService.GetAll().AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(k =>
                        k.Bina.ToLowerInvariant().Contains(f) ||
                        (k.Bolum != null && k.Bolum.ToLowerInvariant().Contains(f)) ||
                        (k.KonumKodu != null && k.KonumKodu.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Select(k => new
                {
                    k.KonumId, k.Bina, k.Kat, k.Bolum, k.RafNo, k.SiraNo,
                    k.KonumKodu, k.Kapasite, k.MevcutAdet, k.Durum, k.KonumTanimi
                }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtBina.Clear(); txtKat.Clear(); txtBolum.Clear(); txtRaf.Clear();
                txtSira.Clear(); txtKod.Clear(); txtKapasite.Text = "100"; txtMevcut.Text = "0";
                txtDurum.Text = "Aktif"; txtTanim.Clear();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["KonumId"].Value?.ToString() ?? "";
                txtBina.Text = row.Cells["Bina"].Value?.ToString() ?? "";
                txtKat.Text = row.Cells["Kat"].Value?.ToString() ?? "";
                txtBolum.Text = row.Cells["Bolum"].Value?.ToString() ?? "";
                txtRaf.Text = row.Cells["RafNo"].Value?.ToString() ?? "";
                txtSira.Text = row.Cells["SiraNo"].Value?.ToString() ?? "";
                txtKod.Text = row.Cells["KonumKodu"].Value?.ToString() ?? "";
                txtKapasite.Text = row.Cells["Kapasite"].Value?.ToString() ?? "100";
                txtMevcut.Text = row.Cells["MevcutAdet"].Value?.ToString() ?? "0";
                txtDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Aktif";
                txtTanim.Text = row.Cells["KonumTanimi"].Value?.ToString() ?? "";
            };

            var searchBar = BuildSearchBar(txtAra, () => Reload(txtAra.Text), () => { txtAra.Clear(); Reload(); });
            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 125, AutoScroll = true, Padding = new Padding(0, 6, 0, 6) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("konum_id", txtId), Labeled("bina *", txtBina), Labeled("kat", txtKat),
                Labeled("bolum", txtBolum), Labeled("raf_no", txtRaf), Labeled("sira_no", txtSira),
                Labeled("konum_kodu", txtKod), Labeled("kapasite", txtKapasite), Labeled("mevcut_adet", txtMevcut),
                Labeled("durum", txtDurum), Labeled("konum_tanimi", txtTanim)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    var res = _konumService.Create(new Konum
                    {
                        Bina = txtBina.Text.Trim(),
                        Kat = int.TryParse(txtKat.Text, out var kt) ? kt : null,
                        Bolum = NullIfEmpty(txtBolum.Text),
                        RafNo = NullIfEmpty(txtRaf.Text),
                        SiraNo = NullIfEmpty(txtSira.Text),
                        KonumKodu = NullIfEmpty(txtKod.Text),
                        Kapasite = int.TryParse(txtKapasite.Text, out var kp) ? kp : 100,
                        MevcutAdet = int.TryParse(txtMevcut.Text, out var ma) ? ma : 0,
                        Durum = NullIfEmpty(txtDurum.Text) ?? "Aktif",
                        KonumTanimi = NullIfEmpty(txtTanim.Text)
                    });
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek konumu seçin."); return; }
                    var mevcut = _konumService.GetById(id);
                    if (mevcut == null) return;
                    mevcut.Bina = txtBina.Text.Trim();
                    mevcut.Kat = int.TryParse(txtKat.Text, out var kt) ? kt : null;
                    mevcut.Bolum = NullIfEmpty(txtBolum.Text);
                    mevcut.RafNo = NullIfEmpty(txtRaf.Text);
                    mevcut.SiraNo = NullIfEmpty(txtSira.Text);
                    mevcut.KonumKodu = NullIfEmpty(txtKod.Text);
                    mevcut.Kapasite = int.TryParse(txtKapasite.Text, out var kp) ? kp : 100;
                    mevcut.MevcutAdet = int.TryParse(txtMevcut.Text, out var ma) ? ma : 0;
                    mevcut.Durum = NullIfEmpty(txtDurum.Text);
                    mevcut.KonumTanimi = NullIfEmpty(txtTanim.Text);
                    var res = _konumService.Update(mevcut);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Silinecek konumu seçin."); return; }
                    if (MessageBox.Show("Seçili raf konumunu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var res = _konumService.Delete(id);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                Clear
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formPanel, searchBar });
            Reload();
            return page;
        }

        private TabPage CreateKopyaTab()
        {
            var page = new TabPage("Kitap Kopyaları");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "Barkod, envanter no veya kitap adı ara...", Width = 240 };
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var cmbKitap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var cmbKonum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
            var txtBarkod = new TextBox { Width = 140 };
            var txtEnvanter = new TextBox { Width = 120 };
            var txtEdinmeTarih = new TextBox { PlaceholderText = "yyyy-AA-gg", Width = 100 };
            var txtFiyat = new TextBox { Width = 80 };
            var txtYontem = new TextBox { Width = 110 };
            var cmbDurum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
            cmbDurum.Items.AddRange(new object[] { "Mevcut", "Ödünçte", "Bakımda", "Kayıp", "Hasarlı" });
            cmbDurum.SelectedIndex = 0;
            var txtPuan = new TextBox { Text = "100", Width = 65 };
            var txtKutuphaneKodu = new TextBox { Width = 100 };
            var txtTeminEden = new TextBox { Width = 140 };
            var chkGaranti = new CheckBox { Text = "Garantili", Width = 90 };

            void ReloadLookups()
            {
                cmbKitap.DataSource = _unitOfWork.Repository<Kitap>().GetAll()
                    .Select(k => new { k.KitapId, Etiket = $"{k.KitapId} - {k.Baslik}" }).ToList();
                cmbKitap.DisplayMember = "Etiket";
                cmbKitap.ValueMember = "KitapId";

                var konumlar = new List<LookupItem> { new LookupItem { Id = null, Label = "(Konum Atanmadı)" } };
                konumlar.AddRange(_konumService.GetAll().Select(c => new LookupItem
                {
                    Id = c.KonumId,
                    Label = $"{c.KonumId} - {c.Bina} {c.KonumKodu}".Trim()
                }));
                cmbKonum.DataSource = konumlar;
                cmbKonum.DisplayMember = "Label";
                cmbKonum.ValueMember = "Id";
            }

            void Reload(string? filter = null)
            {
                var kitapMap = _unitOfWork.Repository<Kitap>().GetAll().ToDictionary(k => k.KitapId, k => k.Baslik);
                var q = _kopyaService.GetAll().AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(k =>
                        k.Barkod.ToLowerInvariant().Contains(f) ||
                        (k.EnvanterNo != null && k.EnvanterNo.ToLowerInvariant().Contains(f)) ||
                        (kitapMap.TryGetValue(k.KitapId, out var ad) && ad.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Select(k => new
                {
                    k.KopyaId,
                    k.KitapId,
                    KitapBaslik = kitapMap.TryGetValue(k.KitapId, out var baslik) ? baslik : "—",
                    k.Barkod,
                    k.EnvanterNo,
                    k.MevcutKonumId,
                    k.KopyaDurumu,
                    k.DurumPuani,
                    k.EdinmeTarihi,
                    k.EdinmeFiyati,
                    k.EdinmeYontemi,
                    k.KutuphaneKodu,
                    k.TeminEdenKisi,
                    k.GarantisiVarMi
                }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtBarkod.Clear(); txtEnvanter.Clear(); txtEdinmeTarih.Clear();
                txtFiyat.Clear(); txtYontem.Clear(); cmbDurum.SelectedIndex = 0; txtPuan.Text = "100";
                txtKutuphaneKodu.Clear(); txtTeminEden.Clear(); chkGaranti.Checked = false;
                if (cmbKonum.Items.Count > 0) cmbKonum.SelectedIndex = 0;
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["KopyaId"].Value?.ToString() ?? "";
                if (row.Cells["KitapId"].Value is int kid) cmbKitap.SelectedValue = kid;
                if (row.Cells["MevcutKonumId"].Value is int konId) cmbKonum.SelectedValue = konId;
                else if (cmbKonum.Items.Count > 0) cmbKonum.SelectedIndex = 0;
                txtBarkod.Text = row.Cells["Barkod"].Value?.ToString() ?? "";
                txtEnvanter.Text = row.Cells["EnvanterNo"].Value?.ToString() ?? "";
                txtEdinmeTarih.Text = row.Cells["EdinmeTarihi"].Value is DateTime et ? et.ToString("yyyy-MM-dd") : "";
                txtFiyat.Text = row.Cells["EdinmeFiyati"].Value?.ToString() ?? "";
                txtYontem.Text = row.Cells["EdinmeYontemi"].Value?.ToString() ?? "";
                cmbDurum.SelectedItem = row.Cells["KopyaDurumu"].Value?.ToString() ?? "Mevcut";
                txtPuan.Text = row.Cells["DurumPuani"].Value?.ToString() ?? "100";
                txtKutuphaneKodu.Text = row.Cells["KutuphaneKodu"].Value?.ToString() ?? "";
                txtTeminEden.Text = row.Cells["TeminEdenKisi"].Value?.ToString() ?? "";
                chkGaranti.Checked = row.Cells["GarantisiVarMi"].Value is bool g && g;
            };

            var searchBar = BuildSearchBar(txtAra, () => Reload(txtAra.Text), () => { txtAra.Clear(); ReloadLookups(); Reload(); });
            var formPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 135, AutoScroll = true, Padding = new Padding(0, 6, 0, 6) };
            formPanel.Controls.AddRange(new Control[]
            {
                Labeled("kopya_id", txtId), Labeled("kitap_id *", cmbKitap), Labeled("mevcut_konum_id", cmbKonum),
                Labeled("barkod *", txtBarkod), Labeled("envanter_no", txtEnvanter), Labeled("edinme_tarihi", txtEdinmeTarih),
                Labeled("edinme_fiyati", txtFiyat), Labeled("edinme_yontemi", txtYontem), Labeled("kopya_durumu", cmbDurum),
                Labeled("durum_puani", txtPuan), Labeled("kutuphane_kodu", txtKutuphaneKodu),
                Labeled("temin_eden_kisi", txtTeminEden), Labeled("garantisi_var_mi", chkGaranti)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    if (cmbKitap.SelectedValue is not int kitapId) { MessageBox.Show("Lütfen geçerli bir kitap seçin."); return; }
                    var res = _kopyaService.Create(new KitapKopyasi
                    {
                        KitapId = kitapId,
                        MevcutKonumId = cmbKonum.SelectedValue as int?,
                        Barkod = txtBarkod.Text.Trim(),
                        EnvanterNo = NullIfEmpty(txtEnvanter.Text),
                        EdinmeTarihi = ParseDate(txtEdinmeTarih.Text) ?? DateTime.Today,
                        EdinmeFiyati = decimal.TryParse(txtFiyat.Text, out var f) ? f : null,
                        EdinmeYontemi = NullIfEmpty(txtYontem.Text),
                        KopyaDurumu = cmbDurum.SelectedItem?.ToString() ?? "Mevcut",
                        DurumPuani = int.TryParse(txtPuan.Text, out var dp) ? dp : 100,
                        KutuphaneKodu = NullIfEmpty(txtKutuphaneKodu.Text),
                        TeminEdenKisi = NullIfEmpty(txtTeminEden.Text),
                        GarantisiVarMi = chkGaranti.Checked
                    });
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek kopyayı seçin."); return; }
                    var mevcut = _kopyaService.GetById(id);
                    if (mevcut == null || cmbKitap.SelectedValue is not int kitapId) return;
                    mevcut.KitapId = kitapId;
                    mevcut.MevcutKonumId = cmbKonum.SelectedValue as int?;
                    mevcut.Barkod = txtBarkod.Text.Trim();
                    mevcut.EnvanterNo = NullIfEmpty(txtEnvanter.Text);
                    mevcut.EdinmeTarihi = ParseDate(txtEdinmeTarih.Text);
                    mevcut.EdinmeFiyati = decimal.TryParse(txtFiyat.Text, out var f) ? f : null;
                    mevcut.EdinmeYontemi = NullIfEmpty(txtYontem.Text);
                    mevcut.KopyaDurumu = cmbDurum.SelectedItem?.ToString();
                    mevcut.DurumPuani = int.TryParse(txtPuan.Text, out var dp) ? dp : 100;
                    mevcut.KutuphaneKodu = NullIfEmpty(txtKutuphaneKodu.Text);
                    mevcut.TeminEdenKisi = NullIfEmpty(txtTeminEden.Text);
                    mevcut.GarantisiVarMi = chkGaranti.Checked;
                    var res = _kopyaService.Update(mevcut);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Silinecek kopyayı seçin."); return; }
                    if (MessageBox.Show("Seçili kopyayı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var res = _kopyaService.Delete(id);
                    MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı");
                    if (res.Success) { Clear(); Reload(txtAra.Text); }
                },
                Clear
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formPanel, searchBar });
            ReloadLookups();
            Reload();
            return page;
        }

        private static DataGridView CreateGrid() => new()
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly = true
        };

        private static FlowLayoutPanel BuildSearchBar(TextBox txtAra, Action onAra, Action onTumu)
        {
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
            var btnAra = new Button { Text = "Ara", Width = 80 };
            btnAra.Click += (_, _) => onAra();
            var btnTumu = new Button { Text = "Tümünü Göster", Width = 110 };
            btnTumu.Click += (_, _) => onTumu();
            bar.Controls.AddRange(new Control[] { txtAra, btnAra, btnTumu });
            return bar;
        }

        private static FlowLayoutPanel BuildCrudBar(Action onEkle, Action onGuncelle, Action onSil, Action onTemizle)
        {
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            var btnEkle = new Button { Text = "Ekle", Width = 95, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnGuncelle = new Button { Text = "Güncelle", Width = 95, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 95, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnTemizle = new Button { Text = "Temizle", Width = 95 };

            btnEkle.Click += (_, _) => onEkle();
            btnGuncelle.Click += (_, _) => onGuncelle();
            btnSil.Click += (_, _) => onSil();
            btnTemizle.Click += (_, _) => onTemizle();
            bar.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });
            return bar;
        }

        private static Panel Labeled(string label, Control ctrl)
        {
            var p = new Panel { Width = ctrl.Width + 10, Height = 48, Margin = new Padding(0, 0, 8, 4) };
            var lbl = new Label { Text = label, Dock = DockStyle.Top, Height = 17, Font = new Font("Segoe UI", 8F) };
            ctrl.Dock = DockStyle.Bottom;
            p.Controls.AddRange(new Control[] { ctrl, lbl });
            return p;
        }

        private static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        private static DateTime? ParseDate(string? s) => DateTime.TryParse(s, out var dt) ? dt : null;

        private sealed class LookupItem
        {
            public int? Id { get; set; }
            public string Label { get; set; } = string.Empty;
        }
    }
}
