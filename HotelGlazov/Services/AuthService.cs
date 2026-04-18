using System.Linq;
using System;
using System.Data;
using System.Linq;
using HotelGlazov.Models;

namespace HotelGlazov.Services
{
    public class AuthService
    {
        public UserInfo Authenticate(string login, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            var dataSet = DbManager.LoadDataSet();
            var users = dataSet.Tables["Users"];
            var row = users.Rows.Cast<DataRow>().FirstOrDefault(r =>
                string.Equals(Convert.ToString(r["Login"]), login, StringComparison.OrdinalIgnoreCase));

            if (row == null)
            {
                errorMessage = "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
                return null;
            }

            var user = MapUser(row);

            if (user.IsBlocked)
            {
                errorMessage = "Вы заблокированы. Обратитесь к администратору";
                return null;
            }

            DateTime lastLoginValue;
            if (!string.IsNullOrWhiteSpace(user.LastLogin) &&
                DateTime.TryParse(user.LastLogin, out lastLoginValue) &&
                lastLoginValue < DateTime.Now.AddMonths(-1))
            {
                row["IsBlocked"] = true;
                DbManager.SaveDataSet(dataSet);
                errorMessage = "Вы заблокированы. Обратитесь к администратору";
                return null;
            }

            if (!string.Equals(user.Password, password, StringComparison.Ordinal))
            {
                var attempts = Convert.ToInt32(row["FailedAttempts"]) + 1;
                row["FailedAttempts"] = attempts;
                if (attempts >= 3)
                {
                    row["IsBlocked"] = true;
                    errorMessage = "Вы заблокированы. Обратитесь к администратору";
                }
                else
                {
                    errorMessage = "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
                }

                DbManager.SaveDataSet(dataSet);
                return null;
            }

            row["FailedAttempts"] = 0;
            row["LastLogin"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            DbManager.SaveDataSet(dataSet);

            return MapUser(row);
        }

        public bool ChangePassword(int userId, string currentPassword, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            var dataSet = DbManager.LoadDataSet();
            var users = dataSet.Tables["Users"];
            var row = users.Rows.Find(userId);

            if (row == null)
            {
                errorMessage = "Пользователь не найден.";
                return false;
            }

            if (!string.Equals(Convert.ToString(row["Password"]), currentPassword, StringComparison.Ordinal))
            {
                errorMessage = "Текущий пароль введён неверно.";
                return false;
            }

            row["Password"] = newPassword;
            row["FirstLogin"] = false;
            DbManager.SaveDataSet(dataSet);
            return true;
        }

        private static UserInfo MapUser(DataRow row)
        {
            return new UserInfo
            {
                Id = Convert.ToInt32(row["Id"]),
                Login = Convert.ToString(row["Login"]),
                Password = Convert.ToString(row["Password"]),
                Role = Convert.ToString(row["Role"]),
                IsBlocked = Convert.ToBoolean(row["IsBlocked"]),
                FailedAttempts = Convert.ToInt32(row["FailedAttempts"]),
                LastLogin = Convert.ToString(row["LastLogin"]),
                FirstLogin = Convert.ToBoolean(row["FirstLogin"]),
                FullName = Convert.ToString(row["FullName"])
            };
        }
    }
}
