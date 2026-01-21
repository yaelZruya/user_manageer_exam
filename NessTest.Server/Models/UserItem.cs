namespace NessTest.Server.Models
{
    public class UserItem
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public RoleItem Role { get; set; }
        public string OrganizationLevelName { get; set; }
        public  bool IsActive { get; set; }
        public  DateTime CreateDate { get; set; }
    }
}
