namespace HotelGlazov.Models
{
    public class UserEditModel
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public bool IsBlocked { get; set; }
        public bool FirstLogin { get; set; }
        public string FullName { get; set; }
    }
}
