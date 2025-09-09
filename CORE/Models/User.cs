namespace Core.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } // IC_Lecturer, Approver, Admin
        public string Department { get; set; }
        public string PasswordHash { get; set; }
    }
}