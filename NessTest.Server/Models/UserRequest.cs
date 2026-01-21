namespace NessTest.Server.Models
{
    public class UserRequest
    {
        public string Id { get; set; } 
        public string Username { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public int RoleId { get; set; }

        // public int OrganizationlevelsId { get; set; }
    }
}
