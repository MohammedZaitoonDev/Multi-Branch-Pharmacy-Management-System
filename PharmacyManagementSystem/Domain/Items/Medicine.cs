namespace PharmacyManagementSystem.Domain.Items
{
    public class Medicine : Item
    {
        public string ActiveIngredient { get; }
        public bool PrescriptionOnly { get; private set; }
        public bool FridgeItem { get; private set; }

        public Medicine (int id, string name, decimal defaultSellingPrice, string activeIngredient, bool prescriptionOnly, bool fridgeItem) 
            : base (id, name, defaultSellingPrice, true)
        {
            if (string.IsNullOrWhiteSpace(activeIngredient))
            {
                throw new ArgumentException ("Active ingredient can not be null or white space", nameof(activeIngredient));
            }

            ActiveIngredient = activeIngredient;
            PrescriptionOnly = prescriptionOnly;
            FridgeItem = fridgeItem;
        }
    }
}
