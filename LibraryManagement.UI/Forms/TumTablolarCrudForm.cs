using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using LibraryManagement.DAL.Repositories;
using LibraryManagement.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.UI.Forms
{
    public class TumTablolarCrudForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ComboBox _cmbTablo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly TextBox _txtAra = new() { PlaceholderText = "Tabloda ara...", Width = 220 };
        private readonly FlowLayoutPanel _fieldsPanel = new()
        {
            Dock = DockStyle.Top,
            Height = 220,
            AutoScroll = true,
            Padding = new Padding(0, 6, 0, 6)
        };
        private readonly DataGridView _dgv = new()
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly = true
        };

        private readonly Dictionary<string, Control> _inputs = new();
        private PropertyInfo[] _scalarProps = Array.Empty<PropertyInfo>();
        private Type _currentEntityType = typeof(Kitap);
        private object? _selectedEntity;

        private static readonly Type[] AllEntityTypes = new[]
        {
            typeof(Kullanici), typeof(Personel), typeof(Yayinevi), typeof(Kitap), typeof(KitapDetay),
            typeof(Yazar), typeof(Kategori), typeof(Konu), typeof(AnahtarKelime), typeof(Konum),
            typeof(KitapKopyasi), typeof(KitapYazar), typeof(KitapKategori), typeof(KitapKonu),
            typeof(KitapAnahtarKelime), typeof(OduncIslem), typeof(Yenileme), typeof(Ceza),
            typeof(Odeme), typeof(Rezervasyon), typeof(RezervasyonKuyrugu), typeof(KitapIncelemesi),
            typeof(OkumaListesi), typeof(OkumaListesiKitap), typeof(AramaGecmisi), typeof(BildirimSablonu),
            typeof(Bildirim), typeof(SistemAyari), typeof(IslemLog), typeof(KutuphaneRaporu),
            typeof(KullanimIstatistigi)
        };

        public TumTablolarCrudForm(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            InitializeLayout();
            SelectEntityType(typeof(Kitap));
        }

        private void InitializeLayout()
        {
            Text = "Tüm 31 Tablo — Birebir Veritabanı CRUD Yönetimi";
            Padding = new Padding(12);
            BackColor = Color.White;

            _cmbTablo.DataSource = AllEntityTypes.Select(t => new { Type = t, Name = t.Name }).ToList();
            _cmbTablo.DisplayMember = "Name";
            _cmbTablo.ValueMember = "Type";
            _cmbTablo.SelectedValue = typeof(Kitap);
            _cmbTablo.SelectedIndexChanged += (_, _) =>
            {
                if (_cmbTablo.SelectedValue is Type t) SelectEntityType(t);
            };

            var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
            var lblTablo = new Label { Text = "Tablo:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) };
            var btnAra = new Button { Text = "Ara", Width = 70 };
            btnAra.Click += (_, _) => LoadRows(_txtAra.Text);
            var btnYenile = new Button { Text = "Yenile", Width = 80 };
            btnYenile.Click += (_, _) => { _txtAra.Clear(); LoadRows(); };
            topBar.Controls.AddRange(new Control[] { lblTablo, _cmbTablo, _txtAra, btnAra, btnYenile });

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
            Controls.AddRange(new Control[] { _dgv, actionBar, _fieldsPanel, topBar });
        }

        private void SelectEntityType(Type entityType)
        {
            _currentEntityType = entityType;
            _selectedEntity = null;
            _inputs.Clear();
            _fieldsPanel.Controls.Clear();

            _scalarProps = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => IsScalarType(p.PropertyType) && p.CanWrite)
                .ToArray();

            foreach (var prop in _scalarProps)
            {
                var colAttr = prop.GetCustomAttribute<ColumnAttribute>();
                var isKey = prop.GetCustomAttribute<KeyAttribute>() != null;
                var labelText = colAttr?.Name ?? prop.Name;
                if (isKey) labelText += " (PK)";

                var underlying = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                Control ctrl;
                if (underlying == typeof(bool))
                {
                    ctrl = new CheckBox { Text = labelText, Width = 190, Height = 26 };
                    _inputs[prop.Name] = ctrl;
                    _fieldsPanel.Controls.Add(ctrl);
                }
                else
                {
                    var tb = new TextBox { Width = 180 };
                    if (isKey && !IsCompositeKeyEntity(_currentEntityType))
                    {
                        tb.ReadOnly = true;
                        tb.BackColor = Color.FromArgb(241, 245, 249);
                    }
                    _inputs[prop.Name] = tb;
                    _fieldsPanel.Controls.Add(Labeled(labelText, tb));
                }
            }

            LoadRows();
        }

        private void LoadRows(string? search = null)
        {
            var rows = GetSetList();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim().ToLower();
                rows = rows.Where(item => _scalarProps.Any(p =>
                    (p.GetValue(item)?.ToString() ?? string.Empty).ToLower().Contains(q))).ToList();
            }

            var projected = rows.Select(item =>
            {
                var dict = new Dictionary<string, object?>();
                foreach (var p in _scalarProps)
                {
                    dict[p.Name] = p.GetValue(item);
                }
                return dict;
            }).ToList();

            var table = new System.Data.DataTable();
            foreach (var p in _scalarProps)
            {
                var colAttr = p.GetCustomAttribute<ColumnAttribute>();
                table.Columns.Add(colAttr?.Name ?? p.Name);
            }
            foreach (var row in projected)
            {
                var dr = table.NewRow();
                for (int i = 0; i < _scalarProps.Length; i++)
                {
                    dr[i] = row[_scalarProps[i].Name] ?? DBNull.Value;
                }
                table.Rows.Add(dr);
            }

            _dgv.DataSource = table;
            _dgv.Tag = rows;
        }

        private List<object> GetSetList()
        {
            var setMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!
                .MakeGenericMethod(_currentEntityType);
            var queryable = (IQueryable<object>)setMethod.Invoke(_unitOfWork.Context, null)!;
            return queryable.AsNoTracking().ToList();
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _dgv.Tag is not List<object> rows || e.RowIndex >= rows.Count) return;
            _selectedEntity = rows[e.RowIndex];
            foreach (var prop in _scalarProps)
            {
                if (!_inputs.TryGetValue(prop.Name, out var ctrl)) continue;
                var val = prop.GetValue(_selectedEntity);
                if (ctrl is CheckBox cb)
                {
                    cb.Checked = val is bool b && b;
                }
                else if (ctrl is TextBox tb)
                {
                    tb.Text = val is DateTime dt ? dt.ToString("yyyy-MM-dd HH:mm:ss") : (val?.ToString() ?? "");
                }
            }
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                var instance = Activator.CreateInstance(_currentEntityType)!;
                ApplyInputsToEntity(instance, skipAutoKey: !IsCompositeKeyEntity(_currentEntityType));
                _unitOfWork.Context.Add(instance);
                _unitOfWork.SaveChanges();
                MessageBox.Show($"{_currentEntityType.Name} kaydı eklendi.");
                ClearInputs();
                LoadRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ekleme hatası: {ex.InnerException?.Message ?? ex.Message}", "Hata");
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (_selectedEntity == null)
            {
                MessageBox.Show("Güncellemek için tablodan bir satır seçin.");
                return;
            }
            try
            {
                var tracked = FindTrackedEntity(_selectedEntity);
                if (tracked == null)
                {
                    MessageBox.Show("Seçili kayıt veritabanında bulunamadı.");
                    return;
                }
                ApplyInputsToEntity(tracked, skipAutoKey: true);
                _unitOfWork.Context.Update(tracked);
                _unitOfWork.SaveChanges();
                MessageBox.Show($"{_currentEntityType.Name} kaydı güncellendi.");
                ClearInputs();
                LoadRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme hatası: {ex.InnerException?.Message ?? ex.Message}", "Hata");
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (_selectedEntity == null)
            {
                MessageBox.Show("Silmek için tablodan bir satır seçin.");
                return;
            }
            try
            {
                var tracked = FindTrackedEntity(_selectedEntity);
                if (tracked == null) return;
                _unitOfWork.Context.Remove(tracked);
                _unitOfWork.SaveChanges();
                MessageBox.Show($"{_currentEntityType.Name} kaydı silindi.");
                ClearInputs();
                LoadRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Silme hatası: {ex.InnerException?.Message ?? ex.Message}", "Hata");
            }
        }

        private object? FindTrackedEntity(object source)
        {
            var entityType = _unitOfWork.Context.Model.FindEntityType(_currentEntityType);
            var pkProps = entityType?.FindPrimaryKey()?.Properties.Select(p => p.PropertyInfo!).ToArray()
                          ?? Array.Empty<PropertyInfo>();
            var keyValues = pkProps.Select(p => p.GetValue(source)).ToArray();
            return _unitOfWork.Context.Find(_currentEntityType, keyValues);
        }

        private void ApplyInputsToEntity(object target, bool skipAutoKey)
        {
            foreach (var prop in _scalarProps)
            {
                if (skipAutoKey && prop.GetCustomAttribute<KeyAttribute>() != null) continue;
                if (!_inputs.TryGetValue(prop.Name, out var ctrl)) continue;

                var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                var isNullable = Nullable.GetUnderlyingType(prop.PropertyType) != null || !prop.PropertyType.IsValueType;

                if (ctrl is CheckBox cb)
                {
                    prop.SetValue(target, cb.Checked);
                    continue;
                }

                var raw = (ctrl as TextBox)?.Text.Trim() ?? "";
                if (string.IsNullOrEmpty(raw))
                {
                    if (isNullable && prop.GetCustomAttribute<RequiredAttribute>() == null)
                    {
                        prop.SetValue(target, null);
                    }
                    continue;
                }

                if (targetType == typeof(string)) prop.SetValue(target, raw);
                else if (targetType == typeof(int)) prop.SetValue(target, int.Parse(raw));
                else if (targetType == typeof(decimal)) prop.SetValue(target, decimal.Parse(raw));
                else if (targetType == typeof(DateTime)) prop.SetValue(target, DateTime.Parse(raw));
                else if (targetType == typeof(bool)) prop.SetValue(target, bool.Parse(raw));
            }
        }

        private void ClearInputs()
        {
            _selectedEntity = null;
            foreach (var ctrl in _inputs.Values)
            {
                if (ctrl is TextBox tb) tb.Clear();
                else if (ctrl is CheckBox cb) cb.Checked = false;
            }
        }

        private static bool IsCompositeKeyEntity(Type t) =>
            t == typeof(KitapYazar) || t == typeof(KitapKategori) || t == typeof(KitapKonu) ||
            t == typeof(KitapAnahtarKelime) || t == typeof(OkumaListesiKitap);

        private static bool IsScalarType(Type t)
        {
            var u = Nullable.GetUnderlyingType(t) ?? t;
            return u == typeof(string) || u == typeof(int) || u == typeof(decimal) ||
                   u == typeof(DateTime) || u == typeof(bool);
        }

        private static Panel Labeled(string label, Control ctrl)
        {
            var p = new Panel { Width = ctrl.Width + 10, Height = 48, Margin = new Padding(0, 0, 8, 4) };
            var lbl = new Label { Text = label, Dock = DockStyle.Top, Height = 17, Font = new Font("Segoe UI", 8F) };
            ctrl.Dock = DockStyle.Bottom;
            p.Controls.AddRange(new Control[] { ctrl, lbl });
            return p;
        }
    }
}
