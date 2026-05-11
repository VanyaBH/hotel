using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using hotel.Data;
using hotel.Models;
using hotel.Repositories;
using hotel.UI;

namespace hotel.Forms
{
    public partial class InvoicesReportForm : Form
    {
        private readonly InvoiceRepository _repository;
        private readonly UserAccount _currentUser;
        private readonly UserRole _currentRole;

        public InvoicesReportForm()
            : this(null)
        {
        }

        public InvoicesReportForm(UserAccount currentUser)
        {
            _currentUser = currentUser;
            _currentRole = currentUser == null ? UserRole.Unknown : currentUser.Role;
            InitializeComponent();
            AppTheme.ApplyToForm(this);

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _repository = new InvoiceRepository(new PostgresConnectionFactory());
                Load += InvoicesReportForm_Load;
                btnBuildReport.Click += btnBuildReport_Click;
                btnRefresh.Click += btnRefresh_Click;
                btnMarkAsPaid.Click += btnMarkAsPaid_Click;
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

        private void InvoicesReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyRolePermissions();
                dtpFrom.Value = DateTime.Today.AddMonths(-1);
                dtpTo.Value = DateTime.Today;
                LoadInvoices();
                BuildReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить страницу счетов.\r\n\r\n" + ex.Message);
            }
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = _currentRole == UserRole.Administrator || _currentRole == UserRole.Unknown;
            bool isManager = _currentRole == UserRole.Manager;

            if (IsGuestRole)
            {
                groupBoxFilters.Visible = false;
                tableLayoutPanel1.RowStyles[0].Height = 0F;
                tableLayoutPanel1.RowStyles[0].SizeType = SizeType.Absolute;
                btnBuildReport.Visible = false;
                btnMarkAsPaid.Visible = false;
                splitContainer1.Panel2Collapsed = true;
                lblTotal.Text = "Общая сумма моих счетов: 0";
                lblPaidCount.Text = "Оплачено моих счетов: 0";
                groupBoxInvoices.Text = "Мои счета";
                return;
            }

            if (isAdmin && !isManager)
            {
                groupBoxFilters.Visible = false;
                tableLayoutPanel1.RowStyles[0].Height = 0F;
                tableLayoutPanel1.RowStyles[0].SizeType = SizeType.Absolute;
                btnBuildReport.Visible = false;
                btnMarkAsPaid.Visible = true;
                btnMarkAsPaid.Enabled = true;
                splitContainer1.Panel2Collapsed = true;
                groupBoxInvoices.Text = "Счета";
                lblTotal.Text = "Общая сумма счетов: 0";
                lblPaidCount.Text = "Оплачено счетов: 0";
                return;
            }

            groupBoxFilters.Visible = true;
            tableLayoutPanel1.RowStyles[0].Height = 92F;
            tableLayoutPanel1.RowStyles[0].SizeType = SizeType.Absolute;
            btnBuildReport.Visible = true;
            btnMarkAsPaid.Visible = false;
            splitContainer1.Panel2Collapsed = false;
            groupBoxInvoices.Text = "Счета";
        }

        private void LoadInvoices()
        {
            dgvInvoices.DataSource = _repository.GetInvoices(CurrentGuestId);
            ConfigureInvoicesGrid();
        }

        private void BuildReport()
        {
            bool isAdmin = _currentRole == UserRole.Administrator || _currentRole == UserRole.Unknown;
            bool isManager = _currentRole == UserRole.Manager;

            if (IsGuestRole)
            {
                if (!CurrentGuestId.HasValue)
                {
                    dgvRevenue.DataSource = null;
                    lblTotal.Text = "Общая сумма моих счетов: 0";
                    lblPaidCount.Text = "Оплачено моих счетов: 0";
                    return;
                }

                var summaryGuest = _repository.GetGuestSummary(CurrentGuestId.Value);
                lblTotal.Text = "Общая сумма моих счетов: " + summaryGuest.TotalAmount.ToString("0.00");
                lblPaidCount.Text = "Оплачено моих счетов: " + summaryGuest.PaidCount;
                return;
            }

            if (isAdmin && !isManager)
            {
                dgvRevenue.DataSource = null;
                UpdateInvoiceSummaryFromGrid();
                return;
            }

            DataTable report = _repository.GetRevenueReport(dtpFrom.Value, dtpTo.Value, chkOnlyPaid.Checked);
            dgvRevenue.DataSource = report;
            ConfigureRevenueGrid();
            var summary = _repository.GetSummary(dtpFrom.Value, dtpTo.Value, chkOnlyPaid.Checked);
            lblTotal.Text = "Общая сумма: " + summary.TotalAmount.ToString("0.00");
            lblPaidCount.Text = "Оплачено бронирований: " + summary.PaidCount;
        }

        private void UpdateInvoiceSummaryFromGrid()
        {
            decimal total = 0m;
            int paidCount = 0;
            DataTable table = dgvInvoices.DataSource as DataTable;
            if (table != null)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (row["Сумма"] != DBNull.Value)
                    {
                        total += Convert.ToDecimal(row["Сумма"]);
                    }

                    if (row["Оплачен"] != DBNull.Value && Convert.ToBoolean(row["Оплачен"]))
                    {
                        paidCount++;
                    }
                }
            }

            lblTotal.Text = "Общая сумма счетов: " + total.ToString("0.00");
            lblPaidCount.Text = "Оплачено счетов: " + paidCount;
        }

        private void ConfigureInvoicesGrid()
        {
            if (dgvInvoices.Columns.Count == 0)
            {
                return;
            }

            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvInvoices.ScrollBars = ScrollBars.Both;
            if (dgvInvoices.Columns.Contains("Код бронирования")) dgvInvoices.Columns["Код бронирования"].Visible = false;
            if (dgvInvoices.Columns.Contains("Оплачен")) dgvInvoices.Columns["Оплачен"].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            if (IsGuestRole && dgvInvoices.Columns.Contains("Гость")) dgvInvoices.Columns["Гость"].Visible = false;
        }

        private void ConfigureRevenueGrid()
        {
            if (dgvRevenue.Columns.Count == 0)
            {
                return;
            }

            dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvRevenue.ScrollBars = ScrollBars.Both;
            if (dgvRevenue.Columns.Contains("Оплачен")) dgvRevenue.Columns["Оплачен"].Visible = false;
        }

        private void btnBuildReport_Click(object sender, EventArgs e)
        {
            try
            {
                BuildReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось построить отчет.\r\n\r\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadInvoices();
                BuildReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось обновить данные.\r\n\r\n" + ex.Message);
            }
        }

        private void btnMarkAsPaid_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvInvoices.CurrentRow == null)
                {
                    MessageBox.Show("Выберите счет.");
                    return;
                }

                int invoiceId = Convert.ToInt32(dgvInvoices.CurrentRow.Cells["Код счета"].Value);
                _repository.MarkAsPaid(invoiceId);
                LoadInvoices();
                BuildReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось отметить счет как оплаченный.\r\n\r\n" + ex.Message);
            }
        }
    }
}