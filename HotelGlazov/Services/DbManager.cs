using System;
using System.Data;
using System.IO;

namespace HotelGlazov.Services
{
    public static class DbManager
    {
        private static readonly string Folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string DatabasePath = Path.Combine(Folder, "hotel.db");

        public static void EnsureDatabase()
        {
            if (File.Exists(DatabasePath))
                return;

            Directory.CreateDirectory(Folder);
            string sample = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db");
            File.Copy(sample, DatabasePath);
        }

        public static DataSet LoadDataSet()
        {
            EnsureDatabase();
            DataSet data = CreateEmptyDataSet();
            data.ReadXml(DatabasePath, XmlReadMode.IgnoreSchema);
            return data;
        }

        public static void SaveDataSet(DataSet data)
        {
            string temp = DatabasePath + ".tmp";
            data.WriteXml(temp);
            File.Replace(temp, DatabasePath, null);
        }

        private static DataSet CreateEmptyDataSet()
        {
            DataSet dataSet = new DataSet("HotelGlazovData");

            DataTable users = new DataTable("Users");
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

            DataTable rooms = new DataTable("Rooms");
            rooms.Columns.Add("Id", typeof(int));
            rooms.Columns.Add("FloorName", typeof(string));
            rooms.Columns.Add("RoomNumber", typeof(string));
            rooms.Columns.Add("Category", typeof(string));
            rooms.PrimaryKey = new[] { rooms.Columns["Id"] };

            DataTable roomStates = new DataTable("RoomStates");
            roomStates.Columns.Add("RoomId", typeof(int));
            roomStates.Columns.Add("StatusName", typeof(string));
            roomStates.Columns.Add("CheckoutDate", typeof(string));
            roomStates.PrimaryKey = new[] { roomStates.Columns["RoomId"] };

            DataTable stays = new DataTable("Stays");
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

    }
}
