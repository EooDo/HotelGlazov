namespace HotelGlazov.Forms
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabReport;
        private System.Windows.Forms.DataGridView gridUsers;
        private System.Windows.Forms.DataGridView gridRooms;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnEditUser;
        private System.Windows.Forms.Button btnUnblock;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblAdminInfo;
        private System.Windows.Forms.TableLayoutPanel layoutReport;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Label lblPercentCaption;
        private System.Windows.Forms.Label lblPercentValue;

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
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblAdminInfo = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.gridUsers = new System.Windows.Forms.DataGridView();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnEditUser = new System.Windows.Forms.Button();
            this.btnUnblock = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabReport = new System.Windows.Forms.TabPage();
            this.layoutReport = new System.Windows.Forms.TableLayoutPanel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.lblPercentCaption = new System.Windows.Forms.Label();
            this.lblPercentValue = new System.Windows.Forms.Label();
            this.gridRooms = new System.Windows.Forms.DataGridView();
            this.layoutMain.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.tabReport.SuspendLayout();
            this.layoutReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutMain
            // 
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.lblAdminInfo, 0, 0);
            this.layoutMain.Controls.Add(this.tabControlMain, 0, 1);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 2;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Size = new System.Drawing.Size(1008, 561);
            this.layoutMain.TabIndex = 0;
            // 
            // lblAdminInfo
            // 
            this.lblAdminInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAdminInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdminInfo.Location = new System.Drawing.Point(3, 0);
            this.lblAdminInfo.Name = "lblAdminInfo";
            this.lblAdminInfo.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblAdminInfo.Size = new System.Drawing.Size(1002, 40);
            this.lblAdminInfo.TabIndex = 0;
            this.lblAdminInfo.Text = "Информация";
            this.lblAdminInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabUsers);
            this.tabControlMain.Controls.Add(this.tabReport);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(3, 43);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1002, 515);
            this.tabControlMain.TabIndex = 1;
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.gridUsers);
            this.tabUsers.Controls.Add(this.panelButtons);
            this.tabUsers.Location = new System.Drawing.Point(4, 25);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(8);
            this.tabUsers.Size = new System.Drawing.Size(994, 486);
            this.tabUsers.TabIndex = 0;
            this.tabUsers.Text = "Пользователи";
            this.tabUsers.UseVisualStyleBackColor = true;
            // 
            // gridUsers
            // 
            this.gridUsers.AllowUserToAddRows = false;
            this.gridUsers.AllowUserToDeleteRows = false;
            this.gridUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsers.Location = new System.Drawing.Point(8, 55);
            this.gridUsers.MultiSelect = false;
            this.gridUsers.Name = "gridUsers";
            this.gridUsers.ReadOnly = true;
            this.gridUsers.RowHeadersWidth = 51;
            this.gridUsers.RowTemplate.Height = 24;
            this.gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsers.Size = new System.Drawing.Size(978, 423);
            this.gridUsers.TabIndex = 1;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnAddUser);
            this.panelButtons.Controls.Add(this.btnEditUser);
            this.panelButtons.Controls.Add(this.btnUnblock);
            this.panelButtons.Controls.Add(this.btnRefresh);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(8, 8);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.panelButtons.Size = new System.Drawing.Size(978, 47);
            this.panelButtons.TabIndex = 0;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(3, 3);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(170, 32);
            this.btnAddUser.TabIndex = 0;
            this.btnAddUser.Text = "Добавить пользователя";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnEditUser
            // 
            this.btnEditUser.Location = new System.Drawing.Point(179, 3);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(190, 32);
            this.btnEditUser.TabIndex = 1;
            this.btnEditUser.Text = "Изменить пользователя";
            this.btnEditUser.UseVisualStyleBackColor = true;
            this.btnEditUser.Click += new System.EventHandler(this.btnEditUser_Click);
            // 
            // btnUnblock
            // 
            this.btnUnblock.Location = new System.Drawing.Point(375, 3);
            this.btnUnblock.Name = "btnUnblock";
            this.btnUnblock.Size = new System.Drawing.Size(158, 32);
            this.btnUnblock.TabIndex = 2;
            this.btnUnblock.Text = "Снять блокировку";
            this.btnUnblock.UseVisualStyleBackColor = true;
            this.btnUnblock.Click += new System.EventHandler(this.btnUnblock_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(539, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(131, 32);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Обновить всё";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // tabReport
            // 
            this.tabReport.Controls.Add(this.gridRooms);
            this.tabReport.Controls.Add(this.layoutReport);
            this.tabReport.Location = new System.Drawing.Point(4, 25);
            this.tabReport.Name = "tabReport";
            this.tabReport.Padding = new System.Windows.Forms.Padding(8);
            this.tabReport.Size = new System.Drawing.Size(994, 486);
            this.tabReport.TabIndex = 1;
            this.tabReport.Text = "Номерной фонд";
            this.tabReport.UseVisualStyleBackColor = true;
            // 
            // layoutReport
            // 
            this.layoutReport.ColumnCount = 4;
            this.layoutReport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.layoutReport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.layoutReport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.layoutReport.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutReport.Controls.Add(this.lblDate, 0, 0);
            this.layoutReport.Controls.Add(this.dtpReportDate, 1, 0);
            this.layoutReport.Controls.Add(this.lblPercentCaption, 2, 0);
            this.layoutReport.Controls.Add(this.lblPercentValue, 3, 0);
            this.layoutReport.Dock = System.Windows.Forms.DockStyle.Top;
            this.layoutReport.Location = new System.Drawing.Point(8, 8);
            this.layoutReport.Name = "layoutReport";
            this.layoutReport.RowCount = 1;
            this.layoutReport.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layoutReport.Size = new System.Drawing.Size(978, 40);
            this.layoutReport.TabIndex = 0;
            // 
            // lblDate
            // 
            this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(3, 12);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(95, 16);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Дата отчёта";
            // 
            // dtpReportDate
            // 
            this.dtpReportDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new System.Drawing.Point(113, 9);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(140, 22);
            this.dtpReportDate.TabIndex = 1;
            this.dtpReportDate.ValueChanged += new System.EventHandler(this.dtpReportDate_ValueChanged);
            // 
            // lblPercentCaption
            // 
            this.lblPercentCaption.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPercentCaption.AutoSize = true;
            this.lblPercentCaption.Location = new System.Drawing.Point(273, 12);
            this.lblPercentCaption.Name = "lblPercentCaption";
            this.lblPercentCaption.Size = new System.Drawing.Size(211, 16);
            this.lblPercentCaption.TabIndex = 2;
            this.lblPercentCaption.Text = "Процент загрузки номерного фонда";
            // 
            // lblPercentValue
            // 
            this.lblPercentValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPercentValue.AutoSize = true;
            this.lblPercentValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPercentValue.Location = new System.Drawing.Point(523, 9);
            this.lblPercentValue.Name = "lblPercentValue";
            this.lblPercentValue.Size = new System.Drawing.Size(53, 23);
            this.lblPercentValue.TabIndex = 3;
            this.lblPercentValue.Text = "0.00";
            // 
            // gridRooms
            // 
            this.gridRooms.AllowUserToAddRows = false;
            this.gridRooms.AllowUserToDeleteRows = false;
            this.gridRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRooms.Location = new System.Drawing.Point(8, 48);
            this.gridRooms.Name = "gridRooms";
            this.gridRooms.ReadOnly = true;
            this.gridRooms.RowHeadersWidth = 51;
            this.gridRooms.RowTemplate.Height = 24;
            this.gridRooms.Size = new System.Drawing.Size(978, 430);
            this.gridRooms.TabIndex = 1;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 561);
            this.Controls.Add(this.layoutMain);
            this.MinimumSize = new System.Drawing.Size(1024, 600);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotel Glazov - Рабочий стол администратора";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.layoutMain.ResumeLayout(false);
            this.tabControlMain.ResumeLayout(false);
            this.tabUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.tabReport.ResumeLayout(false);
            this.layoutReport.ResumeLayout(false);
            this.layoutReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
