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
    public class RaporVeLogForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly RaporVeIstatistikService _raporService;
        private readonly GenericService<KullanimIstatistigi> _istatistikService;
        private readonly GenericService<SistemAyari> _ayarService;
        private readonly GenericService<IslemLog> _logService;
        private readonly AuthService _authService;

        public RaporVeLogForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _raporService = new RaporVeIstatistikService(unitOfWork);
            _istatistikService = new GenericService<KullanimIstatistigi>(unitOfWork);
            _ayarService = new GenericService<SistemAyari>(unitOfWork);
            _logService = new GenericService<IslemLog>(unitOfWork);
            _authService = new AuthService(unitOfWork);

            Text = "Raporlar, Kullanım İstatistikleri, Sistem Ayarları ve İşlem Logları";
            Padding = new Padding(14, 16, 14, 12);
            BackColor = Color.White;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildRaporTab());
            tabs.TabPages.Add(BuildIstatistikTab());
            tabs.TabPages.Add(BuildSistemAyariTab());
            tabs.TabPages.Add(BuildHesapTab());
            tabs.TabPages.Add(BuildLogTab());
            UiTabHelper.ApplyTabSpacing(tabs);
            Controls.Add(tabs);
        }

        private TabPage BuildRaporTab()
        {
            var page = new TabPage("Kütüphane Raporları");
            var dgv = CreateGrid();
            var cmbTip = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            cmbTip.Items.AddRange(new object[] { "Aylık Ödünç Özeti", "Envanter Durum Raporu", "Geciken İade ve Ceza Raporu", "Üye Aktivite Raporu" });
            cmbTip.SelectedIndex = 0;
            var txtAd = new TextBox { PlaceholderText = "Rapor adı (opsiyonel)", Width = 210 };
            var cmbPersonel = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
            var btnUret = new Button { Text = "Anlık Rapor Üret", Width = 140, Height = 30, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Seçili Raporu Sil", Width = 125, Height = 30, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            void Reload()
            {
                var personeller = new List<LookupItem> { new LookupItem { Id = null, Label = "(Personel Yok)" } };
                personeller.AddRange(_unitOfWork.Repository<Personel>().GetAll()
                    .Select(p => new LookupItem { Id = p.PersonelId, Label = $"{p.PersonelNo} - {p.Pozisyon}" }));
                cmbPersonel.DataSource = personeller;
                cmbPersonel.DisplayMember = "Label";
                cmbPersonel.ValueMember = "Id";

                dgv.DataSource = _raporService.GetAll()
                    .OrderByDescending(r => r.RaporId)
                    .Select(r => new
                    {
                        r.RaporId, r.RaporTipi, r.RaporAdi, r.OlusturmaTarihi,
                        r.DonemBaslangic, r.DonemBitis, r.OlusturanPersonelId,
                        r.RaporDurumu, r.IndirmeSayisi, r.RaporVerisi
                    }).ToList();
            }

            btnUret.Click += (_, _) =>
            {
                var res = _raporService.AnlikRaporUret(
                    cmbTip.SelectedItem?.ToString() ?? "Genel Rapor",
                    txtAd.Text,
                    cmbPersonel.SelectedValue as int?);
                MessageBox.Show(res.Message);
                if (res.Success) { txtAd.Clear(); Reload(); }
            };

            btnSil.Click += (_, _) =>
            {
                if (dgv.CurrentRow == null || !int.TryParse(dgv.CurrentRow.Cells["RaporId"].Value?.ToString(), out var rid)) return;
                if (MessageBox.Show("Seçili rapor silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_raporService.Delete(rid).Message);
                Reload();
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58 };
            bar.Controls.AddRange(new Control[]
            {
                Labeled("rapor_tipi", cmbTip), Labeled("rapor_adi", txtAd),
                Labeled("Oluşturan Personel", cmbPersonel), btnUret, btnSil
            });
            page.Controls.AddRange(new Control[] { dgv, bar });
            Reload();
            return page;
        }

        private TabPage BuildIstatistikTab()
        {
            var page = new TabPage("Kullanım İstatistikleri");
            var dgv = CreateGrid();
            var btnOlustur = new Button { Text = "Bugünün Kullanım İstatistiğini Oluştur", Width = 250, Height = 32, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Seçiliyi Sil", Width = 105, Height = 32, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            void Reload()
            {
                dgv.DataSource = _istatistikService.GetAll()
                    .OrderByDescending(i => i.IstatistikId)
                    .Select(i => new
                    {
                        i.IstatistikId, i.IstatistikTarihi, i.ToplamOdunc, i.ToplamIade,
                        i.AktifKullaniciSayisi, i.YeniKayitSayisi, i.OrtalamaOduncSuresi,
                        i.EnCokOduncAlanKitapId, i.EnAktifKullaniciId, i.ToplamCezaMiktari
                    }).ToList();
            }

            btnOlustur.Click += (_, _) =>
            {
                var res = _raporService.GunlukIstatistikOlustur();
                MessageBox.Show(res.Message);
                if (res.Success) Reload();
            };

            btnSil.Click += (_, _) =>
            {
                if (dgv.CurrentRow == null || !int.TryParse(dgv.CurrentRow.Cells["IstatistikId"].Value?.ToString(), out var id)) return;
                if (MessageBox.Show("Seçili istatistik kaydı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_istatistikService.Delete(id).Message);
                Reload();
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            bar.Controls.AddRange(new Control[] { btnOlustur, btnSil });
            page.Controls.AddRange(new Control[] { dgv, bar });
            Reload();
            return page;
        }

        private TabPage BuildSistemAyariTab()
        {
            var page = new TabPage("Sistem Ayarları");
            var dgv = CreateGrid();
            var txtId = new TextBox { ReadOnly = true, Width = 60 };
            var txtAnahtar = new TextBox { Width = 180 };
            var txtDeger = new TextBox { Width = 150 };
            var txtTip = new TextBox { Text = "Genel", Width = 110 };
            var txtAciklama = new TextBox { Width = 220 };

            void Reload()
            {
                dgv.DataSource = _ayarService.GetAll()
                    .Select(a => new
                    {
                        a.AyarId, a.AyarAnahtari, a.AyarDegeri, a.AyarTipi, a.Aciklama, a.GuncellenmeTarihi, a.GuncelleyenKullaniciId
                    }).ToList();
            }

            void Clear()
            {
                txtId.Clear(); txtAnahtar.Clear(); txtDeger.Clear(); txtTip.Text = "Genel"; txtAciklama.Clear();
            }

            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                txtId.Text = row.Cells["AyarId"].Value?.ToString() ?? "";
                txtAnahtar.Text = row.Cells["AyarAnahtari"].Value?.ToString() ?? "";
                txtDeger.Text = row.Cells["AyarDegeri"].Value?.ToString() ?? "";
                txtTip.Text = row.Cells["AyarTipi"].Value?.ToString() ?? "Genel";
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            };

            var formBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, AutoScroll = true };
            formBar.Controls.AddRange(new Control[]
            {
                Labeled("ayar_id", txtId), Labeled("ayar_anahtari *", txtAnahtar),
                Labeled("ayar_degeri", txtDeger), Labeled("ayar_tipi", txtTip), Labeled("aciklama", txtAciklama)
            });

            var actionBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            var btnEkle = new Button { Text = "Ekle", Width = 95, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnGuncelle = new Button { Text = "Güncelle", Width = 95, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnSil = new Button { Text = "Sil", Width = 95, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnTemizle = new Button { Text = "Temizle", Width = 95 };

            btnEkle.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtAnahtar.Text)) { MessageBox.Show("Ayar anahtarı zorunludur."); return; }
                var res = _ayarService.Create(new SistemAyari
                {
                    AyarAnahtari = txtAnahtar.Text.Trim(),
                    AyarDegeri = txtDeger.Text.Trim(),
                    AyarTipi = string.IsNullOrWhiteSpace(txtTip.Text) ? "Genel" : txtTip.Text.Trim(),
                    Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim(),
                    GuncellenmeTarihi = DateTime.Now
                });
                MessageBox.Show(res.Message);
                if (res.Success) { Clear(); Reload(); }
            };

            btnGuncelle.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Güncellenecek ayarı seçin."); return; }
                var a = _ayarService.GetById(id);
                if (a == null) return;
                a.AyarAnahtari = txtAnahtar.Text.Trim();
                a.AyarDegeri = txtDeger.Text.Trim();
                a.AyarTipi = txtTip.Text.Trim();
                a.Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim();
                a.GuncellenmeTarihi = DateTime.Now;
                MessageBox.Show(_ayarService.Update(a).Message);
                Reload();
            };

            btnSil.Click += (_, _) =>
            {
                if (!int.TryParse(txtId.Text, out var id)) return;
                if (MessageBox.Show("Seçili sistem ayarını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                MessageBox.Show(_ayarService.Delete(id).Message);
                Clear();
                Reload();
            };
            btnTemizle.Click += (_, _) => Clear();

            actionBar.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnTemizle });
            page.Controls.AddRange(new Control[] { dgv, actionBar, formBar });
            Reload();
            return page;
        }

        private TabPage BuildLogTab()
        {
            var page = new TabPage("İşlem Logları (IslemLog)");
            var dgv = CreateGrid();
            var txtAra = new TextBox { PlaceholderText = "İşlem tipi, detay veya tablo adı ara...", Width = 260 };
            var btnAra = new Button { Text = "Ara", Width = 80 };
            var btnTumu = new Button { Text = "Yenile / Tümü", Width = 110 };

            void Reload(string? filter = null)
            {
                var q = _logService.GetAll().OrderByDescending(l => l.LogId).AsEnumerable();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    var f = filter.Trim().ToLowerInvariant();
                    q = q.Where(l =>
                        l.IslemTipi.ToLowerInvariant().Contains(f) ||
                        (l.IslemDetayi != null && l.IslemDetayi.ToLowerInvariant().Contains(f)) ||
                        (l.IlgiliTablo != null && l.IlgiliTablo.ToLowerInvariant().Contains(f)));
                }
                dgv.DataSource = q.Take(250).Select(l => new
                {
                    l.LogId, l.IslemTipi, l.IslemDetayi, l.IlgiliTablo, l.IlgiliKayitId,
                    l.KullaniciId, l.PersonelId, l.IslemTarihi, l.IpAdresi, l.TarayiciBilgisi, l.BasariliMi, l.HataMesaji
                }).ToList();
            }

            btnAra.Click += (_, _) => Reload(txtAra.Text);
            btnTumu.Click += (_, _) => { txtAra.Clear(); Reload(); };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
            bar.Controls.AddRange(new Control[] { txtAra, btnAra, btnTumu });
            page.Controls.AddRange(new Control[] { dgv, bar });
            Reload();
            return page;
        }

        private TabPage BuildHesapTab()
        {
            var page = new TabPage("Hesap & Giriş Ayarları");
            var card = new Panel
            {
                Location = new Point(24, 24),
                Width = 440,
                Height = 310,
                Padding = new Padding(20),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            var lblBaslik = new Label
            {
                Text = "Yönetici Giriş Kullanıcı Adı ve Şifre Güncelleme",
                Location = new Point(20, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var txtMevcut = new TextBox { Location = new Point(20, 66), Width = 380, UseSystemPasswordChar = true };
            var txtYeniUser = new TextBox { Location = new Point(20, 118), Width = 380, Text = _authService.GetCurrentUsername() };
            var txtYeniPass = new TextBox { Location = new Point(20, 170), Width = 380, UseSystemPasswordChar = true };
            var txtYeniPass2 = new TextBox { Location = new Point(20, 222), Width = 380, UseSystemPasswordChar = true };
            var btnKaydet = new Button
            {
                Text = "Kullanıcı Adı ve Şifreyi Güncelle",
                Location = new Point(20, 258),
                Width = 240,
                Height = 34,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnKaydet.Click += (_, _) =>
            {
                var res = _authService.UpdateCredentials(txtMevcut.Text, txtYeniUser.Text, txtYeniPass.Text, txtYeniPass2.Text);
                MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı",
                    MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Success)
                {
                    txtMevcut.Clear();
                    txtYeniPass.Clear();
                    txtYeniPass2.Clear();
                }
            };

            card.Controls.AddRange(new Control[]
            {
                lblBaslik,
                new Label { Text = "Mevcut Şifre *", Location = new Point(20, 46), AutoSize = true }, txtMevcut,
                new Label { Text = "Yeni Kullanıcı Adı *", Location = new Point(20, 98), AutoSize = true }, txtYeniUser,
                new Label { Text = "Yeni Şifre *", Location = new Point(20, 150), AutoSize = true }, txtYeniPass,
                new Label { Text = "Yeni Şifre (Tekrar) *", Location = new Point(20, 202), AutoSize = true }, txtYeniPass2,
                btnKaydet
            });

            page.Controls.Add(card);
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
