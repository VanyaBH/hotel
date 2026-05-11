using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using hotel.Data;
using hotel.Models;
using hotel.Repositories;
using hotel.UI;

namespace hotel.Forms
{
    public partial class UsersForm : Form
    {
        private readonly UserManagementRepository _repository;
        private int? _selectedId;

        public UsersForm()
        {
            InitializeComponent();
            AppTheme.ApplyToForm(this);

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _repository = new UserManagementRepository(new PostgresConnectionFactory());
                Load += UsersForm_Load;
                dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
                cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
                btnAdd.Click += btnAdd_Click;
                btnEdit.Click += btnEdit_Click;
                btnDisable.Click += btnDisable_Click;
                btnRefresh.Click += btnRefresh_Click;
            }
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            BindRoles();
            BindGuests();
            LoadData();
            UpdateGuestSelectorVisibility();
        }

        private void BindRoles()
        {
            List<LookupItem> roles = _repository.GetRoles();
            cmbRole.DataSource = null;
            cmbRole.DisplayMember = "Name";
            cmbRole.ValueMember = "Id";
            cmbRole.DataSource = roles;
        }

        private void BindGuests()
        {
            List<LookupItem> guests = _repository.GetGuests();
            List<LookupItem> items = new List<LookupItem>();
            items.Add(new LookupItem { Id = 0, Name = "Не привязано" });
            foreach (LookupItem guest in guests)
            {
                items.Add(guest);
            }

            cmbGuest.DataSource = null;
            cmbGuest.DisplayMember = "Name";
            cmbGuest.ValueMember = "Id";
            cmbGuest.DataSource = items;
            cmbGuest.SelectedIndex = 0;
        }

        private void LoadData()
        {
            dgvUsers.DataSource = _repository.GetAll();
            ConfigureGrid();
            if (dgvUsers.Rows.Count > 0)
            {
                dgvUsers.Rows[0].Selected = true;
                FillFormFromCurrentRow();
            }
            else
            {
                ClearForm();
            }
        }

        private void ConfigureGrid()
        {
            if (dgvUsers.Columns.Count == 0)
            {
                return;
            }

            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Columns["Код"].Visible = false;
            dgvUsers.Columns["Код роли"].Visible = false;
            dgvUsers.Columns["Код гостя"].Visible = false;
            if (dgvUsers.Columns.Contains("Постоялец"))
            {
                dgvUsers.Columns["Постоялец"].FillWeight = 150;
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            FillFormFromCurrentRow();
        }

        private void FillFormFromCurrentRow()
        {
            if (dgvUsers.CurrentRow == null)
            {
                return;
            }

            DataGridViewRow row = dgvUsers.CurrentRow;
            _selectedId = Convert.ToInt32(row.Cells["Код"].Value);
            txtLogin.Text = Convert.ToString(row.Cells["Логин"].Value);
            chkIsActive.Checked = Convert.ToBoolean(row.Cells["Активна"].Value);
            txtPassword.Clear();

            int roleId = Convert.ToInt32(row.Cells["Код роли"].Value);
            cmbRole.SelectedValue = roleId;

            object guestValue = row.Cells["Код гостя"].Value;
            int guestId = guestValue == DBNull.Value ? 0 : Convert.ToInt32(guestValue);
            cmbGuest.SelectedValue = guestId;
            UpdateGuestSelectorVisibility();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGuestSelectorVisibility();
        }

        private void UpdateGuestSelectorVisibility()
        {
            LookupItem role = cmbRole.SelectedItem as LookupItem;
            bool isGuestRole = false;
            if (role != null)
            {
                UserRole mapped = UserRoleMapper.FromDatabase(role.Name);
                isGuestRole = mapped == UserRole.Guest;
            }

            lblGuest.Visible = isGuestRole;
            cmbGuest.Visible = isGuestRole;
            cmbGuest.Enabled = isGuestRole;

            if (!isGuestRole && cmbGuest.Items.Count > 0)
            {
                cmbGuest.SelectedIndex = 0;
            }
        }

        private bool ValidateInput(bool passwordRequired)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин.");
                return false;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль.");
                return false;
            }

            if (passwordRequired && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль.");
                return false;
            }

            LookupItem role = (LookupItem)cmbRole.SelectedItem;
            if (UserRoleMapper.FromDatabase(role.Name) == UserRole.Guest)
            {
                LookupItem guest = cmbGuest.SelectedItem as LookupItem;
                if (guest == null || guest.Id <= 0)
                {
                    MessageBox.Show("Для роли постояльца нужно выбрать привязанного гостя.");
                    return false;
                }
            }

            return true;
        }

        private int? GetSelectedGuestId()
        {
            LookupItem guest = cmbGuest.SelectedItem as LookupItem;
            if (guest == null || guest.Id <= 0)
            {
                return null;
            }

            return guest.Id;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput(true)) return;

                LookupItem role = (LookupItem)cmbRole.SelectedItem;
                string hash = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);
                _repository.Add(txtLogin.Text.Trim(), hash, role.Id, chkIsActive.Checked, GetSelectedGuestId());
                LoadData();
                MessageBox.Show("Пользователь добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось добавить пользователя.\r\n\r\n" + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_selectedId.HasValue)
                {
                    MessageBox.Show("Выберите пользователя.");
                    return;
                }

                if (!ValidateInput(false)) return;

                LookupItem role = (LookupItem)cmbRole.SelectedItem;
                string hash = string.IsNullOrWhiteSpace(txtPassword.Text)
                    ? null
                    : BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);

                _repository.Update(_selectedId.Value, txtLogin.Text.Trim(), hash, role.Id, chkIsActive.Checked, GetSelectedGuestId());
                LoadData();
                MessageBox.Show("Пользователь изменен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить пользователя.\r\n\r\n" + ex.Message);
            }
        }

        private void btnDisable_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_selectedId.HasValue)
                {
                    MessageBox.Show("Выберите пользователя.");
                    return;
                }

                bool newValue = !chkIsActive.Checked;
                _repository.SetActive(_selectedId.Value, newValue);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить активность пользователя.\r\n\r\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ClearForm()
        {
            _selectedId = null;
            txtLogin.Clear();
            txtPassword.Clear();
            chkIsActive.Checked = true;
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            if (cmbGuest.Items.Count > 0) cmbGuest.SelectedIndex = 0;
            UpdateGuestSelectorVisibility();
        }
    }
}