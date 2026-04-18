using System;
using System.Data;
using System.IO;

namespace HotelGlazov.Services
{
    public static class DbManager
    {
        private static readonly object SyncRoot = new object();

        private static readonly string DatabasePath =
            Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../hotel.db"));

        public static string GetDatabasePath()
        {
            return DatabasePath;
        }

        public static void EnsureDatabase()
        {
            if (File.Exists(DatabasePath))
            {
                return;
            }

            var sourcePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db"));

            Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath) ?? AppDomain.CurrentDomain.BaseDirectory);

            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, DatabasePath, true);
                return;
            }

            var dataSet = CreateEmptyDataSet();
            SeedData(dataSet);
            SaveDataSet(dataSet);
        }

        public static DataSet LoadDataSet()
        {
            lock (SyncRoot)
            {
                EnsureDatabase();

                var dataSet = CreateEmptyDataSet();
                dataSet.ReadXml(DatabasePath, XmlReadMode.InferSchema);
                return dataSet;
            }
        }

        public static void SaveDataSet(DataSet dataSet)
        {
            lock (SyncRoot)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath) ?? AppDomain.CurrentDomain.BaseDirectory);
                dataSet.WriteXml(DatabasePath, XmlWriteMode.WriteSchema);
            }
        }

        private static DataSet CreateEmptyDataSet()
        {
            var dataSet = new DataSet("HotelGlazovData");

            var users = new DataTable("Users");
            users.Columns.Add("Id", typeof(int));
            users.Columns.Add("Login", typeof(string));
            users.Columns.Add("Password", typeof(string));
            users.Columns.Add("Role", typeof(string));
            users.Columns.Add("IsBlocked", typeof(bool));
            users.Columns.Add("FailedAttempts", typeof(int));
            users.Columns.Add("LastLogin", typeof(string));
            users.Columns.Add("FirstLogin", typeof(bool));
            users.Columns.Add("FullName", typeof(string));
            users.PrimaryKey = new[] { users.Columns["Id"] };
            users.Columns["Id"].AutoIncrement = true;
            users.Columns["Id"].AutoIncrementSeed = 1;
            users.Columns["Id"].AutoIncrementStep = 1;

            var rooms = new DataTable("Rooms");
            rooms.Columns.Add("Id", typeof(int));
            rooms.Columns.Add("FloorName", typeof(string));
            rooms.Columns.Add("RoomNumber", typeof(string));
            rooms.Columns.Add("Category", typeof(string));
            rooms.PrimaryKey = new[] { rooms.Columns["Id"] };

            var roomStates = new DataTable("RoomStates");
            roomStates.Columns.Add("RoomId", typeof(int));
            roomStates.Columns.Add("StatusName", typeof(string));
            roomStates.Columns.Add("CheckoutDate", typeof(string));
            roomStates.PrimaryKey = new[] { roomStates.Columns["RoomId"] };

            var stays = new DataTable("Stays");
            stays.Columns.Add("Id", typeof(int));
            stays.Columns.Add("RoomId", typeof(int));
            stays.Columns.Add("GuestName", typeof(string));
            stays.Columns.Add("CheckInDate", typeof(string));
            stays.Columns.Add("CheckOutDate", typeof(string));
            stays.PrimaryKey = new[] { stays.Columns["Id"] };
            stays.Columns["Id"].AutoIncrement = true;
            stays.Columns["Id"].AutoIncrementSeed = 1;
            stays.Columns["Id"].AutoIncrementStep = 1;

            dataSet.Tables.Add(users);
            dataSet.Tables.Add(rooms);
            dataSet.Tables.Add(roomStates);
            dataSet.Tables.Add(stays);

            return dataSet;
        }

        private static void SeedData(DataSet dataSet)
        {
            var users = dataSet.Tables["Users"];
            users.Rows.Add(1, "admin", "admin123", "Администратор", false, 0, "2025-02-25 09:00:00", false, "Системный администратор");
            users.Rows.Add(2, "manager", "manager123", "Пользователь", false, 0, "2025-02-28 10:30:00", false, "Менеджер гостиницы");
            users.Rows.Add(3, "blocked", "blocked123", "Пользователь", true, 3, "2025-01-01 08:00:00", false, "Заблокированный пользователь");
            users.Rows.Add(4, "newuser", "new123", "Пользователь", false, 0, string.Empty, true, "Новый сотрудник");

            var rooms = dataSet.Tables["Rooms"];
            rooms.Rows.Add(1, "1 этаж", "101", "Стандарт");
            rooms.Rows.Add(2, "1 этаж", "102", "Стандарт");
            rooms.Rows.Add(3, "1 этаж", "103", "Комфорт");
            rooms.Rows.Add(4, "2 этаж", "201", "Люкс");
            rooms.Rows.Add(5, "2 этаж", "202", "Стандарт");
            rooms.Rows.Add(6, "2 этаж", "203", "Комфорт");

            var roomStates = dataSet.Tables["RoomStates"];
            roomStates.Rows.Add(1, "Занят", "2025-03-03");
            roomStates.Rows.Add(2, "Чистый", string.Empty);
            roomStates.Rows.Add(3, "Назначен к уборке", "2025-03-01");
            roomStates.Rows.Add(4, "Занят", "2025-03-02");
            roomStates.Rows.Add(5, "Грязный", "2025-03-01");
            roomStates.Rows.Add(6, "Чистый", string.Empty);

            var stays = dataSet.Tables["Stays"];
            stays.Rows.Add(1, 1, "Иванов И.И.", "2025-02-27", "2025-03-03");
            stays.Rows.Add(2, 4, "Петров П.П.", "2025-02-28", "2025-03-02");
            stays.Rows.Add(3, 3, "Сидорова А.В.", "2025-03-01", "2025-03-05");
        }
    }
}
