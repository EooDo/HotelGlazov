using System;
using System.Windows.Forms;
using HotelGlazov.Models;
using HotelGlazov.Services;

namespace HotelGlazov.Forms
{
    public partial class UserEditForm : Form
    {
        private readonly int _userId;
        private readonly bool _isEditMode;
        private readonly UserService _userService = new UserService();

        public UserEditForm()
        {
            InitializeComponent();
            _isEditMode = false;
            Text = "Hotel Glazov - Добавление пользователя";
        }

        public UserEditForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _isEditMode = true;
            Text = "Hotel Glazov - Изменение пользователя";
        }

        private void UserEditForm_Load(object sender, EventArgs e)
        {
            cbRole.Items.Clear();
            cbRole.Items.Add("Администратор");
            cbRole.Items.Add("Пользователь");
            cbRole.SelectedIndex = 1;

            if (_isEditMode)
            {
                LoadUser();
            }
        }

        private void LoadUser()
        {
            var user = _userService.GetUser(_userId);

            if (user == null)
            {
                MessageBox.Show(
                    "Пользователь не найден.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            txtLogin.Text = user.Login;
            txtPassword.Text = user.Password;
            txtFullName.Text = user.FullName;
            cbRole.SelectedItem = user.Role;
            chkBlocked.Checked = user.IsBlocked;
            chkFirstLogin.Checked = user.FirstLogin;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(cbRole.Text))
            {
                MessageBox.Show(
                    "Заполните логин, пароль и роль.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_userService.LoginExists(txtLogin.Text.Trim(), _userId))
            {
                MessageBox.Show(
                    "Пользователь с указанным логином уже существует.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            var model = new UserEditModel
            {
                Id = _userId,
                Login = txtLogin.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cbRole.Text,
                IsBlocked = chkBlocked.Checked,
                FirstLogin = chkFirstLogin.Checked
            };

            if (_isEditMode)
            {
                _userService.UpdateUser(model);
            }
            else
            {
                _userService.AddUser(model);
            }

            MessageBox.Show(
                "Данные пользователя сохранены.",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
