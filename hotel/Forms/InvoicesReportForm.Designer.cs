namespace hotel.Forms
{
    partial class InvoicesReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBoxFilters;
        private System.Windows.Forms.TableLayoutPanel filtersLayout;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.CheckBox chkOnlyPaid;
        private System.Windows.Forms.Button btnBuildReport;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxInvoices;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.GroupBox groupBoxReport;
        private System.Windows.Forms.DataGridView dgvRevenue;
        private System.Windows.Forms.FlowLayoutPanel bottomPanel;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPaidCount;
        private System.Windows.Forms.Button btnMarkAsPaid;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing){ if(disposing && components!=null) components.Dispose(); base.Dispose(disposing);}        
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            this.filtersLayout = new System.Windows.Forms.TableLayoutPanel();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.chkOnlyPaid = new System.Windows.Forms.CheckBox();
            this.btnBuildReport = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBoxInvoices = new System.Windows.Forms.GroupBox();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.groupBoxReport = new System.Windows.Forms.GroupBox();
            this.dgvRevenue = new System.Windows.Forms.DataGridView();
            this.bottomPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPaidCount = new System.Windows.Forms.Label();
            this.btnMarkAsPaid = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBoxFilters.SuspendLayout();
            this.filtersLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBoxInvoices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            this.groupBoxReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).BeginInit();
            this.bottomPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBoxFilters, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.bottomPanel, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1100, 700);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBoxFilters
            // 
            this.groupBoxFilters.Controls.Add(this.filtersLayout);
            this.groupBoxFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxFilters.Location = new System.Drawing.Point(8, 8);
            this.groupBoxFilters.Margin = new System.Windows.Forms.Padding(8);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Size = new System.Drawing.Size(1084, 76);
            this.groupBoxFilters.TabIndex = 0;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "Фильтры отчета";
            // 
            // filtersLayout
            // 
            this.filtersLayout.ColumnCount = 7;
            this.filtersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.filtersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.filtersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.filtersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.filtersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.filtersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filtersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.filtersLayout.Controls.Add(this.dtpFrom, 1, 0);
            this.filtersLayout.Controls.Add(this.dtpTo, 3, 0);
            this.filtersLayout.Controls.Add(this.chkOnlyPaid, 4, 0);
            this.filtersLayout.Controls.Add(this.btnBuildReport, 6, 0);
            this.filtersLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filtersLayout.Location = new System.Drawing.Point(3, 21);
            this.filtersLayout.Name = "filtersLayout";
            this.filtersLayout.RowCount = 1;
            this.filtersLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            this.filtersLayout.Size = new System.Drawing.Size(1078, 52);
            this.filtersLayout.TabIndex = 0;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(83, 3);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(134, 25);
            this.dtpFrom.TabIndex = 1;
            // 
            // dtpTo
            // 
            this.dtpTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(253, 3);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(134, 25);
            this.dtpTo.TabIndex = 3;
            // 
            // chkOnlyPaid
            // 
            this.chkOnlyPaid.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkOnlyPaid.AutoSize = true;
            this.chkOnlyPaid.Location = new System.Drawing.Point(393, 30);
            this.chkOnlyPaid.Name = "chkOnlyPaid";
            this.chkOnlyPaid.Size = new System.Drawing.Size(144, 21);
            this.chkOnlyPaid.TabIndex = 4;
            this.chkOnlyPaid.Text = "Только оплаченные";
            // 
            // btnBuildReport
            // 
            this.btnBuildReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBuildReport.Location = new System.Drawing.Point(961, 3);
            this.btnBuildReport.Name = "btnBuildReport";
            this.btnBuildReport.Size = new System.Drawing.Size(114, 75);
            this.btnBuildReport.TabIndex = 6;
            this.btnBuildReport.Text = "Построить";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(8, 92);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxInvoices);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxReport);
            this.splitContainer1.Size = new System.Drawing.Size(1084, 556);
            this.splitContainer1.SplitterDistance = 394;
            this.splitContainer1.TabIndex = 1;
            // 
            // groupBoxInvoices
            // 
            this.groupBoxInvoices.Controls.Add(this.dgvInvoices);
            this.groupBoxInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxInvoices.Location = new System.Drawing.Point(0, 0);
            this.groupBoxInvoices.Name = "groupBoxInvoices";
            this.groupBoxInvoices.Size = new System.Drawing.Size(1084, 394);
            this.groupBoxInvoices.TabIndex = 0;
            this.groupBoxInvoices.TabStop = false;
            this.groupBoxInvoices.Text = "Счета";
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.AllowUserToAddRows = false;
            this.dgvInvoices.AllowUserToDeleteRows = false;
            this.dgvInvoices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInvoices.BackgroundColor = System.Drawing.Color.White;
            this.dgvInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInvoices.Location = new System.Drawing.Point(3, 21);
            this.dgvInvoices.MultiSelect = false;
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInvoices.Size = new System.Drawing.Size(1078, 370);
            this.dgvInvoices.TabIndex = 0;
            // 
            // groupBoxReport
            // 
            this.groupBoxReport.Controls.Add(this.dgvRevenue);
            this.groupBoxReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxReport.Location = new System.Drawing.Point(0, 0);
            this.groupBoxReport.Name = "groupBoxReport";
            this.groupBoxReport.Size = new System.Drawing.Size(1084, 158);
            this.groupBoxReport.TabIndex = 0;
            this.groupBoxReport.TabStop = false;
            this.groupBoxReport.Text = "Отчет по доходам";
            // 
            // dgvRevenue
            // 
            this.dgvRevenue.AllowUserToAddRows = false;
            this.dgvRevenue.AllowUserToDeleteRows = false;
            this.dgvRevenue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRevenue.BackgroundColor = System.Drawing.Color.White;
            this.dgvRevenue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRevenue.Location = new System.Drawing.Point(3, 21);
            this.dgvRevenue.MultiSelect = false;
            this.dgvRevenue.Name = "dgvRevenue";
            this.dgvRevenue.ReadOnly = true;
            this.dgvRevenue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRevenue.Size = new System.Drawing.Size(1078, 134);
            this.dgvRevenue.TabIndex = 0;
            // 
            // bottomPanel
            // 
            this.bottomPanel.Controls.Add(this.lblTotal);
            this.bottomPanel.Controls.Add(this.lblPaidCount);
            this.bottomPanel.Controls.Add(this.btnMarkAsPaid);
            this.bottomPanel.Controls.Add(this.btnRefresh);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bottomPanel.Location = new System.Drawing.Point(3, 659);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Size = new System.Drawing.Size(1094, 38);
            this.bottomPanel.TabIndex = 2;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(3, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Padding = new System.Windows.Forms.Padding(0, 8, 16, 0);
            this.lblTotal.Size = new System.Drawing.Size(122, 25);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Общая сумма: 0";
            // 
            // lblPaidCount
            // 
            this.lblPaidCount.AutoSize = true;
            this.lblPaidCount.Location = new System.Drawing.Point(131, 0);
            this.lblPaidCount.Name = "lblPaidCount";
            this.lblPaidCount.Padding = new System.Windows.Forms.Padding(0, 8, 16, 0);
            this.lblPaidCount.Size = new System.Drawing.Size(191, 25);
            this.lblPaidCount.TabIndex = 1;
            this.lblPaidCount.Text = "Оплачено бронирований: 0";
            // 
            // btnMarkAsPaid
            // 
            this.btnMarkAsPaid.AutoSize = true;
            this.btnMarkAsPaid.Location = new System.Drawing.Point(328, 3);
            this.btnMarkAsPaid.Name = "btnMarkAsPaid";
            this.btnMarkAsPaid.Size = new System.Drawing.Size(173, 27);
            this.btnMarkAsPaid.TabIndex = 2;
            this.btnMarkAsPaid.Text = "Отметить как оплаченный";
            // 
            // btnRefresh
            // 
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.Location = new System.Drawing.Point(507, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(77, 27);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Обновить";
            // 
            // InvoicesReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "InvoicesReportForm";
            this.Text = "InvoicesReportForm";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBoxFilters.ResumeLayout(false);
            this.filtersLayout.ResumeLayout(false);
            this.filtersLayout.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBoxInvoices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            this.groupBoxReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).EndInit();
            this.bottomPanel.ResumeLayout(false);
            this.bottomPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
