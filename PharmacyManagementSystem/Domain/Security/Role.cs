namespace PharmacyManagementSystem.Domain.Security
{
    public abstract class Role
    {
        public string Name { get; }
        protected Permissions RolePermissions { get; }

        protected Role(string name, Permissions permission)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Role name can not be null or white space", nameof(name));
            }
            Name = name;
            RolePermissions = permission;
        }
        public bool HasPermission(Permissions permission)
        {
            return permission != Permissions.None && RolePermissions.HasFlag(permission);
        }
    }
}
