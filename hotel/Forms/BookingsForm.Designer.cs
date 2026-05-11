namespace hotel.Forms
{
    partial class BookingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.GroupBox groupSearch;
        private System.Windows.Forms.TableLayoutPanel searchLayout;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.ComboBox cmbRoomType;
        private System.Windows.Forms.Button btnFindRooms;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupGuest;
        private System.Windows.Forms.TableLayoutPanel guestLayout;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtPassport;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.GroupBox groupFreeRooms;
        private System.Windows.Forms.DataGridView dgvFreeRooms;
        private System.Windows.Forms.GroupBox groupBookings;
        private System.Windows.Forms.TableLayoutPanel bookingsLayout;
        private System.Windows.Forms.FlowLayoutPanel bookingsActions;
        private System.Windows.Forms.Button btnCreateBooking;
        private System.Windows.Forms.Button btnUpdateGuest;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Button btnCancelBooking;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvBookings;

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
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.groupSearch = new System.Windows.Forms.GroupBox();
            this.searchLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.btnFindRooms = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupGuest = new System.Windows.Forms.GroupBox();
            this.guestLayout = new System.Windows.Forms.TableLayoutPanel();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtPassport = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.groupFreeRooms = new System.Windows.Forms.GroupBox();
            this.dgvFreeRooms = new System.Windows.Forms.DataGridView();
            this.groupBookings = new System.Windows.Forms.GroupBox();
            this.bookingsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.bookingsActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreateBooking = new System.Windows.Forms.Button();
            this.btnUpdateGuest = new System.Windows.Forms.Button();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.rootLayout.SuspendLayout();
            this.groupSearch.SuspendLayout();
            this.searchLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupGuest.SuspendLayout();
            this.guestLayout.SuspendLayout();
            this.groupFreeRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFreeRooms)).BeginInit();
            this.groupBookings.SuspendLayout();
            this.bookingsLayout.SuspendLayout();
            this.bookingsActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.groupSearch, 0, 0);
            this.rootLayout.Controls.Add(this.splitContainer1, 0, 1);
            this.rootLayout.Controls.Add(this.groupBookings, 0, 2);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 3;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 233F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(1100, 700);
            this.rootLayout.TabIndex = 0;
            // 
            // groupSearch
            // 
            this.groupSearch.Controls.Add(this.searchLayout);
            this.groupSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupSearch.Location = new System.Drawing.Point(8, 8);
            this.groupSearch.Margin = new System.Windows.Forms.Padding(8);
            this.groupSearch.Name = "groupSearch";
            this.groupSearch.Size = new System.Drawing.Size(1084, 76);
            this.groupSearch.TabIndex = 0;
            this.groupSearch.TabStop = false;
            this.groupSearch.Text = "Поиск свободных номеров";
            // 
            // searchLayout
            // 
            this.searchLayout.ColumnCount = 7;
            this.searchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.searchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.searchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.searchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.searchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.searchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.searchLayout.Controls.Add(this.lblCheckIn, 0, 0);
            this.searchLayout.Controls.Add(this.dtpCheckIn, 1, 0);
            this.searchLayout.Controls.Add(this.lblCheckOut, 2, 0);
            this.searchLayout.Controls.Add(this.dtpCheckOut, 3, 0);
            this.searchLayout.Controls.Add(this.lblRoomType, 4, 0);
            this.searchLayout.Controls.Add(this.cmbRoomType, 5, 0);
            this.searchLayout.Controls.Add(this.btnFindRooms, 6, 0);
            this.searchLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchLayout.Location = new System.Drawing.Point(3, 21);
            this.searchLayout.Name = "searchLayout";
            this.searchLayout.RowCount = 1;
            this.searchLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchLayout.Size = new System.Drawing.Size(1078, 52);
            this.searchLayout.TabIndex = 0;
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Location = new System.Drawing.Point(3, 17);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(80, 17);
            this.lblCheckIn.TabIndex = 0;
            this.lblCheckIn.Text = "Дата заезда";
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckIn.Location = new System.Drawing.Point(98, 3);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(134, 25);
            this.dtpCheckIn.TabIndex = 1;
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new System.Drawing.Point(238, 17);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(83, 17);
            this.lblCheckOut.TabIndex = 2;
            this.lblCheckOut.Text = "Дата выезда";
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckOut.Location = new System.Drawing.Point(333, 3);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(134, 25);
            this.dtpCheckOut.TabIndex = 3;
            // 
            // lblRoomType
            // 
            this.lblRoomType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Location = new System.Drawing.Point(473, 17);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(79, 17);
            this.lblRoomType.TabIndex = 4;
            this.lblRoomType.Text = "Тип номера";
            // 
            // cmbRoomType
            // 
            this.cmbRoomType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomType.Location = new System.Drawing.Point(563, 3);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(372, 25);
            this.cmbRoomType.TabIndex = 5;
            // 
            // btnFindRooms
            // 
            this.btnFindRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFindRooms.Location = new System.Drawing.Point(941, 3);
            this.btnFindRooms.Name = "btnFindRooms";
            this.btnFindRooms.Size = new System.Drawing.Size(134, 46);
            this.btnFindRooms.TabIndex = 6;
            this.btnFindRooms.Text = "Найти номера";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(8, 92);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupGuest);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupFreeRooms);
            this.splitContainer1.Size = new System.Drawing.Size(1084, 225);
            this.splitContainer1.SplitterDistance = 874;
            this.splitContainer1.TabIndex = 1;
            // 
            // groupGuest
            // 
            this.groupGuest.Controls.Add(this.guestLayout);
            this.groupGuest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupGuest.Location = new System.Drawing.Point(0, 0);
            this.groupGuest.Name = "groupGuest";
            this.groupGuest.Size = new System.Drawing.Size(874, 225);
            this.groupGuest.TabIndex = 0;
            this.groupGuest.TabStop = false;
            this.groupGuest.Text = "Данные гостя";
            // 
            // guestLayout
            // 
            this.guestLayout.ColumnCount = 2;
            this.guestLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.guestLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.guestLayout.Controls.Add(this.txtFirstName, 1, 0);
            this.guestLayout.Controls.Add(this.txtLastName, 1, 1);
            this.guestLayout.Controls.Add(this.txtPassport, 1, 2);
            this.guestLayout.Controls.Add(this.txtPhone, 1, 3);
            this.guestLayout.Controls.Add(this.txtEmail, 1, 4);
            this.guestLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guestLayout.Location = new System.Drawing.Point(3, 21);
            this.guestLayout.Name = "guestLayout";
            this.guestLayout.Padding = new System.Windows.Forms.Padding(6);
            this.guestLayout.RowCount = 5;
            this.guestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.guestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.guestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.guestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.guestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.guestLayout.Size = new System.Drawing.Size(868, 201);
            this.guestLayout.TabIndex = 0;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFirstName.Location = new System.Drawing.Point(129, 9);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(730, 25);
            this.txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            this.txtLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLastName.Location = new System.Drawing.Point(129, 43);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(730, 25);
            this.txtLastName.TabIndex = 3;
            // 
            // txtPassport
            // 
            this.txtPassport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassport.Location = new System.Drawing.Point(129, 77);
            this.txtPassport.Name = "txtPassport";
            this.txtPassport.Size = new System.Drawing.Size(730, 25);
            this.txtPassport.TabIndex = 5;
            // 
            // txtPhone
            // 
            this.txtPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPhone.Location = new System.Drawing.Point(129, 111);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(730, 25);
            this.txtPhone.TabIndex = 7;
            // 
            // txtEmail
            // 
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Location = new System.Drawing.Point(129, 145);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(730, 25);
            this.txtEmail.TabIndex = 9;
            // 
            // groupFreeRooms
            // 
            this.groupFreeRooms.Controls.Add(this.dgvFreeRooms);
            this.groupFreeRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupFreeRooms.Location = new System.Drawing.Point(0, 0);
            this.groupFreeRooms.Name = "groupFreeRooms";
            this.groupFreeRooms.Size = new System.Drawing.Size(206, 225);
            this.groupFreeRooms.TabIndex = 0;
            this.groupFreeRooms.TabStop = false;
            this.groupFreeRooms.Text = "Свободные номера";
            // 
            // dgvFreeRooms
            // 
            this.dgvFreeRooms.AllowUserToAddRows = false;
            this.dgvFreeRooms.AllowUserToDeleteRows = false;
            this.dgvFreeRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFreeRooms.BackgroundColor = System.Drawing.Color.White;
            this.dgvFreeRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFreeRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFreeRooms.Location = new System.Drawing.Point(3, 21);
            this.dgvFreeRooms.MultiSelect = false;
            this.dgvFreeRooms.Name = "dgvFreeRooms";
            this.dgvFreeRooms.ReadOnly = true;
            this.dgvFreeRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFreeRooms.Size = new System.Drawing.Size(200, 201);
            this.dgvFreeRooms.TabIndex = 0;
            // 
            // groupBookings
            // 
            this.groupBookings.Controls.Add(this.bookingsLayout);
            this.groupBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBookings.Location = new System.Drawing.Point(8, 325);
            this.groupBookings.Margin = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.groupBookings.Name = "groupBookings";
            this.groupBookings.Size = new System.Drawing.Size(1084, 367);
            this.groupBookings.TabIndex = 2;
            this.groupBookings.TabStop = false;
            this.groupBookings.Text = "Бронирования";
            // 
            // bookingsLayout
            // 
            this.bookingsLayout.ColumnCount = 1;
            this.bookingsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bookingsLayout.Controls.Add(this.bookingsActions, 0, 0);
            this.bookingsLayout.Controls.Add(this.dgvBookings, 0, 1);
            this.bookingsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bookingsLayout.Location = new System.Drawing.Point(3, 21);
            this.bookingsLayout.Name = "bookingsLayout";
            this.bookingsLayout.RowCount = 2;
            this.bookingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.bookingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bookingsLayout.Size = new System.Drawing.Size(1078, 343);
            this.bookingsLayout.TabIndex = 0;
            // 
            // bookingsActions
            // 
            this.bookingsActions.AutoScroll = true;
            this.bookingsActions.Controls.Add(this.btnCreateBooking);
            this.bookingsActions.Controls.Add(this.btnUpdateGuest);
            this.bookingsActions.Controls.Add(this.btnCheckIn);
            this.bookingsActions.Controls.Add(this.btnCheckOut);
            this.bookingsActions.Controls.Add(this.btnCancelBooking);
            this.bookingsActions.Controls.Add(this.btnRefresh);
            this.bookingsActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bookingsActions.Location = new System.Drawing.Point(3, 3);
            this.bookingsActions.Name = "bookingsActions";
            this.bookingsActions.Size = new System.Drawing.Size(1072, 38);
            this.bookingsActions.TabIndex = 0;
            this.bookingsActions.WrapContents = false;
            // 
            // btnCreateBooking
            // 
            this.btnCreateBooking.AutoSize = true;
            this.btnCreateBooking.Location = new System.Drawing.Point(3, 3);
            this.btnCreateBooking.Name = "btnCreateBooking";
            this.btnCreateBooking.Size = new System.Drawing.Size(159, 27);
            this.btnCreateBooking.TabIndex = 0;
            this.btnCreateBooking.Text = "Создать бронирование";
            // 
            // btnUpdateGuest
            // 
            this.btnUpdateGuest.AutoSize = true;
            this.btnUpdateGuest.Location = new System.Drawing.Point(168, 3);
            this.btnUpdateGuest.Name = "btnUpdateGuest";
            this.btnUpdateGuest.Size = new System.Drawing.Size(116, 27);
            this.btnUpdateGuest.TabIndex = 1;
            this.btnUpdateGuest.Text = "Сохранить гостя";
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.AutoSize = true;
            this.btnCheckIn.Location = new System.Drawing.Point(290, 3);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(75, 27);
            this.btnCheckIn.TabIndex = 2;
            this.btnCheckIn.Text = "Заселить";
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.AutoSize = true;
            this.btnCheckOut.Location = new System.Drawing.Point(371, 3);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(75, 27);
            this.btnCheckOut.TabIndex = 3;
            this.btnCheckOut.Text = "Выселить";
            // 
            // btnCancelBooking
            // 
            this.btnCancelBooking.AutoSize = true;
            this.btnCancelBooking.Location = new System.Drawing.Point(452, 3);
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.Size = new System.Drawing.Size(75, 27);
            this.btnCancelBooking.TabIndex = 4;
            this.btnCancelBooking.Text = "Отменить";
            // 
            // btnRefresh
            // 
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.Location = new System.Drawing.Point(533, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(77, 27);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Обновить";
            // 
            // dgvBookings
            // 
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AllowUserToDeleteRows = false;
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.BackgroundColor = System.Drawing.Color.White;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBookings.Location = new System.Drawing.Point(3, 47);
            this.dgvBookings.MultiSelect = false;
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Size = new System.Drawing.Size(1072, 293);
            this.dgvBookings.TabIndex = 1;
            // 
            // BookingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "BookingsForm";
            this.Text = "BookingsForm";
            this.rootLayout.ResumeLayout(false);
            this.groupSearch.ResumeLayout(false);
            this.searchLayout.ResumeLayout(false);
            this.searchLayout.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupGuest.ResumeLayout(false);
            this.guestLayout.ResumeLayout(false);
            this.guestLayout.PerformLayout();
            this.groupFreeRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFreeRooms)).EndInit();
            this.groupBookings.ResumeLayout(false);
            this.bookingsLayout.ResumeLayout(false);
            this.bookingsActions.ResumeLayout(false);
            this.bookingsActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
