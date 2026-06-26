using PolicyAuthorizationApi.Enums;

namespace PolicyAuthorizationApi.Models
{
    public class User
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRoles UserRole { get; set; }
        public bool CanViewPolicy { get; set; } = false;
    }
}
