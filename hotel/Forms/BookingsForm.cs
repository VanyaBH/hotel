using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using hotel.Data;
using hotel.Models;
using hotel.Repositories;
using hotel.UI;

namespace hotel.Forms
{
    public partial class BookingsForm : Form
    {
        private readonly BookingRepository _repository;
        private readonly UserAccount _currentUser;
        private readonly UserRole _currentRole;

        public BookingsForm()
            : this(null)
        {
        }

        public BookingsForm(UserAccount currentUser)
        {
            _currentUser = currentUser;
            _currentRole = currentUser == null ? UserRole.Unknown : currentUser.Role;
            InitializeComponent();
            AppTheme.ApplyToForm(this);

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _repository = new BookingRepository(new PostgresConnectionFactory());
                Load += BookingsForm_Load;
                btnFindRooms.Click += btnFindRooms_Click;
                btnCreateBooking.Click += btnCreateBooking_Click;
                btnUpdateGuest.Click += btnUpdateGuest_Click;
                btnCheckIn.Click += btnCheckIn_Click;
                btnCheckOut.Click += btnCheckOut_Click;
                btnCancelBooking.Click += btnCancelBooking_Click;
                btnRefresh.Click += btnRefresh_Click;
                dgvBookings.SelectionChanged += dgvBookings_SelectionChanged;
                dgvFreeRooms.SelectionChanged += dgvFreeRooms_SelectionChanged;
            }
        }

        private bool IsGuestRole
        {
            get { return _currentRole == UserRole.Guest; }
        }

        private int? CurrentGuestId
        {
            get { return _currentUser != null ? _currentUser.GuestId : null; }
        }

