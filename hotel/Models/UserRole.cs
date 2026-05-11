namespace hotel.Models
{
    public enum UserRole
    {
        Unknown = 0,
        Manager = 1,
        Administrator = 2,
        Guest = 3
    }

    public static class UserRoleMapper
    {
        public static UserRole FromDatabase(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return UserRole.Unknown;
            }

            string normalized = roleName.Trim().ToLowerInvariant();

            switch (normalized)
            {
                case "manager":
                case "менеджер":
                case "manager hotel":
                    return UserRole.Manager;

                case "administrator":
                case "admin":
                case "администратор":
                case "администратор стойки регистрации":
                    return UserRole.Administrator;

                case "guest":
                case "гость":
                case "постоялец":
                case "клиент":
                    return UserRole.Guest;

                default:
                    return UserRole.Unknown;
            }
        }

        public static string ToDisplayName(UserRole role)
        {
            switch (role)
            {
                case UserRole.Manager:
                    return "Менеджер";
                case UserRole.Administrator:
                    return "Администратор";
                case UserRole.Guest:
                    return "Постоялец";
                default:
                    return "Неизвестная роль";
            }
        }
    }
}
