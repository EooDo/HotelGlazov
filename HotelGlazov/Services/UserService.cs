using System;
using System.Data;
using System.Linq;
using HotelGlazov.Models;

namespace HotelGlazov.Services
{
    public class UserService
    {
        public DataTable GetUsers()
        {
            var dataSet = DbManager.LoadDataSet();
            var source = dataSet.Tables["Users"];
            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Login", typeof(string));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("Role", typeof(string));
            table.Columns.Add("Заблокирован", typeof(bool));
            table.Columns.Add("Попыток", typeof(int));
            table.Columns.Add("ПоследнийВход", typeof(string));
            table.Columns.Add("ПервыйВход", typeof(bool));

            foreach (var row in source.Rows.Cast<DataRow>().OrderBy(r => Convert.ToString(r["Login"])))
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
            var dataSet = DbManager.LoadDataSet();
            return dataSet.Tables["Users"].Rows.Cast<DataRow>().Any(r =>
                string.Equals(Convert.ToString(r["Login"]), login, StringComparison.OrdinalIgnoreCase) &&
                Convert.ToInt32(r["Id"]) != excludedUserId);
        }

        public UserEditModel GetUser(int id)
        {
            var dataSet = DbManager.LoadDataSet();
            var row = dataSet.Tables["Users"].Rows.Find(id);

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
            var dataSet = DbManager.LoadDataSet();
            var users = dataSet.Tables["Users"];
            var nextId = users.Rows.Count == 0
                ? 1
                : users.Rows.Cast<DataRow>().Max(r => Convert.ToInt32(r["Id"])) + 1;

            users.Rows.Add(
                nextId,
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
            var dataSet = DbManager.LoadDataSet();
            var row = dataSet.Tables["Users"].Rows.Find(model.Id);
            if (row == null)
            {
                return;
            }

            row["Login"] = model.Login;
            row["Password"] = model.Password;
            row["Role"] = model.Role;
            row["IsBlocked"] = model.IsBlocked;
            row["FirstLogin"] = model.FirstLogin;
            row["FullName"] = model.FullName;
            DbManager.SaveDataSet(dataSet);
        }

        public void UnblockUser(int id)
        {
            var dataSet = DbManager.LoadDataSet();
            var row = dataSet.Tables["Users"].Rows.Find(id);
            if (row == null)
            {
                return;
            }

            row["IsBlocked"] = false;
            row["FailedAttempts"] = 0;
            DbManager.SaveDataSet(dataSet);
        }
    }
}
