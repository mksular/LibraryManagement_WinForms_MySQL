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
    public class EtkilesimForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IncelemeService _incelemeService;
        private readonly OkumaListesiService _listeService;
        private readonly GenericService<OkumaListesiKitap> _listeKitapService;
        private readonly GenericService<BildirimSablonu> _sablonService;
        private readonly GenericService<Bildirim> _bildirimService;
        private readonly GenericService<AramaGecmisi> _aramaService;

        public EtkilesimForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _incelemeService = new IncelemeService(unitOfWork);
            _listeService = new OkumaListesiService(unitOfWork);
            _listeKitapService = new GenericService<OkumaListesiKitap>(unitOfWork);
            _sablonService = new GenericService<BildirimSablonu>(unitOfWork);
            _bildirimService = new GenericService<Bildirim>(unitOfWork);
            _aramaService = new GenericService<AramaGecmisi>(unitOfWork);

            Text = "Üye Etkileşimi, Okuma Listeleri, Bildirim ve Arama Geçmişi";
            Padding = new Padding(14, 16, 14, 12);
            BackColor = Color.White;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildIncelemeTab());
            tabs.TabPages.Add(BuildOkumaListesiTab());
            tabs.TabPages.Add(BuildSablonTab());
            tabs.TabPages.Add(BuildBildirimTab());
            tabs.TabPages.Add(BuildAramaGecmisiTab());
            UiTabHelper.ApplyTabSpacing(tabs);
            Controls.Add(tabs);
        }

        private TabPage BuildIncelemeTab()
        {
            var page = new TabPage("Kitap İncelemeleri");
            var dgv = CreateGrid();
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var cmbUye = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            var cmbKitap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var numPuan = new NumericUpDown { Minimum = 1, Maximum = 5, Value = 5, Width = 65 };
            var cmbDurum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
            cmbDurum.Items.AddRange(new object[] { "Onaylandı", "Beklemede", "Reddedildi" });
            cmbDurum.SelectedIndex = 0;
            var txtMetin = new TextBox { Width = 220 };
            var txtEditorNot = new TextBox { Width = 160 };

            void Reload()
            {
                var uyeMap = _unitOfWork.Repository<Kullanici>().GetAll().ToDictionary(u => u.KullaniciId, u => $"{u.Ad} {u.Soyad}");
                var kitapMap = _unitOfWork.Repository<Kitap>().GetAll().ToDictionary(k => k.KitapId, k => k.Baslik);

                cmbUye.DataSource = uyeMap.Select(kv => new { Id = kv.Key, Ad = $"{kv.Key} - {kv.Value}" }).ToList();
                cmbUye.DisplayMember = "Ad";
                cmbUye.ValueMember = "Id";

                cmbKitap.DataSource = kitapMap.Select(kv => new { Id = kv.Key, Ad = $"{kv.Key} - {kv.Value}" }).ToList();
                cmbKitap.DisplayMember = "Ad";
                cmbKitap.ValueMember = "Id";

                dgv.DataSource = _incelemeService.GetAll()
                    .OrderByDescending(i => i.IncelemeId)
                    .Select(i => new
                    {
                        i.IncelemeId,
                        i.KullaniciId,
                        UyeAdSoyad = uyeMap.TryGetValue(i.KullaniciId, out var ua) ? ua : $"#{i.KullaniciId}",
                        i.KitapId,
                        KitapBaslik = kitapMap.TryGetValue(i.KitapId, out var ka) ? ka : $"#{i.KitapId}",
                        i.Puan,
                        i.IncelemeDurumu,
                        i.FaydaliOySayisi,
                        i.IncelemeMetni,
                        i.EditorNotu,
                        i.IncelemeTarihi
                    }).ToList();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["IncelemeId"].Value?.ToString() ?? "";
                if (row.Cells["KullaniciId"].Value is int uid) cmbUye.SelectedValue = uid;
                if (row.Cells["KitapId"].Value is int kid) cmbKitap.SelectedValue = kid;
                if (row.Cells["Puan"].Value is int p && p >= 1 && p <= 5) numPuan.Value = p;
                cmbDurum.SelectedItem = row.Cells["IncelemeDurumu"].Value?.ToString() ?? "Onaylandı";
                txtMetin.Text = row.Cells["IncelemeMetni"].Value?.ToString() ?? "";
                txtEditorNot.Text = row.Cells["EditorNotu"].Value?.ToString() ?? "";
            };

            var formBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 105, AutoScroll = true };
            formBar.Controls.AddRange(new Control[]
            {
                Labeled("inceleme_id", txtId), Labeled("Üye *", cmbUye), Labeled("Kitap *", cmbKitap),
                Labeled("puan (1-5)", numPuan), Labeled("inceleme_durumu", cmbDurum),
                Labeled("inceleme_metni", txtMetin), Labeled("editor_notu", txtEditorNot)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    if (cmbUye.SelectedValue is not int uid || cmbKitap.SelectedValue is not int kid) return;
                    var res = _incelemeService.Create(new KitapIncelemesi
                    {
                        KullaniciId = uid,
                        KitapId = kid,
                        Puan = (int)numPuan.Value,
                        IncelemeDurumu = cmbDurum.SelectedItem?.ToString() ?? "Onaylandı",
                        IncelemeMetni = string.IsNullOrWhiteSpace(txtMetin.Text) ? null : txtMetin.Text.Trim(),
                        EditorNotu = string.IsNullOrWhiteSpace(txtEditorNot.Text) ? null : txtEditorNot.Text.Trim()
                    });
                    MessageBox.Show(res.Message);
                    if (res.Success) { txtId.Clear(); txtMetin.Clear(); txtEditorNot.Clear(); Reload(); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) return;
                    var mevcut = _incelemeService.GetById(id);
                    if (mevcut == null || cmbUye.SelectedValue is not int uid || cmbKitap.SelectedValue is not int kid) return;
                    mevcut.KullaniciId = uid;
                    mevcut.KitapId = kid;
                    mevcut.Puan = (int)numPuan.Value;
                    mevcut.IncelemeDurumu = cmbDurum.SelectedItem?.ToString();
                    mevcut.IncelemeMetni = string.IsNullOrWhiteSpace(txtMetin.Text) ? null : txtMetin.Text.Trim();
                    mevcut.EditorNotu = string.IsNullOrWhiteSpace(txtEditorNot.Text) ? null : txtEditorNot.Text.Trim();
                    mevcut.SonDuzenlemeTarihi = DateTime.Now;
                    MessageBox.Show(_incelemeService.Update(mevcut).Message);
                    Reload();
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) return;
                    if (MessageBox.Show("Seçili inceleme silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    MessageBox.Show(_incelemeService.Delete(id).Message);
                    txtId.Clear();
                    Reload();
                },
                () => { txtId.Clear(); txtMetin.Clear(); txtEditorNot.Clear(); }
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formBar });
            Reload();
            return page;
        }

        private TabPage BuildOkumaListesiTab()
        {
            var page = new TabPage("Okuma Listeleri & Kitaplar");
            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            var pnlUst = new Panel { Dock = DockStyle.Fill };
            var pnlAlt = new Panel { Dock = DockStyle.Fill };

            // Upper: OkumaListesi CRUD
            var dgvListe = CreateGrid();
            var txtListeId = new TextBox { ReadOnly = true, Width = 60 };
            var cmbUye = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
            var txtListeAdi = new TextBox { Width = 180 };
            var cmbGizlilik = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
            cmbGizlilik.Items.AddRange(new object[] { "Özel", "Herkese Açık", "Üyelere Açık" });
            cmbGizlilik.SelectedIndex = 0;
            var txtAciklama = new TextBox { Width = 180 };

            // Lower: OkumaListesiKitap CRUD
            var dgvListeKitap = CreateGrid();
            var cmbListeSec = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var cmbKitapSec = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var numSira = new NumericUpDown { Minimum = 1, Maximum = 999, Value = 1, Width = 65 };
            var txtKitapNot = new TextBox { Width = 170 };

            void ReloadAll()
            {
                var uyeMap = _unitOfWork.Repository<Kullanici>().GetAll().ToDictionary(u => u.KullaniciId, u => $"{u.Ad} {u.Soyad}");
                var kitapMap = _unitOfWork.Repository<Kitap>().GetAll().ToDictionary(k => k.KitapId, k => k.Baslik);
                var listeler = _listeService.GetAll();
                var listeMap = listeler.ToDictionary(l => l.ListeId, l => l.ListeAdi);

                cmbUye.DataSource = uyeMap.Select(kv => new { Id = kv.Key, Ad = $"{kv.Key} - {kv.Value}" }).ToList();
                cmbUye.DisplayMember = "Ad";
                cmbUye.ValueMember = "Id";

                cmbListeSec.DataSource = listeler.Select(l => new { l.ListeId, Etiket = $"{l.ListeId} - {l.ListeAdi}" }).ToList();
                cmbListeSec.DisplayMember = "Etiket";
                cmbListeSec.ValueMember = "ListeId";

                cmbKitapSec.DataSource = kitapMap.Select(kv => new { Id = kv.Key, Ad = $"{kv.Key} - {kv.Value}" }).ToList();
                cmbKitapSec.DisplayMember = "Ad";
                cmbKitapSec.ValueMember = "Id";

                dgvListe.DataSource = listeler.Select(l => new
                {
                    l.ListeId,
                    l.KullaniciId,
                    UyeAdSoyad = uyeMap.TryGetValue(l.KullaniciId, out var ua) ? ua : $"#{l.KullaniciId}",
                    l.ListeAdi,
                    l.GizlilikAyari,
                    l.Durum,
                    l.Aciklama,
                    l.OlusturulmaTarihi
                }).ToList();

                dgvListeKitap.DataSource = _listeKitapService.GetAll().Select(lk => new
                {
                    lk.ListeId,
                    ListeAdi = listeMap.TryGetValue(lk.ListeId, out var la) ? la : $"#{lk.ListeId}",
                    lk.KitapId,
                    KitapBaslik = kitapMap.TryGetValue(lk.KitapId, out var ka) ? ka : $"#{lk.KitapId}",
                    lk.SiraNo,
                    lk.OkunduMu,
                    lk.OkumaTarihi,
                    lk.Notlar
                }).ToList();
            }

            dgvListe.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvListe.Rows[e.RowIndex];
                txtListeId.Text = row.Cells["ListeId"].Value?.ToString() ?? "";
                if (row.Cells["KullaniciId"].Value is int uid) cmbUye.SelectedValue = uid;
                if (int.TryParse(txtListeId.Text, out var lid)) cmbListeSec.SelectedValue = lid;
                txtListeAdi.Text = row.Cells["ListeAdi"].Value?.ToString() ?? "";
                cmbGizlilik.SelectedItem = row.Cells["GizlilikAyari"].Value?.ToString() ?? "Özel";
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            };

            var barUst = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, AutoScroll = true };
            barUst.Controls.AddRange(new Control[]
            {
                Labeled("liste_id", txtListeId), Labeled("Üye *", cmbUye), Labeled("liste_adi *", txtListeAdi),
                Labeled("gizlilik_ayari", cmbGizlilik), Labeled("aciklama", txtAciklama)
            });

            var actUst = BuildCrudBar(
                () =>
                {
                    if (cmbUye.SelectedValue is not int uid || string.IsNullOrWhiteSpace(txtListeAdi.Text))
                    {
                        MessageBox.Show("Üye ve liste adı zorunludur.");
                        return;
                    }
                    var res = _listeService.Create(new OkumaListesi
                    {
                        KullaniciId = uid,
                        ListeAdi = txtListeAdi.Text.Trim(),
                        GizlilikAyari = cmbGizlilik.SelectedItem?.ToString() ?? "Özel",
                        Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim()
                    });
                    MessageBox.Show(res.Message);
                    if (res.Success) { txtListeAdi.Clear(); txtAciklama.Clear(); ReloadAll(); }
                },
                () =>
                {
                    if (!int.TryParse(txtListeId.Text, out var lid)) return;
                    var mevcut = _listeService.GetById(lid);
                    if (mevcut == null || cmbUye.SelectedValue is not int uid) return;
                    mevcut.KullaniciId = uid;
                    mevcut.ListeAdi = txtListeAdi.Text.Trim();
                    mevcut.GizlilikAyari = cmbGizlilik.SelectedItem?.ToString();
                    mevcut.Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim();
                    MessageBox.Show(_listeService.Update(mevcut).Message);
                    ReloadAll();
                },
                () =>
                {
                    if (!int.TryParse(txtListeId.Text, out var lid)) return;
                    if (MessageBox.Show("Okuma listesi silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    MessageBox.Show(_listeService.Delete(lid).Message);
                    txtListeId.Clear();
                    ReloadAll();
                },
                () => { txtListeId.Clear(); txtListeAdi.Clear(); txtAciklama.Clear(); }
            );

            pnlUst.Controls.AddRange(new Control[] { dgvListe, actUst, barUst });
            split.Controls.Add(pnlUst, 0, 0);

            var barAlt = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, AutoScroll = true };
            var btnKitapEkle = new Button { Text = "Listeye Ekle", Width = 105, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnOkundu = new Button { Text = "Okundu İşaretle", Width = 120, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnCikar = new Button { Text = "Listeden Çıkar", Width = 115, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnKitapEkle.Click += (_, _) =>
            {
                if (cmbListeSec.SelectedValue is not int lid || cmbKitapSec.SelectedValue is not int kid) return;
                var res = _listeService.ListeyeKitapEkle(lid, kid, (int)numSira.Value, txtKitapNot.Text.Trim());
                MessageBox.Show(res.Message);
                if (res.Success) { txtKitapNot.Clear(); ReloadAll(); }
            };

            btnOkundu.Click += (_, _) =>
            {
                if (dgvListeKitap.CurrentRow == null) return;
                if (!int.TryParse(dgvListeKitap.CurrentRow.Cells["ListeId"].Value?.ToString(), out var lid) ||
                    !int.TryParse(dgvListeKitap.CurrentRow.Cells["KitapId"].Value?.ToString(), out var kid)) return;
                var kayit = _listeKitapService.GetById(lid, kid);
                if (kayit == null) return;
                kayit.OkunduMu = !(kayit.OkunduMu ?? false);
                kayit.OkumaTarihi = kayit.OkunduMu == true ? DateTime.Now : null;
                MessageBox.Show(_listeKitapService.Update(kayit).Message);
                ReloadAll();
            };

            btnCikar.Click += (_, _) =>
            {
                if (dgvListeKitap.CurrentRow == null) return;
                if (!int.TryParse(dgvListeKitap.CurrentRow.Cells["ListeId"].Value?.ToString(), out var lid) ||
                    !int.TryParse(dgvListeKitap.CurrentRow.Cells["KitapId"].Value?.ToString(), out var kid)) return;
                MessageBox.Show(_listeKitapService.Delete(lid, kid).Message);
                ReloadAll();
            };

            barAlt.Controls.AddRange(new Control[]
            {
                Labeled("Okuma Listesi", cmbListeSec), Labeled("Kitap", cmbKitapSec),
                Labeled("sira_no", numSira), Labeled("notlar", txtKitapNot),
                btnKitapEkle, btnOkundu, btnCikar
            });

            pnlAlt.Controls.AddRange(new Control[] { dgvListeKitap, barAlt });
            split.Controls.Add(pnlAlt, 0, 1);
            page.Controls.Add(split);
            ReloadAll();
            return page;
        }

        private TabPage BuildSablonTab()
        {
            var page = new TabPage("Bildirim Şablonları");
            var dgv = CreateGrid();
            var txtId = new TextBox { ReadOnly = true, Width = 60 };
            var txtAd = new TextBox { Width = 170 };
            var txtKonu = new TextBox { Width = 180 };
            var txtTip = new TextBox { Text = "E-Posta", Width = 110 };
            var chkAktif = new CheckBox { Text = "Aktif", Checked = true, Width = 75 };
            var txtIcerik = new TextBox { Width = 280 };

            void Reload()
            {
                dgv.DataSource = _sablonService.GetAll().Select(s => new
                {
                    s.SablonId, s.SablonAdi, s.SablonKonu, s.BildirimTipi, s.AktifMi, s.SablonIcerik, s.GuncellenmeTarihi
                }).ToList();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["SablonId"].Value?.ToString() ?? "";
                txtAd.Text = row.Cells["SablonAdi"].Value?.ToString() ?? "";
                txtKonu.Text = row.Cells["SablonKonu"].Value?.ToString() ?? "";
                txtTip.Text = row.Cells["BildirimTipi"].Value?.ToString() ?? "E-Posta";
                chkAktif.Checked = row.Cells["AktifMi"].Value is bool a && a;
                txtIcerik.Text = row.Cells["SablonIcerik"].Value?.ToString() ?? "";
            };

            var formBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 95, AutoScroll = true };
            formBar.Controls.AddRange(new Control[]
            {
                Labeled("sablon_id", txtId), Labeled("sablon_adi *", txtAd), Labeled("sablon_konu", txtKonu),
                Labeled("bildirim_tipi", txtTip), Labeled("aktif_mi", chkAktif), Labeled("sablon_icerik *", txtIcerik)
            });

            var actionBar = BuildCrudBar(
                () =>
                {
                    if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtIcerik.Text))
                    {
                        MessageBox.Show("Şablon adı ve içeriği zorunludur.");
                        return;
                    }
                    var res = _sablonService.Create(new BildirimSablonu
                    {
                        SablonAdi = txtAd.Text.Trim(),
                        SablonKonu = string.IsNullOrWhiteSpace(txtKonu.Text) ? null : txtKonu.Text.Trim(),
                        BildirimTipi = string.IsNullOrWhiteSpace(txtTip.Text) ? "E-Posta" : txtTip.Text.Trim(),
                        AktifMi = chkAktif.Checked,
                        SablonIcerik = txtIcerik.Text.Trim()
                    });
                    MessageBox.Show(res.Message);
                    if (res.Success) { txtId.Clear(); txtAd.Clear(); txtKonu.Clear(); txtIcerik.Clear(); Reload(); }
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) return;
                    var s = _sablonService.GetById(id);
                    if (s == null) return;
                    s.SablonAdi = txtAd.Text.Trim();
                    s.SablonKonu = string.IsNullOrWhiteSpace(txtKonu.Text) ? null : txtKonu.Text.Trim();
                    s.BildirimTipi = txtTip.Text.Trim();
                    s.AktifMi = chkAktif.Checked;
                    s.SablonIcerik = txtIcerik.Text.Trim();
                    s.GuncellenmeTarihi = DateTime.Now;
                    MessageBox.Show(_sablonService.Update(s).Message);
                    Reload();
                },
                () =>
                {
                    if (!int.TryParse(txtId.Text, out var id)) return;
                    if (MessageBox.Show("Seçili şablon silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    MessageBox.Show(_sablonService.Delete(id).Message);
                    txtId.Clear();
                    Reload();
                },
                () => { txtId.Clear(); txtAd.Clear(); txtKonu.Clear(); txtIcerik.Clear(); }
            );

            page.Controls.AddRange(new Control[] { dgv, actionBar, formBar });
            Reload();
            return page;
        }

        private TabPage BuildBildirimTab()
        {
            var page = new TabPage("Bildirimler");
            var dgv = CreateGrid();
            var txtId = new TextBox { ReadOnly = true, Width = 60 };
            var cmbUye = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
            var cmbSablon = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
            var txtTip = new TextBox { Text = "Hatırlatma", Width = 110 };
            var cmbKanal = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
            cmbKanal.Items.AddRange(new object[] { "E-Posta", "SMS", "Uygulama İçi" });
            cmbKanal.SelectedIndex = 0;
            var txtBaslik = new TextBox { Width = 160 };
            var txtMesaj = new TextBox { Width = 220 };

            void Reload()
            {
                var uyeMap = _unitOfWork.Repository<Kullanici>().GetAll().ToDictionary(u => u.KullaniciId, u => $"{u.Ad} {u.Soyad}");
                cmbUye.DataSource = uyeMap.Select(kv => new { Id = kv.Key, Ad = $"{kv.Key} - {kv.Value}" }).ToList();
                cmbUye.DisplayMember = "Ad";
                cmbUye.ValueMember = "Id";

                var sablonlar = new List<LookupItem> { new LookupItem { Id = null, Label = "(Şablon Seçiniz)" } };
                sablonlar.AddRange(_sablonService.GetAll().Select(s => new LookupItem { Id = s.SablonId, Label = s.SablonAdi }));
                cmbSablon.DataSource = sablonlar;
                cmbSablon.DisplayMember = "Label";
                cmbSablon.ValueMember = "Id";

                dgv.DataSource = _bildirimService.GetAll()
                    .OrderByDescending(b => b.BildirimId)
                    .Select(b => new
                    {
                        b.BildirimId,
                        b.KullaniciId,
                        UyeAdSoyad = uyeMap.TryGetValue(b.KullaniciId, out var ua) ? ua : $"#{b.KullaniciId}",
                        b.BildirimTipi,
                        b.BildirimKanali,
                        b.Baslik,
                        b.Mesaj,
                        b.GonderimDurumu,
                        b.GonderimTarihi,
                        b.OkunmaTarihi
                    }).ToList();
            }

            cmbSablon.SelectedIndexChanged += (_, _) =>
            {
                if (cmbSablon.SelectedValue is int sid)
                {
                    var s = _sablonService.GetById(sid);
                    if (s != null)
                    {
                        txtTip.Text = s.BildirimTipi ?? "Bilgi";
                        txtBaslik.Text = s.SablonKonu ?? s.SablonAdi;
                        txtMesaj.Text = s.SablonIcerik;
                    }
                }
            };

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["BildirimId"].Value?.ToString() ?? "";
                if (row.Cells["KullaniciId"].Value is int uid) cmbUye.SelectedValue = uid;
                txtTip.Text = row.Cells["BildirimTipi"].Value?.ToString() ?? "";
                cmbKanal.SelectedItem = row.Cells["BildirimKanali"].Value?.ToString() ?? "E-Posta";
                txtBaslik.Text = row.Cells["Baslik"].Value?.ToString() ?? "";
                txtMesaj.Text = row.Cells["Mesaj"].Value?.ToString() ?? "";
            };

            var formBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 105, AutoScroll = true };
            formBar.Controls.AddRange(new Control[]
            {
                Labeled("bildirim_id", txtId), Labeled("Üye *", cmbUye), Labeled("Şablondan Doldur", cmbSablon),
                Labeled("bildirim_tipi *", txtTip), Labeled("bildirim_kanali", cmbKanal),
                Labeled("baslik", txtBaslik), Labeled("mesaj *", txtMesaj)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnGonder = new Button { Text = "Bildirim Gönder", Width = 130, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnOkundu = new Button { Text = "Okundu İşaretle", Width = 125, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 85, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnGonder.Click += (_, _) =>
            {
                if (cmbUye.SelectedValue is not int uid || string.IsNullOrWhiteSpace(txtMesaj.Text))
                {
                    MessageBox.Show("Üye ve mesaj alanı zorunludur.");
                    return;
                }
                var res = _bildirimService.Create(new Bildirim
                {
                    KullaniciId = uid,
                    BildirimTipi = string.IsNullOrWhiteSpace(txtTip.Text) ? "Bilgi" : txtTip.Text.Trim(),
                    BildirimKanali = cmbKanal.SelectedItem?.ToString() ?? "E-Posta",
                    Baslik = string.IsNullOrWhiteSpace(txtBaslik.Text) ? null : txtBaslik.Text.Trim(),
                    Mesaj = txtMesaj.Text.Trim(),
                    GonderimTarihi = DateTime.Now,
                    GonderimDurumu = "Gönderildi"
                });
                MessageBox.Show(res.Message);
                if (res.Success) { txtId.Clear(); txtBaslik.Clear(); txtMesaj.Clear(); Reload(); }
            };

            btnOkundu.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var bid)) return;
                var b = _bildirimService.GetById(bid);
                if (b == null) return;
                b.OkunmaTarihi = DateTime.Now;
                MessageBox.Show(_bildirimService.Update(b).Message);
                Reload();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var bid)) return;
                if (MessageBox.Show("Bildirim silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_bildirimService.Delete(bid).Message);
                txtId.Clear();
                Reload();
            };

            actionBar.Controls.AddRange(new Control[] { btnGonder, btnOkundu, btnSil });
            page.Controls.AddRange(new Control[] { dgv, actionBar, formBar });
            Reload();
            return page;
        }

        private TabPage BuildAramaGecmisiTab()
        {
            var page = new TabPage("Arama Geçmişi");
            var dgv = CreateGrid();
            var cmbUye = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
            var txtSorgu = new TextBox { PlaceholderText = "Arama sorgusu...", Width = 200 };
            var txtTip = new TextBox { Text = "Kitap", Width = 100 };
            var txtSonuc = new TextBox { Text = "0", Width = 70 };
            var btnEkle = new Button { Text = "Arama Kaydet", Width = 110, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Seçiliyi Sil", Width = 100, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            void Reload()
            {
                var uyeList = new List<LookupItem> { new LookupItem { Id = null, Label = "(Anonim)" } };
                uyeList.AddRange(_unitOfWork.Repository<Kullanici>().GetAll()
                    .Select(u => new LookupItem { Id = u.KullaniciId, Label = $"{u.KullaniciId} - {u.Ad} {u.Soyad}" }));
                cmbUye.DataSource = uyeList;
                cmbUye.DisplayMember = "Label";
                cmbUye.ValueMember = "Id";

                dgv.DataSource = _aramaService.GetAll()
                    .OrderByDescending(a => a.AramaId)
                    .Select(a => new
                    {
                        a.AramaId, a.KullaniciId, a.AramaSorgusu, a.AramaTipi, a.SonucSayisi, a.AramaTarihi, a.AramaFiltreleri
                    }).ToList();
            }

            btnEkle.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtSorgu.Text)) { MessageBox.Show("Arama sorgusu giriniz."); return; }
                var res = _aramaService.Create(new AramaGecmisi
                {
                    KullaniciId = cmbUye.SelectedValue as int?,
                    AramaSorgusu = txtSorgu.Text.Trim(),
                    AramaTipi = string.IsNullOrWhiteSpace(txtTip.Text) ? "Kitap" : txtTip.Text.Trim(),
                    SonucSayisi = int.TryParse(txtSonuc.Text, out var s) ? s : 0,
                    AramaTarihi = DateTime.Now
                });
                MessageBox.Show(res.Message);
                if (res.Success) { txtSorgu.Clear(); Reload(); }
            };

            btnSil.Click += (_, _) =>
            {
                if (dgv.CurrentRow == null || !int.TryParse(dgv.CurrentRow.Cells["AramaId"].Value?.ToString(), out var id)) return;
                MessageBox.Show(_aramaService.Delete(id).Message);
                Reload();
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58 };
            bar.Controls.AddRange(new Control[]
            {
                Labeled("Üye", cmbUye), Labeled("arama_sorgusu *", txtSorgu),
                Labeled("arama_tipi", txtTip), Labeled("sonuc_sayisi", txtSonuc),
                btnEkle, btnSil
            });
            page.Controls.AddRange(new Control[] { dgv, bar });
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

        private sealed class LookupItem
        {
            public int? Id { get; set; }
            public string Label { get; set; } = string.Empty;
        }
    }
}
