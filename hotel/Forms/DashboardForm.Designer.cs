namespace hotel.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblFreeRoomsValue;
        private System.Windows.Forms.Label lblBookingsValue;
        private System.Windows.Forms.Label lblInvoicesValue;
        private System.Windows.Forms.Label lblInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblFreeRoomsValue = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblBookingsValue = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblInvoicesValue = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.334F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.SetColumnSpan(this.groupBox4, 3);
            this.groupBox1.Controls.Add(this.lblFreeRoomsValue);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Margin = new System.Windows.Forms.Padding(8);
            this.groupBox1.Text = "Свободные номера";
            this.lblFreeRoomsValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFreeRoomsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 28F, System.Drawing.FontStyle.Bold);
            this.lblFreeRoomsValue.Text = "0";
            this.lblFreeRoomsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.groupBox2.Controls.Add(this.lblBookingsValue);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Margin = new System.Windows.Forms.Padding(8);
            this.groupBox2.Text = "Новые и активные бронирования";
            this.lblBookingsValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBookingsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 28F, System.Drawing.FontStyle.Bold);
            this.lblBookingsValue.Text = "0";
            this.lblBookingsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.groupBox3.Controls.Add(this.lblInvoicesValue);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Margin = new System.Windows.Forms.Padding(8);
            this.groupBox3.Text = "Всего счетов";
            this.lblInvoicesValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoicesValue.Font = new System.Drawing.Font("Segoe UI Semibold", 28F, System.Drawing.FontStyle.Bold);
            this.lblInvoicesValue.Text = "0";
            this.lblInvoicesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.groupBox4.Controls.Add(this.lblInfo);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Margin = new System.Windows.Forms.Padding(8);
            this.groupBox4.Text = "Краткая сводка";
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInfo.MaximumSize = new System.Drawing.Size(820, 0);
            this.lblInfo.Padding = new System.Windows.Forms.Padding(12);
            this.lblInfo.Text = "На главной странице показаны ключевые показатели системы. Здесь удобно быстро увидеть состояние номерного фонда, количество активных броней и число выставленных счетов.";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
