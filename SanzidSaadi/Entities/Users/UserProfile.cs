namespace SanzidSaadi.Entities.Users
{
    public class UserProfile
    {
        public Guid Id { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Bio { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public AppUser? User { get; set; }
    }
}
