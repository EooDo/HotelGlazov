using System;
using System.Windows.Forms;
using HotelGlazov.Models;
using HotelGlazov.Services;

namespace HotelGlazov.Forms
{
    public partial class ChangePasswordForm : Form
    {
        private readonly UserInfo _user;
        private readonly AuthService _authService = new AuthService();

        public ChangePasswordForm(UserInfo user)
        {
            _user = user;
            InitializeComponent();
            lblInfo.Text = "Первый вход пользователя: " + _user.Login + ". Необходимо сменить пароль.";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show(
                    "Все поля обязательны для заполнения.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show(
                    "Новый пароль и подтверждение не совпадают.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            string errorMessage;
            var success = _authService.ChangePassword(
                _user.Id,
                txtCurrentPassword.Text.Trim(),
                txtNewPassword.Text.Trim(),
                out errorMessage);

            if (!success)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                "Пароль успешно изменён.",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
