using System;
using System.Data;
using HotelGlazov.Models;

namespace HotelGlazov.Services
{
    public class AuthService
    {
        public UserInfo Authenticate(string login, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            DataSet dataSet = DbManager.LoadDataSet();
            DataTable users = dataSet.Tables["Users"];
            DataRow row = null;
            foreach (DataRow item in users.Rows)
            {
                if (string.Equals(item["Login"].ToString(), login, StringComparison.OrdinalIgnoreCase))
                {
                    row = item;
                    break;
                }
            }

            if (row == null)
            {
                errorMessage = "Неверный логин или пароль.";
                return null;
            }

            UserInfo user = MapUser(row);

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
                int attempts = Convert.ToInt32(row["FailedAttempts"]) + 1;
                row["FailedAttempts"] = attempts;
                if (attempts >= 3)
                {
                    row["IsBlocked"] = true;
                    errorMessage = "Вы заблокированы. Обратитесь к администратору";
                }
                else
                {
                    errorMessage = "Неверный логин или пароль.";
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

            DataSet dataSet = DbManager.LoadDataSet();
            DataTable users = dataSet.Tables["Users"];
            DataRow row = users.Rows.Find(userId);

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

            if (string.IsNullOrWhiteSpace(newPassword) || currentPassword == newPassword)
            {
                errorMessage = "Новый пароль должен отличаться от текущего и не может быть пустым.";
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
