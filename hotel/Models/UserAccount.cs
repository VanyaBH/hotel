namespace hotel.Models
{
    public class UserAccount
    {
        public int Id { get; set; }

        public string Login { get; set; }

        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

        public string RoleName { get; set; }

        public bool IsActive { get; set; }

        public int? GuestId { get; set; }

        public string GuestDisplayName { get; set; }
    }
}
