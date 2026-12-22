namespace PharmacyManagementSystem.Domain.Security
{
    public class AdminRole : Role
    {
        public AdminRole() : base ("Admin", Permissions.ALL) { }
    }
}
