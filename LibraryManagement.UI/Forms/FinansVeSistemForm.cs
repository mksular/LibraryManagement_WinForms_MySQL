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
    public class FinansVeSistemForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CezaOdemeService _cezaService;
        private readonly GenericService<Odeme> _odemeService;
        private readonly RezervasyonService _rezervasyonService;
        private readonly GenericService<RezervasyonKuyrugu> _kuyrukService;

        public FinansVeSistemForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _cezaService = new CezaOdemeService(unitOfWork);
            _odemeService = new GenericService<Odeme>(unitOfWork);
            _rezervasyonService = new RezervasyonService(unitOfWork);
            _kuyrukService = new GenericService<RezervasyonKuyrugu>(unitOfWork);

            Text = "Ceza, Tahsilat, Ödeme ve Rezervasyon Yönetimi";
            Padding = new Padding(14, 16, 14, 12);
            BackColor = Color.White;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(CreateCezaTab());
            tabs.TabPages.Add(CreateOdemeTab());
            tabs.TabPages.Add(CreateRezervasyonTab());
            tabs.TabPages.Add(CreateKuyrukTab());
            UiTabHelper.ApplyTabSpacing(tabs);
            Controls.Add(tabs);
        }

        private TabPage CreateCezaTab()
        {
            var page = new TabPage("Cezalar & Tahsilat / Affetme");
            var dgv = CreateGrid();
            var txtCezaId = new TextBox { ReadOnly = true, Width = 65 };
            var cmbUye = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            var cmbPersonel = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
            var txtCezaMiktar = new TextBox { Width = 95 };
            var txtSebep = new TextBox { Text = "Gecikme", Width = 120 };
            var txtOdeMiktar = new TextBox { Width = 95 };
            var cmbYontem = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
            cmbYontem.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale/EFT" });
            cmbYontem.SelectedIndex = 0;
            var txtAffetSebep = new TextBox { PlaceholderText = "Affedilme sebebi...", Width = 160 };

            void Reload()
            {
                var uyeMap = _unitOfWork.Repository<Kullanici>().GetAll().ToDictionary(u => u.KullaniciId, u => $"{u.Ad} {u.Soyad}");
                cmbUye.DataSource = uyeMap.Select(kv => new { Id = kv.Key, Ad = $"{kv.Key} - {kv.Value}" }).ToList();
                cmbUye.DisplayMember = "Ad";
                cmbUye.ValueMember = "Id";

                var personeller = new List<LookupItem> { new LookupItem { Id = null, Label = "(Personel Yok)" } };
                personeller.AddRange(_unitOfWork.Repository<Personel>().GetAll()
                    .Select(p => new LookupItem { Id = p.PersonelId, Label = $"{p.PersonelNo} - {p.Pozisyon}" }));
                cmbPersonel.DataSource = personeller;
                cmbPersonel.DisplayMember = "Label";
                cmbPersonel.ValueMember = "Id";

                dgv.DataSource = _cezaService.GetAll()
                    .OrderByDescending(c => c.CezaId)
                    .Select(c => new
                    {
                        c.CezaId,
                        c.KullaniciId,
                        UyeAdSoyad = uyeMap.TryGetValue(c.KullaniciId, out var uad) ? uad : $"#{c.KullaniciId}",
                        c.IslemId,
                        c.CezaMiktari,
                        c.GuncelBorc,
                        c.CezaSebebi,
                        c.CezaDurumu,
                        c.KesilmeTarihi,
                        c.SonOdemeTarihi,
                        c.OdemeTarihi,
                        c.AffedilmeSebebi,
                        c.HesaplamaDetayi
                    }).ToList();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtCezaId.Text = row.Cells["CezaId"].Value?.ToString() ?? "";
                if (row.Cells["KullaniciId"].Value is int uid) cmbUye.SelectedValue = uid;
                txtCezaMiktar.Text = row.Cells["CezaMiktari"].Value?.ToString() ?? "";
                txtSebep.Text = row.Cells["CezaSebebi"].Value?.ToString() ?? "";
                txtOdeMiktar.Text = row.Cells["GuncelBorc"].Value?.ToString() ?? "";
                txtAffetSebep.Text = row.Cells["AffedilmeSebebi"].Value?.ToString() ?? "";
            };

            var formBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 108, AutoScroll = true };
            formBar.Controls.AddRange(new Control[]
            {
                Labeled("ceza_id", txtCezaId), Labeled("Üye *", cmbUye), Labeled("Personel", cmbPersonel),
                Labeled("ceza_miktari *", txtCezaMiktar), Labeled("ceza_sebebi", txtSebep),
                Labeled("Ödeme Tutarı", txtOdeMiktar), Labeled("Ödeme Yöntemi", cmbYontem),
                Labeled("affedilme_sebebi", txtAffetSebep)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnCezaKes = new Button { Text = "Yeni Ceza Ekle", Width = 120, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnOde = new Button { Text = "Tahsil Et (Öde)", Width = 125, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnAffet = new Button { Text = "Cezayı Affet", Width = 115, BackColor = Color.FromArgb(217, 119, 6), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 85, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnCezaKes.Click += (_, _) =>
            {
                if (cmbUye.SelectedValue is not int uid || !decimal.TryParse(txtCezaMiktar.Text, out var miktar) || miktar <= 0)
                {
                    MessageBox.Show("Geçerli üye ve pozitif ceza miktarı giriniz.");
                    return;
                }
                var res = _cezaService.Create(new Ceza
                {
                    KullaniciId = uid,
                    CezaMiktari = miktar,
                    GuncelBorc = miktar,
                    CezaSebebi = string.IsNullOrWhiteSpace(txtSebep.Text) ? "Manuel Ceza" : txtSebep.Text.Trim(),
                    KesilmeTarihi = DateTime.Today,
                    SonOdemeTarihi = DateTime.Today.AddDays(15),
                    CezaDurumu = "Ödenmedi",
                    PersonelId = cmbPersonel.SelectedValue as int?
                });
                MessageBox.Show(res.Message);
                if (res.Success) Reload();
            };

            btnOde.Click += (_, _) =>
            {
                if (!int.TryParse(txtCezaId.Text, out var cid)) { MessageBox.Show("Tablodan bir ceza seçin."); return; }
                if (!decimal.TryParse(txtOdeMiktar.Text, out var tutar)) { MessageBox.Show("Geçerli ödeme tutarı giriniz."); return; }
                var res = _cezaService.CezaOde(cid, tutar, cmbYontem.SelectedItem?.ToString() ?? "Nakit", cmbPersonel.SelectedValue as int?);
                MessageBox.Show(res.Message);
                if (res.Success) Reload();
            };

            btnAffet.Click += (_, _) =>
            {
                if (!int.TryParse(txtCezaId.Text, out var cid)) { MessageBox.Show("Tablodan bir ceza seçin."); return; }
                var res = _cezaService.CezaAffet(cid, txtAffetSebep.Text, cmbPersonel.SelectedValue as int?);
                MessageBox.Show(res.Message);
                if (res.Success) Reload();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtCezaId.Text, out var cid)) return;
                if (MessageBox.Show("Seçili ceza kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_cezaService.Delete(cid).Message);
                Reload();
            };

            actionBar.Controls.AddRange(new Control[] { btnCezaKes, btnOde, btnAffet, btnSil });
            page.Controls.AddRange(new Control[] { dgv, actionBar, formBar });
            Reload();
            return page;
        }

        private TabPage CreateOdemeTab()
        {
            var page = new TabPage("Ödeme Geçmişi & Makbuz");
            var dgv = CreateGrid();
            var txtOdemeId = new TextBox { ReadOnly = true, Width = 65 };
            var cmbUye = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            var txtMiktar = new TextBox { Width = 95 };
            var cmbYontem = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
            cmbYontem.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale/EFT" });
            cmbYontem.SelectedIndex = 0;
            var txtFis = new TextBox { Width = 130 };
            var txtBanka = new TextBox { Width = 130 };
            var txtHesap = new TextBox { Width = 120 };
            var txtNot = new TextBox { Width = 170 };

            void Reload()
            {
                var uyeMap = _unitOfWork.Repository<Kullanici>().GetAll().ToDictionary(u => u.KullaniciId, u => $"{u.Ad} {u.Soyad}");
                cmbUye.DataSource = uyeMap.Select(kv => new { Id = kv.Key, Ad = $"{kv.Key} - {kv.Value}" }).ToList();
                cmbUye.DisplayMember = "Ad";
                cmbUye.ValueMember = "Id";

                dgv.DataSource = _odemeService.GetAll()
                    .OrderByDescending(o => o.OdemeId)
                    .Select(o => new
                    {
                        o.OdemeId,
                        o.KullaniciId,
                        UyeAdSoyad = uyeMap.TryGetValue(o.KullaniciId, out var uad) ? uad : $"#{o.KullaniciId}",
                        o.IlgiliCezaId,
                        o.OdemeMiktari,
                        o.OdemeYontemi,
                        o.FisNumarasi,
                        o.OdemeDurumu,
                        o.BankaAdi,
                        o.HesapNo,
                        o.OdemeNotu,
                        o.OdemeTarihi
                    }).ToList();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtOdemeId.Text = row.Cells["OdemeId"].Value?.ToString() ?? "";
                if (row.Cells["KullaniciId"].Value is int uid) cmbUye.SelectedValue = uid;
                txtMiktar.Text = row.Cells["OdemeMiktari"].Value?.ToString() ?? "";
                cmbYontem.SelectedItem = row.Cells["OdemeYontemi"].Value?.ToString() ?? "Nakit";
                txtFis.Text = row.Cells["FisNumarasi"].Value?.ToString() ?? "";
                txtBanka.Text = row.Cells["BankaAdi"].Value?.ToString() ?? "";
                txtHesap.Text = row.Cells["HesapNo"].Value?.ToString() ?? "";
                txtNot.Text = row.Cells["OdemeNotu"].Value?.ToString() ?? "";
            };

            var formBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 108, AutoScroll = true };
            formBar.Controls.AddRange(new Control[]
            {
                Labeled("odeme_id", txtOdemeId), Labeled("Üye *", cmbUye), Labeled("odeme_miktari *", txtMiktar),
                Labeled("odeme_yontemi", cmbYontem), Labeled("fis_numarasi", txtFis), Labeled("banka_adi", txtBanka),
                Labeled("hesap_no", txtHesap), Labeled("odeme_notu", txtNot)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnEkle = new Button { Text = "Ödeme Ekle", Width = 105, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 85, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnYenile = new Button { Text = "Yenile", Width = 85 };

            btnEkle.Click += (_, _) =>
            {
                if (cmbUye.SelectedValue is not int uid || !decimal.TryParse(txtMiktar.Text, out var miktar) || miktar <= 0)
                {
                    MessageBox.Show("Geçerli üye ve pozitif tutar giriniz.");
                    return;
                }
                var res = _odemeService.Create(new Odeme
                {
                    KullaniciId = uid,
                    OdemeMiktari = miktar,
                    OdemeYontemi = cmbYontem.SelectedItem?.ToString() ?? "Nakit",
                    FisNumarasi = string.IsNullOrWhiteSpace(txtFis.Text) ? $"FIS-{DateTime.Now:yyyyMMddHHmmss}" : txtFis.Text.Trim(),
                    BankaAdi = string.IsNullOrWhiteSpace(txtBanka.Text) ? null : txtBanka.Text.Trim(),
                    HesapNo = string.IsNullOrWhiteSpace(txtHesap.Text) ? null : txtHesap.Text.Trim(),
                    OdemeNotu = string.IsNullOrWhiteSpace(txtNot.Text) ? null : txtNot.Text.Trim(),
                    OdemeTarihi = DateTime.Now,
                    OdemeDurumu = "Tamamlandı"
                });
                MessageBox.Show(res.Message);
                if (res.Success) Reload();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtOdemeId.Text, out var oid)) return;
                if (MessageBox.Show("Seçili ödeme kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_odemeService.Delete(oid).Message);
                Reload();
            };
            btnYenile.Click += (_, _) => Reload();

            actionBar.Controls.AddRange(new Control[] { btnEkle, btnSil, btnYenile });
            page.Controls.AddRange(new Control[] { dgv, actionBar, formBar });
            Reload();
            return page;
        }

        private TabPage CreateRezervasyonTab()
        {
            var page = new TabPage("Rezervasyonlar");
            var dgv = CreateGrid();
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var cmbUye = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
            var cmbKitap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
            var numGun = new NumericUpDown { Minimum = 1, Maximum = 30, Value = 3, Width = 70 };
            var cmbDurum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
            cmbDurum.Items.AddRange(new object[] { "Beklemede", "Hazır", "Teslim Edildi", "İptal Edildi", "Süresi Doldu" });
            cmbDurum.SelectedIndex = 0;
            var txtNot = new TextBox { Width = 180 };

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

                dgv.DataSource = _rezervasyonService.GetAll()
                    .OrderByDescending(r => r.RezervasyonId)
                    .Select(r => new
                    {
                        r.RezervasyonId,
                        r.KullaniciId,
                        UyeAdSoyad = uyeMap.TryGetValue(r.KullaniciId, out var ua) ? ua : $"#{r.KullaniciId}",
                        r.KitapId,
                        KitapBaslik = kitapMap.TryGetValue(r.KitapId, out var ka) ? ka : $"#{r.KitapId}",
                        r.RezervasyonTarihi,
                        r.SonGecerlilikTarihi,
                        r.OncelikNumarasi,
                        r.RezervasyonDurumu,
                        r.RezervasyonNotu
                    }).ToList();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["RezervasyonId"].Value?.ToString() ?? "";
                if (row.Cells["KullaniciId"].Value is int uid) cmbUye.SelectedValue = uid;
                if (row.Cells["KitapId"].Value is int kid) cmbKitap.SelectedValue = kid;
                cmbDurum.SelectedItem = row.Cells["RezervasyonDurumu"].Value?.ToString() ?? "Beklemede";
                txtNot.Text = row.Cells["RezervasyonNotu"].Value?.ToString() ?? "";
            };

            var formBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, AutoScroll = true };
            formBar.Controls.AddRange(new Control[]
            {
                Labeled("rezervasyon_id", txtId), Labeled("Üye *", cmbUye), Labeled("Kitap *", cmbKitap),
                Labeled("Geçerlilik (Gün)", numGun), Labeled("rezervasyon_durumu", cmbDurum), Labeled("rezervasyon_notu", txtNot)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var btnOlustur = new Button { Text = "Rezervasyon + Kuyruk Oluştur", Width = 195, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnGuncelle = new Button { Text = "Durum Güncelle", Width = 130, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 85, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnOlustur.Click += (_, _) =>
            {
                if (cmbUye.SelectedValue is not int uid || cmbKitap.SelectedValue is not int kid) return;
                var res = _rezervasyonService.RezervasyonOlustur(uid, kid, (int)numGun.Value, txtNot.Text.Trim());
                MessageBox.Show(res.Message);
                if (res.Success) { txtNot.Clear(); Reload(); }
            };

            btnGuncelle.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var rid)) { MessageBox.Show("Güncellenecek rezervasyonu seçin."); return; }
                var mevcut = _rezervasyonService.GetById(rid);
                if (mevcut == null) return;
                mevcut.RezervasyonDurumu = cmbDurum.SelectedItem?.ToString();
                mevcut.RezervasyonNotu = string.IsNullOrWhiteSpace(txtNot.Text) ? null : txtNot.Text.Trim();
                MessageBox.Show(_rezervasyonService.Update(mevcut).Message);
                Reload();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var rid)) return;
                if (MessageBox.Show("Seçili rezervasyon silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_rezervasyonService.Delete(rid).Message);
                Reload();
            };

            actionBar.Controls.AddRange(new Control[] { btnOlustur, btnGuncelle, btnSil });
            page.Controls.AddRange(new Control[] { dgv, actionBar, formBar });
            Reload();
            return page;
        }

        private TabPage CreateKuyrukTab()
        {
            var page = new TabPage("Rezervasyon Kuyruğu");
            var dgv = CreateGrid();
            var txtId = new TextBox { ReadOnly = true, Width = 65 };
            var cmbDurum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
            cmbDurum.Items.AddRange(new object[] { "Sırada", "Bildirildi", "Tamamlandı", "İptal Edildi" });
            cmbDurum.SelectedIndex = 0;
            var txtIptalSebep = new TextBox { Width = 200 };
            var btnGuncelle = new Button { Text = "Kuyruk Güncelle", Width = 130, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Kuyruktan Sil", Width = 115, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            void Reload()
            {
                var uyeMap = _unitOfWork.Repository<Kullanici>().GetAll().ToDictionary(u => u.KullaniciId, u => $"{u.Ad} {u.Soyad}");
                var kitapMap = _unitOfWork.Repository<Kitap>().GetAll().ToDictionary(k => k.KitapId, k => k.Baslik);
                dgv.DataSource = _kuyrukService.GetAll()
                    .OrderBy(k => k.KitapId).ThenBy(k => k.KuyrukPozisyonu)
                    .Select(k => new
                    {
                        k.KuyrukId,
                        KitapBaslik = kitapMap.TryGetValue(k.KitapId, out var ka) ? ka : $"#{k.KitapId}",
                        UyeAdSoyad = uyeMap.TryGetValue(k.KullaniciId, out var ua) ? ua : $"#{k.KullaniciId}",
                        k.KuyrukPozisyonu,
                        k.KuyrugaKatilmaTarihi,
                        k.TahminiUlasimTarihi,
                        k.Durum,
                        k.IptalTarihi,
                        k.IptalSebebi
                    }).ToList();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["KuyrukId"].Value?.ToString() ?? "";
                cmbDurum.SelectedItem = row.Cells["Durum"].Value?.ToString() ?? "Sırada";
                txtIptalSebep.Text = row.Cells["IptalSebebi"].Value?.ToString() ?? "";
            };

            btnGuncelle.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var id)) return;
                var k = _kuyrukService.GetById(id);
                if (k == null) return;
                k.Durum = cmbDurum.SelectedItem?.ToString();
                if (k.Durum == "İptal Edildi")
                {
                    k.IptalTarihi ??= DateTime.Now;
                    k.IptalSebebi = string.IsNullOrWhiteSpace(txtIptalSebep.Text) ? "Kullanıcı İptali" : txtIptalSebep.Text.Trim();
                }
                MessageBox.Show(_kuyrukService.Update(k).Message);
                Reload();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var id)) return;
                if (MessageBox.Show("Kuyruk kaydı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_kuyrukService.Delete(id).Message);
                Reload();
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58 };
            bar.Controls.AddRange(new Control[]
            {
                Labeled("kuyruk_id", txtId), Labeled("durum", cmbDurum), Labeled("iptal_sebebi", txtIptalSebep),
                btnGuncelle, btnSil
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
