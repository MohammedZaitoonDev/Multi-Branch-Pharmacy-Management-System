namespace PharmacyManagementSystem.Domain.Items
{
    public class Supply : Item
    {
        public Supply(int id, string name, decimal defaultSellingPrice)
            : base(id, name, defaultSellingPrice, false) { }
    }
}