        private void BookingsForm_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyRolePermissions();
                dtpCheckIn.Value = DateTime.Today;
                dtpCheckOut.Value = DateTime.Today.AddDays(1);
                BindRoomTypes();
                LoadGuestCardIfNeeded();
                RefreshBookings();
                FindAvailableRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить форму бронирований.\r\n\r\n" + ex.Message);
            }
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = _currentRole == UserRole.Administrator || _currentRole == UserRole.Unknown;
            bool isGuest = IsGuestRole;

            groupSearch.Enabled = isAdmin || isGuest;
            groupGuest.Enabled = isAdmin || isGuest;
            groupGuest.Text = isGuest ? "Мои данные" : "Данные гостя";
            groupBookings.Text = isGuest ? "Мои бронирования" : "Список бронирований";

            btnCreateBooking.Visible = isAdmin || isGuest;
            btnCreateBooking.Enabled = isAdmin || isGuest;
            btnUpdateGuest.Visible = isAdmin || isGuest;
            btnUpdateGuest.Enabled = isAdmin || isGuest;
            btnUpdateGuest.Text = isGuest ? "Сохранить мои данные" : "Обновить данные гостя";

            btnCheckIn.Visible = isAdmin;
            btnCheckIn.Enabled = isAdmin;
            btnCheckOut.Visible = isAdmin;
            btnCheckOut.Enabled = isAdmin;

            btnCancelBooking.Visible = isAdmin || isGuest;
            btnCancelBooking.Enabled = isAdmin || isGuest;
            btnRefresh.Visible = true;
            btnRefresh.Enabled = true;

            if (isGuest)
            {
                btnCancelBooking.Text = "Отменить бронь";
            }
            else
            {
                btnCancelBooking.Text = "Отменить";
            }

            if (isGuest && !CurrentGuestId.HasValue)
            {
                groupSearch.Enabled = false;
                groupGuest.Enabled = false;
                btnCreateBooking.Enabled = false;
                btnUpdateGuest.Enabled = false;
                btnCancelBooking.Enabled = false;
                MessageBox.Show("Для учетной записи постояльца не указан guest_id. Обратитесь к администратору или менеджеру.");
            }
        }

        private void BindRoomTypes()
        {
            List<LookupItem> items = _repository.GetRoomTypes();
            List<LookupItem> bindingItems = new List<LookupItem>();
            bindingItems.Add(new LookupItem { Id = 0, Name = "Все типы" });
            foreach (LookupItem item in items)
            {
                bindingItems.Add(item);
            }

            cmbRoomType.DataSource = null;
            cmbRoomType.DisplayMember = "DisplayText";
            cmbRoomType.ValueMember = "Id";
            cmbRoomType.DataSource = bindingItems;
            cmbRoomType.SelectedIndex = 0;
        }

        private void LoadGuestCardIfNeeded()
        {
            if (!IsGuestRole || !CurrentGuestId.HasValue)
            {
                return;
            }

            GuestInfo guest = _repository.GetGuestInfo(CurrentGuestId.Value);
            if (guest == null)
            {
                return;
            }

            ApplyGuestInfoToForm(guest);
        }

        private void RefreshBookings()
        {
            dgvBookings.DataSource = _repository.GetBookings(CurrentGuestId);
            ConfigureBookingsGrid();
            FillGuestFromCurrentBooking();
        }

        private void FindAvailableRooms()
        {
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда.");
                return;
            }

            LookupItem selectedType = cmbRoomType.SelectedItem as LookupItem;
            int? roomTypeId = selectedType != null && selectedType.Id > 0 ? (int?)selectedType.Id : null;
            dgvFreeRooms.DataSource = _repository.FindAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value, roomTypeId);
            ConfigureFreeRoomsGrid();
        }

        private void ConfigureFreeRoomsGrid()
        {
            if (dgvFreeRooms.Columns.Count == 0)
            {
                return;
            }

            dgvFreeRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFreeRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFreeRooms.MultiSelect = false;
            if (dgvFreeRooms.Columns.Contains("Код номера")) dgvFreeRooms.Columns["Код номера"].Visible = false;
            if (dgvFreeRooms.Columns.Contains("Код типа")) dgvFreeRooms.Columns["Код типа"].Visible = false;
            if (dgvFreeRooms.Columns.Contains("Описание")) dgvFreeRooms.Columns["Описание"].FillWeight = 150;
        }

        private void ConfigureBookingsGrid()
        {
            if (dgvBookings.Columns.Count == 0)
            {
                return;
            }

            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.MultiSelect = false;

            HideIfExists(dgvBookings, "Код бронирования");
            HideIfExists(dgvBookings, "Код гостя");
            HideIfExists(dgvBookings, "Код номера");
            HideIfExists(dgvBookings, "Код типа");

            if (!IsGuestRole)
            {
                HideIfExists(dgvBookings, "Имя");
                HideIfExists(dgvBookings, "Фамилия");
                HideIfExists(dgvBookings, "Телефон");
                HideIfExists(dgvBookings, "Email");
                HideIfExists(dgvBookings, "Паспорт");
            }
            else
            {
                HideIfExists(dgvBookings, "Гость");
            }

            if (dgvBookings.Columns.Contains("Гость")) dgvBookings.Columns["Гость"].FillWeight = 130;
            if (dgvBookings.Columns.Contains("Тип номера")) dgvBookings.Columns["Тип номера"].FillWeight = 90;
            if (dgvBookings.Columns.Contains("Создано")) dgvBookings.Columns["Создано"].FillWeight = 90;
        }

        private static void HideIfExists(DataGridView grid, string columnName)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].Visible = false;
            }
        }

        private void dgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            FillGuestFromCurrentBooking();
        }

        private void dgvFreeRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFreeRooms.CurrentRow == null || !dgvFreeRooms.Columns.Contains("Код типа"))
            {
                return;
            }

            object typeValue = dgvFreeRooms.CurrentRow.Cells["Код типа"].Value;
            if (typeValue != DBNull.Value)
            {
                int roomTypeId = Convert.ToInt32(typeValue);
                if (cmbRoomType.DataSource != null)
                {
                    cmbRoomType.SelectedValue = roomTypeId;
                }
            }
        }

        private void FillGuestFromCurrentBooking()
        {
            if (dgvBookings.CurrentRow == null)
            {
                if (IsGuestRole)
                {
                    LoadGuestCardIfNeeded();
                }
                return;
            }

            DataGridViewRow row = dgvBookings.CurrentRow;
            txtFirstName.Text = GetCellString(row, "Имя");
            txtLastName.Text = GetCellString(row, "Фамилия");
            txtPassport.Text = GetCellString(row, "Паспорт");
            txtPhone.Text = GetCellString(row, "Телефон");
            txtEmail.Text = GetCellString(row, "Email");

            DateTime checkIn = Convert.ToDateTime(row.Cells["Дата заезда"].Value);
            DateTime checkOut = Convert.ToDateTime(row.Cells["Дата выезда"].Value);
            dtpCheckIn.Value = checkIn;
            dtpCheckOut.Value = checkOut;

            if (cmbRoomType.DataSource != null && row.Cells["Код типа"].Value != DBNull.Value)
            {
                int roomTypeId = Convert.ToInt32(row.Cells["Код типа"].Value);
                cmbRoomType.SelectedValue = roomTypeId;
            }
        }

        private static string GetCellString(DataGridViewRow row, string columnName)
        {
            if (row == null || row.DataGridView == null || !row.DataGridView.Columns.Contains(columnName))
            {
                return string.Empty;
            }

            object value = row.Cells[columnName].Value;
            return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
        }

        private void ApplyGuestInfoToForm(GuestInfo guest)
        {
            txtFirstName.Text = guest.FirstName;
            txtLastName.Text = guest.LastName;
            txtPassport.Text = guest.PassportNumber;
            txtPhone.Text = guest.Phone;
            txtEmail.Text = guest.Email;
        }

        private bool ValidateGuestInput()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите имя и фамилию гостя.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassport.Text))
            {
                MessageBox.Show("Введите номер паспорта.");
                return false;
            }

            string passport = txtPassport.Text.Trim();
            if (passport.Length < 6 || passport.Length > 10)
            {
                MessageBox.Show("Номер паспорта должен содержать от 6 до 10 символов.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && !Regex.IsMatch(txtPhone.Text.Trim(), @"^[0-9\+\-\s\(\)]{5,20}$"))
            {
                MessageBox.Show("Телефон содержит недопустимые символы.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Введите корректный email.");
                return false;
            }

            return true;
        }

        private void btnFindRooms_Click(object sender, EventArgs e)
        {
            try
            {
                FindAvailableRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось найти свободные номера.\r\n\r\n" + ex.Message);
            }
        }

        private void btnCreateBooking_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateGuestInput())
                {
                    return;
                }

                if (dgvFreeRooms.CurrentRow == null)
                {
                    MessageBox.Show("Выберите свободный номер.");
                    return;
                }

                int roomId = Convert.ToInt32(dgvFreeRooms.CurrentRow.Cells["Код номера"].Value);
                GuestInfo guest = BuildGuestInfo();

                if (IsGuestRole)
                {
                    if (!CurrentGuestId.HasValue)
                    {
                        MessageBox.Show("Для учетной записи не привязан постоялец.");
                        return;
                    }

                    _repository.UpdateGuest(CurrentGuestId.Value, guest);
                    _repository.CreateBookingForGuest(guest, roomId, dtpCheckIn.Value, dtpCheckOut.Value);
                }
                else
                {
                    _repository.CreateBooking(guest, roomId, dtpCheckIn.Value, dtpCheckOut.Value);
                }

                RefreshBookings();
                FindAvailableRooms();
                MessageBox.Show("Бронирование создано.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось создать бронирование.\r\n\r\n" + ex.Message);
            }
        }

        private void btnUpdateGuest_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateGuestInput())
                {
                    return;
                }

                if (IsGuestRole)
                {
                    if (!CurrentGuestId.HasValue)
                    {
                        MessageBox.Show("Для учетной записи не привязан постоялец.");
                        return;
                    }

                    _repository.UpdateGuest(CurrentGuestId.Value, BuildGuestInfo());
                    RefreshBookings();
                    MessageBox.Show("Ваши данные обновлены.");
                    return;
                }

                if (dgvBookings.CurrentRow == null)
                {
                    MessageBox.Show("Выберите бронирование.");
                    return;
                }

                int bookingId = Convert.ToInt32(dgvBookings.CurrentRow.Cells["Код бронирования"].Value);
                _repository.UpdateGuestByBooking(bookingId, BuildGuestInfo());
                RefreshBookings();
                MessageBox.Show("Данные гостя обновлены.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось обновить данные гостя.\r\n\r\n" + ex.Message);
            }
        }

        private GuestInfo BuildGuestInfo()
        {
            return new GuestInfo
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                PassportNumber = txtPassport.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
            };
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            ExecuteBookingAction(delegate(int bookingId) { _repository.CheckIn(bookingId); }, "Гость заселен.");
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            ExecuteBookingAction(delegate(int bookingId) { _repository.CheckOut(bookingId); }, "Выезд оформлен, счет создан.");
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (IsGuestRole && CurrentGuestId.HasValue)
            {
                ExecuteBookingAction(delegate(int bookingId) { _repository.CancelForGuest(bookingId, CurrentGuestId.Value); }, "Бронирование отменено.");
                return;
            }

            ExecuteBookingAction(delegate(int bookingId) { _repository.Cancel(bookingId); }, "Бронирование отменено.");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshBookings();
                FindAvailableRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось обновить данные.\r\n\r\n" + ex.Message);
            }
        }

        private void ExecuteBookingAction(Action<int> action, string successMessage)
        {
            try
            {
                if (dgvBookings.CurrentRow == null)
                {
                    MessageBox.Show("Выберите бронирование.");
                    return;
                }

                int bookingId = Convert.ToInt32(dgvBookings.CurrentRow.Cells["Код бронирования"].Value);
                action(bookingId);
                RefreshBookings();
                FindAvailableRooms();
                MessageBox.Show(successMessage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Операция не выполнена.\r\n\r\n" + ex.Message);
            }
        }
    }
}