namespace HotelGlazov.Forms
{
    partial class UserDesktopForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.TableLayoutPanel layoutTop;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Label lblPercentCaption;
        private System.Windows.Forms.Label lblPercentValue;
        private System.Windows.Forms.DataGridView gridRooms;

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
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.layoutTop = new System.Windows.Forms.TableLayoutPanel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.lblPercentCaption = new System.Windows.Forms.Label();
            this.lblPercentValue = new System.Windows.Forms.Label();
            this.gridRooms = new System.Windows.Forms.DataGridView();
            this.layoutMain.SuspendLayout();
            this.layoutTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutMain
            // 
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.lblUserInfo, 0, 0);
            this.layoutMain.Controls.Add(this.layoutTop, 0, 1);
            this.layoutMain.Controls.Add(this.gridRooms, 0, 2);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 3;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Size = new System.Drawing.Size(884, 511);
            this.layoutMain.TabIndex = 0;
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.Location = new System.Drawing.Point(3, 0);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblUserInfo.Size = new System.Drawing.Size(878, 40);
            this.lblUserInfo.TabIndex = 0;
            this.lblUserInfo.Text = "Пользователь";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // layoutTop
            // 
            this.layoutTop.ColumnCount = 4;
            this.layoutTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.layoutTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.layoutTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.layoutTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutTop.Controls.Add(this.lblDate, 0, 0);
            this.layoutTop.Controls.Add(this.dtpReportDate, 1, 0);
            this.layoutTop.Controls.Add(this.lblPercentCaption, 2, 0);
            this.layoutTop.Controls.Add(this.lblPercentValue, 3, 0);
            this.layoutTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutTop.Location = new System.Drawing.Point(3, 43);
            this.layoutTop.Name = "layoutTop";
            this.layoutTop.RowCount = 1;
            this.layoutTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layoutTop.Size = new System.Drawing.Size(878, 34);
            this.layoutTop.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(3, 9);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(95, 16);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Дата отчёта";
            // 
            // dtpReportDate
            // 
            this.dtpReportDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new System.Drawing.Point(113, 6);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(140, 22);
            this.dtpReportDate.TabIndex = 1;
            this.dtpReportDate.ValueChanged += new System.EventHandler(this.dtpReportDate_ValueChanged);
            // 
            // lblPercentCaption
            // 
            this.lblPercentCaption.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPercentCaption.AutoSize = true;
            this.lblPercentCaption.Location = new System.Drawing.Point(273, 9);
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
            this.lblPercentValue.Location = new System.Drawing.Point(523, 5);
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
            this.gridRooms.Location = new System.Drawing.Point(3, 83);
            this.gridRooms.Name = "gridRooms";
            this.gridRooms.ReadOnly = true;
            this.gridRooms.RowHeadersWidth = 51;
            this.gridRooms.RowTemplate.Height = 24;
            this.gridRooms.Size = new System.Drawing.Size(878, 425);
            this.gridRooms.TabIndex = 2;
            // 
            // UserDesktopForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 511);
            this.Controls.Add(this.layoutMain);
            this.MinimumSize = new System.Drawing.Size(900, 550);
            this.Name = "UserDesktopForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotel Glazov - Рабочий стол пользователя";
            this.Load += new System.EventHandler(this.UserDesktopForm_Load);
            this.layoutMain.ResumeLayout(false);
            this.layoutTop.ResumeLayout(false);
            this.layoutTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
