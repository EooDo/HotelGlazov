using System;
using System.Data;

namespace HotelGlazov.Services
{
    public class ReportService
    {
        public DataTable GetRooms()
        {
            DataSet dataSet = DbManager.LoadDataSet();
            DataTable rooms = dataSet.Tables["Rooms"];
            DataTable roomStates = dataSet.Tables["RoomStates"];

            DataTable table = new DataTable();
            table.Columns.Add("Этаж", typeof(string));
            table.Columns.Add("Номер", typeof(string));
            table.Columns.Add("Категория", typeof(string));
            table.Columns.Add("Статус", typeof(string));
            table.Columns.Add("ДатаВыезда", typeof(string));

            foreach (DataRow room in rooms.Select("", "RoomNumber"))
            {
                DataRow state = roomStates.Rows.Find(room["Id"]);
                string status = "";
                string checkout = "";
                if (state != null)
                {
                    status = state["StatusName"].ToString();
                    checkout = state["CheckoutDate"].ToString();
                }

                table.Rows.Add(room["FloorName"], room["RoomNumber"], room["Category"], status, checkout);
            }

            return table;
        }

        public decimal CalculateOccupancyPercent(DateTime reportDate)
        {
            DataSet dataSet = DbManager.LoadDataSet();
            DataTable rooms = dataSet.Tables["Rooms"];
            DataTable stays = dataSet.Tables["Stays"];

            if (rooms.Rows.Count == 0)
            {
                return 0m;
            }

            int occupiedCount = 0;
            foreach (DataRow room in rooms.Rows)
            {
                foreach (DataRow stay in stays.Rows)
                {
                    if ((int)room["Id"] != (int)stay["RoomId"])
                        continue;

                    DateTime start;
                    if (!DateTime.TryParse(stay["CheckInDate"].ToString(), out start) || start.Date > reportDate.Date)
                        continue;

                    string checkout = stay["CheckOutDate"].ToString();
                    DateTime end;
                    if (checkout != "" && (!DateTime.TryParse(checkout, out end) || end.Date <= reportDate.Date))
                        continue;

                    // Один номер может быть записан на нескольких гостей.
                    occupiedCount++;
                    break;
                }
            }

            return Math.Round(occupiedCount * 100m / rooms.Rows.Count, 2);
        }
    }
}
