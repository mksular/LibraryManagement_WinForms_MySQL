using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagement.BLL.Services;

namespace LibraryManagement.UI.Forms
{
    public class LoginForm : Form
    {
        private readonly AuthService _authService;
        private readonly TextBox _txtKullaniciAdi;
        private readonly TextBox _txtSifre;
        private readonly CheckBox _chkGoster;
        private readonly Label _lblHata;

        public string AuthenticatedUsername { get; private set; } = "admin";

        public LoginForm(AuthService authService)
        {
            _authService = authService;

            Text = "Kütüphane Yönetim Sistemi — Sistem Girişi";
            Size = new Size(430, 320);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(20, 12, 20, 12)
            };
            var lblTitle = new Label
            {
                Text = "Kütüphane Yönetim Sistemi",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26
            };
            var lblSub = new Label
            {
                Text = "Devam etmek için kullanıcı adı ve şifrenizi giriniz",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5F),
                Dock = DockStyle.Bottom,
                Height = 18
            };
            header.Controls.AddRange(new Control[] { lblSub, lblTitle });

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 18, 24, 16)
            };

            var lblUser = new Label
            {
                Text = "Kullanıcı Adı",
                Location = new Point(24, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            _txtKullaniciAdi = new TextBox
            {
                Location = new Point(24, 40),
                Width = 365,
                Font = new Font("Segoe UI", 10F),
                Text = _authService.GetCurrentUsername()
            };

            var lblPass = new Label
            {
                Text = "Şifre",
                Location = new Point(24, 78),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            _txtSifre = new TextBox
            {
                Location = new Point(24, 100),
                Width = 285,
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                PlaceholderText = "Şifrenizi giriniz"
            };

            _chkGoster = new CheckBox
            {
                Text = "Göster",
                Location = new Point(318, 102),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F)
            };
            _chkGoster.CheckedChanged += (_, _) => _txtSifre.UseSystemPasswordChar = !_chkGoster.Checked;

            _lblHata = new Label
            {
                Location = new Point(24, 134),
                Width = 365,
                Height = 20,
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 8.5F),
                Text = string.Empty
            };

            var btnGiris = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(24, 164),
                Width = 245,
                Height = 36,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;

            var btnIptal = new Button
            {
                Text = "Çıkış",
                Location = new Point(279, 164),
                Width = 110,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(15, 23, 42)
            };
            btnIptal.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            body.Controls.AddRange(new Control[]
            {
                lblUser, _txtKullaniciAdi, lblPass, _txtSifre, _chkGoster, _lblHata, btnGiris, btnIptal
            });

            AcceptButton = btnGiris;
            CancelButton = btnIptal;
            Controls.AddRange(new Control[] { body, header });

            Shown += (_, _) => _txtSifre.Focus();
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            var res = _authService.VerifyLogin(_txtKullaniciAdi.Text, _txtSifre.Text);
            if (!res.Success || string.IsNullOrWhiteSpace(res.Data))
            {
                _lblHata.Text = res.Message;
                _txtSifre.SelectAll();
                _txtSifre.Focus();
                return;
            }

            AuthenticatedUsername = res.Data;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
