using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using hotel.Data;
using hotel.Repositories;
using hotel.UI;

namespace hotel.Forms
{
    public partial class RoomTypesForm : Form
    {
        private readonly RoomTypeRepository _repository;
        private int? _selectedId;

        public RoomTypesForm()
        {
            InitializeComponent();
            AppTheme.ApplyToForm(this);

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _repository = new RoomTypeRepository(new PostgresConnectionFactory());
                Load += RoomTypesForm_Load;
                dgvRoomTypes.SelectionChanged += dgvRoomTypes_SelectionChanged;
                btnAdd.Click += btnAdd_Click;
                btnEdit.Click += btnEdit_Click;
                btnDelete.Click += btnDelete_Click;
                btnRefresh.Click += btnRefresh_Click;
            }
        }

        private void RoomTypesForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            DataTable table = _repository.GetAll();
            dgvRoomTypes.DataSource = table;
            ConfigureGrid();

            if (dgvRoomTypes.Rows.Count > 0)
            {
                dgvRoomTypes.Rows[0].Selected = true;
                FillFormFromCurrentRow();
            }
            else
            {
                ClearForm();
            }
        }


        private void ConfigureGrid()
        {
            if (dgvRoomTypes.Columns.Count == 0)
            {
                return;
            }

            dgvRoomTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvRoomTypes.Columns.Contains("Описание"))
            {
                dgvRoomTypes.Columns["Описание"].FillWeight = 180;
            }
        }

        private void dgvRoomTypes_SelectionChanged(object sender, EventArgs e)
        {
            FillFormFromCurrentRow();
        }

        private void FillFormFromCurrentRow()
        {
            if (dgvRoomTypes.CurrentRow == null)
            {
                return;
            }

            DataGridViewRow row = dgvRoomTypes.CurrentRow;
            _selectedId = Convert.ToInt32(row.Cells["Код"].Value);
            txtTypeName.Text = Convert.ToString(row.Cells["Наименование"].Value);
            txtDescription.Text = Convert.ToString(row.Cells["Описание"].Value);
            numPricePerDay.Value = Convert.ToDecimal(row.Cells["Цена за сутки"].Value);
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTypeName.Text))
            {
                MessageBox.Show("Введите название типа номера.");
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput())
                {
                    return;
                }

                _repository.Add(txtTypeName.Text.Trim(), txtDescription.Text.Trim(), numPricePerDay.Value);
                LoadData();
                MessageBox.Show("Тип номера добавлен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось добавить тип номера.\r\n\r\n" + ex.Message);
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

                if (!ValidateInput())
                {
                    return;
                }

                _repository.Update(_selectedId.Value, txtTypeName.Text.Trim(), txtDescription.Text.Trim(), numPricePerDay.Value);
                LoadData();
                MessageBox.Show("Тип номера изменен.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить тип номера.\r\n\r\n" + ex.Message);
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

                if (MessageBox.Show("Удалить выбранный тип номера?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                _repository.Delete(_selectedId.Value);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить тип номера.\r\n\r\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ClearForm()
        {
            _selectedId = null;
            txtTypeName.Clear();
            txtDescription.Clear();
            numPricePerDay.Value = 0;
        }
    }
}