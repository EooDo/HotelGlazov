using System;
using System.Windows.Forms;
using HotelGlazov.Models;
using HotelGlazov.Services;

namespace HotelGlazov.Forms
{
    public partial class AdminForm : Form
    {
        private readonly UserInfo _currentUser;
        private readonly UserService _userService = new UserService();
        private readonly ReportService _reportService = new ReportService();

        public AdminForm(UserInfo currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            lblAdminInfo.Text = "Текущий пользователь: " + _currentUser.Login + " (" + _currentUser.Role + ")";
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            dtpReportDate.Value = new DateTime(2025, 3, 1);
            LoadUsers();
            LoadRooms();
            UpdatePercent();
        }

        private void LoadUsers()
        {
            gridUsers.DataSource = _userService.GetUsers();
            gridUsers.AutoResizeColumns();
        }

        private void LoadRooms()
        {
            gridRooms.DataSource = _reportService.GetRooms();
            gridRooms.AutoResizeColumns();
        }

        private void UpdatePercent()
        {
            var percent = _reportService.CalculateOccupancyPercent(dtpReportDate.Value.Date);
            lblPercentValue.Text = percent.ToString("0.00") + " %";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
            LoadRooms();
            UpdatePercent();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var form = new UserEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите пользователя в таблице.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var userId = Convert.ToInt32(gridUsers.CurrentRow.Cells["Id"].Value);

            using (var form = new UserEditForm(userId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnUnblock_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите пользователя в таблице.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var userId = Convert.ToInt32(gridUsers.CurrentRow.Cells["Id"].Value);
            _userService.UnblockUser(userId);

            MessageBox.Show(
                "Пользователь разблокирован.",
                "Информация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadUsers();
        }

        private void dtpReportDate_ValueChanged(object sender, EventArgs e)
        {
            UpdatePercent();
        }
    }
}
