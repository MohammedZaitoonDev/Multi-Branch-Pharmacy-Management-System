namespace PharmacyManagementSystem.Domain.Security
{
    [Flags]
    public enum Permissions
    {
        None = 0,
        PerformSale = 1 << 1,
        PerformReturn = 1 << 2,
        ManageUsers = 1 << 3,
        DefineProduct = 1 << 4,
        ManageBranches = 1 << 5,
        TransferStock = 1 << 6,
        ViewFinancialReports = 1 << 7,
        ReceiveStock = 1 << 8,

        ALL = PerformSale | PerformReturn | ManageUsers | DefineProduct | ManageBranches
            | TransferStock | ViewFinancialReports | ReceiveStock

    }
}
