namespace HotelGlazov.Models
{
    public class UserInfo
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public bool IsBlocked { get; set; }
        public int FailedAttempts { get; set; }
        public string LastLogin { get; set; }
        public bool FirstLogin { get; set; }
        public string FullName { get; set; }
    }
}
