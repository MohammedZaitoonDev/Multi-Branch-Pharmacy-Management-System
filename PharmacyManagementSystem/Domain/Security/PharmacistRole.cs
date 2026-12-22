namespace PharmacyManagementSystem.Domain.Security
{
    public class PharmacistRole : Role
    {
        public PharmacistRole() 
            : base("Pharmacist", Permissions.PerformSale | Permissions.PerformReturn | Permissions.ReceiveStock) { }
    }
}
