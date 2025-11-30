namespace SanzidSaadi.Infrastructure
{
    public static class AppSettings
    {
        public static DbSettings DbSettings { get; set; } = new DbSettings();
        public static UserSettings AdminSettings { get; set; } = new UserSettings();
        public static UserSettings UserSettings { get; set; } = new UserSettings();
    }

    public class DbSettings
    {
        public string ConnectionString { get; set; }
    }
    public class UserSettings
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
