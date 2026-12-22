using System;
using System.Windows.Forms;
using HotelGlazov.Models;
using HotelGlazov.Services;

namespace HotelGlazov.Forms
{
    public partial class UserDesktopForm : Form
    {
        private readonly UserInfo _currentUser;
        private readonly ReportService _reportService = new ReportService();

        public UserDesktopForm(UserInfo currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            lblUserInfo.Text = "Пользователь: " + _currentUser.Login + " (" + _currentUser.Role + ")";
        }

        private void UserDesktopForm_Load(object sender, EventArgs e)
        {
            dtpReportDate.Value = new DateTime(2025, 3, 1);
            gridRooms.DataSource = _reportService.GetRooms();
            UpdatePercent();
        }

        private void dtpReportDate_ValueChanged(object sender, EventArgs e)
        {
            UpdatePercent();
        }

        private void UpdatePercent()
        {
            var percent = _reportService.CalculateOccupancyPercent(dtpReportDate.Value.Date);
            lblPercentValue.Text = percent.ToString("0.00") + " %";
        }
    }
}
