using System;
using System.Windows.Forms;
using HotelGlazov.Models;
using HotelGlazov.Services;

namespace HotelGlazov.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            txtPassword.Clear();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Поля 'Логин' и 'Пароль' обязательны для заполнения.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string errorMessage;
            var user = _authService.Authenticate(login, password, out errorMessage);

            if (user == null)
            {
                MessageBox.Show(
                    errorMessage,
                    "Ошибка авторизации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                "Вы успешно авторизовались",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (user.FirstLogin)
            {
                using (var changePasswordForm = new ChangePasswordForm(user))
                {
                    if (changePasswordForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }
            }

            Hide();

            if (user.Role == "Администратор")
            {
                using (var form = new AdminForm(user))
                {
                    form.ShowDialog();
                }
            }
            else
            {
                using (var form = new UserDesktopForm(user))
                {
                    form.ShowDialog();
                }
            }

            Show();
        }
    }
}
