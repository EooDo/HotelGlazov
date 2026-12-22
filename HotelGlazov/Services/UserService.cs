using System;
using System.Data;
using HotelGlazov.Models;

namespace HotelGlazov.Services
{
    public class UserService
    {
        public DataTable GetUsers()
        {
            DataSet dataSet = DbManager.LoadDataSet();
            DataTable source = dataSet.Tables["Users"];
            DataTable table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Login", typeof(string));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("Role", typeof(string));
            table.Columns.Add("Заблокирован", typeof(bool));
            table.Columns.Add("Попыток", typeof(int));
            table.Columns.Add("ПоследнийВход", typeof(string));
            table.Columns.Add("ПервыйВход", typeof(bool));

            foreach (DataRow row in source.Select("", "Login"))
            {
                table.Rows.Add(
                    row["Id"],
                    row["Login"],
                    row["FullName"],
                    row["Role"],
                    row["IsBlocked"],
                    row["FailedAttempts"],
                    row["LastLogin"],
                    row["FirstLogin"]);
            }

            return table;
        }

        public bool LoginExists(string login, int excludedUserId = 0)
        {
            DataSet dataSet = DbManager.LoadDataSet();
            foreach (DataRow row in dataSet.Tables["Users"].Rows)
            {
                if ((int)row["Id"] == excludedUserId)
                    continue;

                if (string.Equals(row["Login"].ToString(), login, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public UserEditModel GetUser(int id)
        {
            DataSet dataSet = DbManager.LoadDataSet();
            DataRow row = dataSet.Tables["Users"].Rows.Find(id);

            if (row == null)
            {
                return null;
            }

            return new UserEditModel
            {
                Id = Convert.ToInt32(row["Id"]),
                Login = Convert.ToString(row["Login"]),
                Password = Convert.ToString(row["Password"]),
                Role = Convert.ToString(row["Role"]),
                IsBlocked = Convert.ToBoolean(row["IsBlocked"]),
                FirstLogin = Convert.ToBoolean(row["FirstLogin"]),
                FullName = Convert.ToString(row["FullName"])
            };
        }

        public void AddUser(UserEditModel model)
        {
            DataSet dataSet = DbManager.LoadDataSet();
            DataTable users = dataSet.Tables["Users"];
            users.Rows.Add(
                null,
                model.Login,
                model.Password,
                model.Role,
                model.IsBlocked,
                0,
                string.Empty,
                model.FirstLogin,
                model.FullName);

            DbManager.SaveDataSet(dataSet);
        }

        public void UpdateUser(UserEditModel model)
        {
            DataSet dataSet = DbManager.LoadDataSet();
            DataRow row = dataSet.Tables["Users"].Rows.Find(model.Id);
            if (row == null)
            {
                return;
            }

            row["Login"] = model.Login;
            row["Password"] = model.Password;
            row["Role"] = model.Role;
            if ((bool)row["IsBlocked"] && !model.IsBlocked)
                ResetBlock(row);

            row["IsBlocked"] = model.IsBlocked;
            row["FirstLogin"] = model.FirstLogin;
            row["FullName"] = model.FullName;
            DbManager.SaveDataSet(dataSet);
        }

        public void UnblockUser(int id)
        {
            DataSet dataSet = DbManager.LoadDataSet();
            DataRow row = dataSet.Tables["Users"].Rows.Find(id);
            if (row == null)
            {
                return;
            }

            if ((bool)row["IsBlocked"])
            {
                ResetBlock(row);
                DbManager.SaveDataSet(dataSet);
            }
        }

        private static void ResetBlock(DataRow row)
        {
            row["IsBlocked"] = false;
            row["FailedAttempts"] = 0;
            // Иначе старая дата входа снова приведёт к блокировке.
            row["LastLogin"] = "";
        }
    }
}
