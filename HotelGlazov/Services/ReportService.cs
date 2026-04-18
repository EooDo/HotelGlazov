using System;
using System.Data;
using System.Linq;

namespace HotelGlazov.Services
{
    public class ReportService
    {
        public DataTable GetRooms()
        {
            var dataSet = DbManager.LoadDataSet();
            var rooms = dataSet.Tables["Rooms"];
            var roomStates = dataSet.Tables["RoomStates"];

            var table = new DataTable();
            table.Columns.Add("Этаж", typeof(string));
            table.Columns.Add("Номер", typeof(string));
            table.Columns.Add("Категория", typeof(string));
            table.Columns.Add("Статус", typeof(string));
            table.Columns.Add("ДатаВыезда", typeof(string));

            var query = from room in rooms.Rows.Cast<DataRow>()
                        join state in roomStates.Rows.Cast<DataRow>()
                            on Convert.ToInt32(room["Id"]) equals Convert.ToInt32(state["RoomId"]) into stateJoin
                        from state in stateJoin.DefaultIfEmpty()
                        orderby Convert.ToString(room["RoomNumber"])
                        select new
                        {
                            FloorName = Convert.ToString(room["FloorName"]),
                            RoomNumber = Convert.ToString(room["RoomNumber"]),
                            Category = Convert.ToString(room["Category"]),
                            Status = state == null ? string.Empty : Convert.ToString(state["StatusName"]),
                            CheckoutDate = state == null ? string.Empty : Convert.ToString(state["CheckoutDate"])
                        };

            foreach (var item in query)
            {
                table.Rows.Add(item.FloorName, item.RoomNumber, item.Category, item.Status, item.CheckoutDate);
            }

            return table;
        }

        public decimal CalculateOccupancyPercent(DateTime reportDate)
        {
            var dataSet = DbManager.LoadDataSet();
            var rooms = dataSet.Tables["Rooms"];
            var stays = dataSet.Tables["Stays"];

            if (rooms.Rows.Count == 0)
            {
                return 0m;
            }

            var occupiedCount = stays.Rows.Cast<DataRow>().Count(row =>
            {
                DateTime checkInDate;
                DateTime checkOutDate;
                var hasCheckIn = DateTime.TryParse(Convert.ToString(row["CheckInDate"]), out checkInDate);
                var hasCheckOut = DateTime.TryParse(Convert.ToString(row["CheckOutDate"]), out checkOutDate);

                if (!hasCheckIn)
                {
                    return false;
                }

                var startsBeforeOrOnDate = checkInDate.Date <= reportDate.Date;
                var endsAfterDate = !hasCheckOut || checkOutDate.Date > reportDate.Date;
                return startsBeforeOrOnDate && endsAfterDate;
            });

            return Math.Round(occupiedCount * 100m / rooms.Rows.Count, 2);
        }
    }
}
