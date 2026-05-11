using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using hotel.Models;
using hotel.UI;

namespace hotel.Forms
{
    public partial class MainForm : Form
    {
        private readonly UserAccount _currentUser;

        public MainForm()
            : this(CreateDesignTimeUser())
        {
        }

        public MainForm(UserAccount currentUser)
        {
            _currentUser = currentUser ?? CreateDesignTimeUser();
            InitializeComponent();
            AppTheme.ApplyMainShell(this, sidebarPanel, headerPanel, contentPanel, pageHost, lblAppTitle, lblUserInfo, btnDashboard, btnBookings, btnRooms, btnRoomTypes, btnUsers, btnInvoices, btnLogout);
            WindowState = FormWindowState.Maximized;
            FillUserInfo();
            ApplyRolePermissions();

            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                OpenDashboard();
            }
        }

        private static UserAccount CreateDesignTimeUser()
        {
            return new UserAccount
            {
                Login = "designer",
                Role = UserRole.Manager,
                RoleName = "Менеджер",
                IsActive = true
            };
        }

        private void FillUserInfo()
        {
            lblUserInfo.Text = string.Format(
                "Пользователь: {0} | Роль: {1}",
                _currentUser.Login,
                UserRoleMapper.ToDisplayName(_currentUser.Role));
        }

        private void ApplyRolePermissions()
        {
            bool isManager = _currentUser.Role == UserRole.Manager;
            bool isAdmin = _currentUser.Role == UserRole.Administrator;
            bool isGuest = _currentUser.Role == UserRole.Guest;

            ConfigureNavButton(btnDashboard, true, "Главная");
            ConfigureNavButton(btnBookings, isAdmin || isGuest, isGuest ? "Мои бронирования" : "Бронирования");
            ConfigureNavButton(btnRooms, isManager || isAdmin, "Номера");
            ConfigureNavButton(btnRoomTypes, isManager, "Типы номеров");
            ConfigureNavButton(btnUsers, isManager, "Пользователи");
            string invoicesText = isGuest ? "Мои счета" : (isManager ? "Счета и отчеты" : "Счета");
            ConfigureNavButton(btnInvoices, isManager || isAdmin || isGuest, invoicesText);
            ConfigureNavButton(btnLogout, true, "Выйти");
        }

        private static void ConfigureNavButton(Button button, bool allowed, string text)
        {
            button.Text = text;
            button.Visible = allowed;
            button.Enabled = allowed;
            button.ForeColor = allowed ? Color.White : Color.FromArgb(170, 170, 170);
            button.BackColor = button == null ? Color.Transparent : button.BackColor;
            button.Cursor = allowed ? Cursors.Hand : Cursors.Default;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = allowed ? Color.FromArgb(64, 74, 91) : button.BackColor;
            button.FlatAppearance.MouseDownBackColor = allowed ? Color.FromArgb(76, 87, 105) : button.BackColor;
        }

        private void OpenPage(Form page, string title, string description)
        {
            lblSectionTitle.Text = title;
            lblSectionDescription.Text = description;

            while (pageHost.Controls.Count > 0)
            {
                Control control = pageHost.Controls[0];
                pageHost.Controls.RemoveAt(0);
                control.Dispose();
            }

            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            pageHost.Controls.Add(page);
            page.Show();
        }

        private void OpenDashboard()
        {
            string description = _currentUser.Role == UserRole.Guest
                ? "Личный кабинет постояльца: мои бронирования, счета и свободные номера."
                : "Краткая стартовая страница системы отеля.";

            OpenPage(new DashboardForm(_currentUser), "Главная", description);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            try
            {
                OpenDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть главную страницу.\r\n\r\n" + ex.Message);
            }
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            try
            {
                string title = _currentUser.Role == UserRole.Guest ? "Мои бронирования" : "Бронирования";
                string description = _currentUser.Role == UserRole.Guest
                    ? "Поиск свободных номеров, создание собственных бронирований и отмена незаселенных броней."
                    : "Поиск свободных номеров, создание и сопровождение бронирований.";

                OpenPage(new BookingsForm(_currentUser), title, description);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть страницу бронирований.\r\n\r\n" + ex.Message);
            }
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            string description = _currentUser.Role == UserRole.Administrator
                ? "Просмотр номерного фонда и статусов размещения."
                : "Работа с номерным фондом, статусами и карточками номеров.";

            OpenPage(new RoomsForm(_currentUser.Role), "Номера", description);
        }

        private void btnRoomTypes_Click(object sender, EventArgs e)
        {
            OpenPage(new RoomTypesForm(), "Типы номеров", "Категории номеров, описания и стоимость проживания.");
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            OpenPage(new UsersForm(), "Пользователи", "Учетные записи сотрудников и постояльцев, роли и активность.");
        }

        private void btnInvoices_Click(object sender, EventArgs e)
        {
            try
            {
                string title = _currentUser.Role == UserRole.Guest ? "Мои счета" : (_currentUser.Role == UserRole.Manager ? "Счета и отчеты" : "Счета");
                string description = _currentUser.Role == UserRole.Guest
                    ? "Личный список счетов по вашим бронированиям."
                    : (_currentUser.Role == UserRole.Manager
                        ? "Просмотр счетов и отчет по доходам за период."
                        : "Просмотр и сопровождение счетов по бронированиям.");

                OpenPage(new InvoicesReportForm(_currentUser), title, description);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть страницу счетов.\r\n\r\n" + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}