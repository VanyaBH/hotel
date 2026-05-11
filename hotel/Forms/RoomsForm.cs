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
    public partial class RoomsForm : Form
    {
        private readonly RoomRepository _repository;
        private readonly UserRole _currentRole;
        private int? _selectedId;

        public RoomsForm()
            : this(UserRole.Unknown)
        {
        }

        public RoomsForm(UserRole currentRole)
        {
            _currentRole = currentRole;
            InitializeComponent();
            AppTheme.ApplyToForm(this);

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _repository = new RoomRepository(new PostgresConnectionFactory());
                Load += RoomsForm_Load;
                dgvRooms.SelectionChanged += dgvRooms_SelectionChanged;
                btnAdd.Click += btnAdd_Click;
                btnEdit.Click += btnEdit_Click;
                btnDelete.Click += btnDelete_Click;
                btnRefresh.Click += btnRefresh_Click;
            }
        }

        private void RoomsForm_Load(object sender, EventArgs e)
        {
            BindStatuses();
            BindRoomTypes();
            ApplyRolePermissions();
            LoadData();
        }

        private void ApplyRolePermissions()
        {
            bool canEditRooms = _currentRole == UserRole.Manager || _currentRole == UserRole.Unknown;

            btnAdd.Visible = canEditRooms;
            btnEdit.Visible = canEditRooms;
            btnDelete.Visible = canEditRooms;
            btnAdd.Enabled = canEditRooms;
            btnEdit.Enabled = canEditRooms;
            btnDelete.Enabled = canEditRooms;

            numRoomNumber.Enabled = canEditRooms;
            cmbRoomType.Enabled = canEditRooms;
            cmbStatus.Enabled = canEditRooms;
            groupBoxEditor.Text = canEditRooms ? "Карточка номера" : "Просмотр номера";
            btnRefresh.Text = canEditRooms ? "Обновить" : "Обновить список";
        }

        private void BindStatuses()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Available", "Reserved", "Occupied", "Maintenance" });
            cmbStatus.SelectedIndex = 0;
        }

        private void BindRoomTypes()
        {
            List<LookupItem> roomTypes = _repository.GetRoomTypes();
            cmbRoomType.DataSource = null;
            cmbRoomType.Items.Clear();
            cmbRoomType.DisplayMember = "DisplayText";
            cmbRoomType.ValueMember = "Id";
            cmbRoomType.DataSource = roomTypes;
        }

        private void LoadData()
        {
            dgvRooms.DataSource = _repository.GetAll();
            ConfigureGrid();
            if (dgvRooms.Rows.Count > 0)
            {
                dgvRooms.Rows[0].Selected = true;
                FillFormFromCurrentRow();
            }
            else
            {
                ClearForm();
            }
        }

        private void ConfigureGrid()
        {
            if (dgvRooms.Columns.Count == 0)
            {
                return;
            }

            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvRooms.Columns.Contains("Код")) dgvRooms.Columns["Код"].Visible = false;
            if (dgvRooms.Columns.Contains("Код типа")) dgvRooms.Columns["Код типа"].Visible = false;
        }

        private void dgvRooms_SelectionChanged(object sender, EventArgs e)
        {
            FillFormFromCurrentRow();
        }

        private void FillFormFromCurrentRow()
        {
            if (dgvRooms.CurrentRow == null)
            {
                return;
            }

            DataGridViewRow row = dgvRooms.CurrentRow;
            _selectedId = Convert.ToInt32(row.Cells["Код"].Value);
            numRoomNumber.Value = Convert.ToDecimal(row.Cells["Номер комнаты"].Value);
            cmbStatus.SelectedItem = Convert.ToString(row.Cells["Статус"].Value);

            int roomTypeId = Convert.ToInt32(row.Cells["Код типа"].Value);
            cmbRoomType.SelectedValue = roomTypeId;
        }

        private bool ValidateInput()
        {
            if (cmbRoomType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип номера.");
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;
                LookupItem selectedType = (LookupItem)cmbRoomType.SelectedItem;
                _repository.Add((int)numRoomNumber.Value, selectedType.Id, Convert.ToString(cmbStatus.SelectedItem));
                LoadData();
                MessageBox.Show("Номер добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось добавить номер.\r\n\r\n" + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_selectedId.HasValue)
                {
                    MessageBox.Show("Выберите запись для изменения.");
                    return;
                }

                if (!ValidateInput()) return;
                LookupItem selectedType = (LookupItem)cmbRoomType.SelectedItem;
                _repository.Update(_selectedId.Value, (int)numRoomNumber.Value, selectedType.Id, Convert.ToString(cmbStatus.SelectedItem));
                LoadData();
                MessageBox.Show("Номер изменен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить номер.\r\n\r\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_selectedId.HasValue)
                {
                    MessageBox.Show("Выберите запись для удаления.");
                    return;
                }

                if (MessageBox.Show("Удалить выбранный номер?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                _repository.Delete(_selectedId.Value);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить номер.\r\n\r\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ClearForm()
        {
            _selectedId = null;
            numRoomNumber.Value = 1;
            if (cmbRoomType.Items.Count > 0) cmbRoomType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }
    }
}