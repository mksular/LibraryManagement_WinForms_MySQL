using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement.BLL.Services;

namespace LibraryManagement.UI.Forms
{
    public class HesapAyarlariForm : Form
    {
        private readonly AuthService _authService;
        private readonly TextBox _txtMevcutSifre;
        private readonly TextBox _txtYeniKullaniciAdi;
        private readonly TextBox _txtYeniSifre;
        private readonly TextBox _txtYeniSifreTekrar;

        public string UpdatedUsername { get; private set; }

        public HesapAyarlariForm(AuthService authService)
        {
            _authService = authService;
            UpdatedUsername = authService.GetCurrentUsername();

            Text = "Kullanıcı Adı ve Şifre Güncelleme";
            Size = new Size(440, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var lblBaslik = new Label
            {
                Text = "Sistem Giriş Bilgilerini Güncelle",
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(20, 12, 20, 0),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 8, 20, 16) };

            _txtMevcutSifre = new TextBox { Location = new Point(20, 32), Width = 380, UseSystemPasswordChar = true };
            _txtYeniKullaniciAdi = new TextBox { Location = new Point(20, 88), Width = 380, Text = UpdatedUsername };
            _txtYeniSifre = new TextBox { Location = new Point(20, 144), Width = 380, UseSystemPasswordChar = true };
            _txtYeniSifreTekrar = new TextBox { Location = new Point(20, 200), Width = 380, UseSystemPasswordChar = true };

            var chkGoster = new CheckBox
            {
                Text = "Şifreleri göster",
                Location = new Point(20, 232),
                AutoSize = true
            };
            chkGoster.CheckedChanged += (_, _) =>
            {
                var hide = !chkGoster.Checked;
                _txtMevcutSifre.UseSystemPasswordChar = hide;
                _txtYeniSifre.UseSystemPasswordChar = hide;
                _txtYeniSifreTekrar.UseSystemPasswordChar = hide;
            };

            var btnKaydet = new Button
            {
                Text = "Bilgileri Güncelle",
                Location = new Point(20, 266),
                Width = 250,
                Height = 36,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            var btnKapat = new Button
            {
                Text = "İptal",
                Location = new Point(280, 266),
                Width = 120,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(15, 23, 42)
            };
            btnKapat.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            body.Controls.AddRange(new Control[]
            {
                MakeLabel("Mevcut Şifre *", 20, 10), _txtMevcutSifre,
                MakeLabel("Yeni Kullanıcı Adı *", 20, 66), _txtYeniKullaniciAdi,
                MakeLabel("Yeni Şifre *", 20, 122), _txtYeniSifre,
                MakeLabel("Yeni Şifre (Tekrar) *", 20, 178), _txtYeniSifreTekrar,
                chkGoster, btnKaydet, btnKapat
            });

            AcceptButton = btnKaydet;
            CancelButton = btnKapat;
            Controls.AddRange(new Control[] { body, lblBaslik });
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            var res = _authService.UpdateCredentials(
                _txtMevcutSifre.Text,
                _txtYeniKullaniciAdi.Text,
                _txtYeniSifre.Text,
                _txtYeniSifreTekrar.Text);

            MessageBox.Show(res.Message, res.Success ? "Başarılı" : "Uyarı",
                MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success && !string.IsNullOrWhiteSpace(res.Data))
            {
                UpdatedUsername = res.Data;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private static Label MakeLabel(string text, int x, int y) => new()
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85)
        };
    }
}
