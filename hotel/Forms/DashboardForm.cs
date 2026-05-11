using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using hotel.Data;
using hotel.Models;
using hotel.Repositories;
using hotel.UI;

namespace hotel.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly DashboardRepository _repository;
        private readonly UserAccount _currentUser;
        private readonly DataGridView _leftGrid = new DataGridView();
        private readonly DataGridView _rightGrid = new DataGridView();
        private readonly Label _emptyLeft = new Label();
        private readonly Label _emptyRight = new Label();
        private GroupBox _leftBox;
        private GroupBox _rightBox;

        public DashboardForm()
            : this(null)
        {
        }

        public DashboardForm(UserAccount currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            AppTheme.ApplyToForm(this);
            AppTheme.ApplyDashboardCards(groupBox1, groupBox2, groupBox3);

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _repository = new DashboardRepository(new PostgresConnectionFactory());
                BuildDetailsArea();
                Load += DashboardForm_Load;
            }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (_currentUser != null && _currentUser.Role == UserRole.Guest && _currentUser.GuestId.HasValue)
                {
                    var counts = _repository.GetGuestCounts(_currentUser.GuestId.Value);
                    groupBox2.Text = "Мои активные бронирования";
                    groupBox3.Text = "Мои счета";
                    groupBox4.Text = "Полезная информация";
                    if (_leftBox != null) _leftBox.Text = "Мои последние бронирования";
                    if (_rightBox != null) _rightBox.Text = "Мои последние счета";
                    lblInfo.Text = "На этой странице показаны ваши показатели и последние записи по бронированиям и счетам. Для нового заказа переходите в раздел «Мои бронирования».";
                    lblFreeRoomsValue.Text = counts.FreeRooms.ToString();
                    lblBookingsValue.Text = counts.ActiveBookings.ToString();
                    lblInvoicesValue.Text = counts.Invoices.ToString();
                    LoadGridData(_leftGrid, _emptyLeft, _repository.GetLatestBookings(_currentUser.GuestId, 5), "У вас пока нет бронирований.");
                    LoadGridData(_rightGrid, _emptyRight, _repository.GetLatestInvoices(_currentUser.GuestId, 5), "У вас пока нет счетов.");
                    return;
                }

                var summary = _repository.GetCounts();
                groupBox2.Text = "Новые и активные бронирования";
                groupBox3.Text = "Всего счетов";
                groupBox4.Text = "Оперативная сводка";
                if (_leftBox != null) _leftBox.Text = "Последние бронирования";
                if (_rightBox != null) _rightBox.Text = "Последние счета";
                lblInfo.Text = "На главной странице показаны ключевые показатели системы. Ниже выведены последние бронирования и последние счета, чтобы менеджеру и администратору было удобно сразу видеть рабочую картину.";
                lblFreeRoomsValue.Text = summary.FreeRooms.ToString();
                lblBookingsValue.Text = summary.ActiveBookings.ToString();
                lblInvoicesValue.Text = summary.Invoices.ToString();
                LoadGridData(_leftGrid, _emptyLeft, _repository.GetLatestBookings(null, 7), "Пока нет данных о бронированиях.");
                LoadGridData(_rightGrid, _emptyRight, _repository.GetLatestInvoices(null, 7), "Пока нет данных по счетам.");
            }
            catch (Exception ex)
            {
                lblInfo.Text = "Не удалось загрузить сводку: " + ex.Message;
            }
        }

        private void BuildDetailsArea()
        {
            groupBox4.Controls.Clear();

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblInfo.Dock = DockStyle.Fill;
            lblInfo.MaximumSize = new Size(1200, 0);
            lblInfo.Padding = new Padding(10, 8, 10, 8);
            lblInfo.Margin = new Padding(6);
            layout.Controls.Add(lblInfo, 0, 0);
            layout.SetColumnSpan(lblInfo, 2);

            _leftBox = CreateGridBox(_leftGrid, _emptyLeft, "Последние бронирования");
            _rightBox = CreateGridBox(_rightGrid, _emptyRight, "Последние счета");
            layout.Controls.Add(_leftBox, 0, 1);
            layout.Controls.Add(_rightBox, 1, 1);

            groupBox4.Controls.Add(layout);
        }

        private static GroupBox CreateGridBox(DataGridView grid, Label emptyLabel, string title)
        {
            GroupBox box = new GroupBox();
            box.Text = title;
            box.Dock = DockStyle.Fill;
            box.Margin = new Padding(8);

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            emptyLabel.Dock = DockStyle.Fill;
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            emptyLabel.ForeColor = Color.DimGray;
            emptyLabel.Visible = false;

            panel.Controls.Add(grid);
            panel.Controls.Add(emptyLabel);
            box.Controls.Add(panel);
            return box;
        }

        private static void LoadGridData(DataGridView grid, Label emptyLabel, DataTable table, string emptyText)
        {
            grid.DataSource = table;
            bool hasRows = table != null && table.Rows.Count > 0;
            grid.Visible = hasRows;
            emptyLabel.Visible = !hasRows;
            emptyLabel.Text = emptyText;

            if (!hasRows || grid.Columns.Count == 0)
            {
                return;
            }

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
    }
}