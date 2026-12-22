namespace PharmacyManagementSystem.Domain.Items
{
    public class MakeUp : Item
    {
        public string Brand { get; private set; }
        public string SkinType { get; private set; }

        public MakeUp (int id, string name, decimal defaultSellingPrice, string brand, string? skinType = null) 
            : base (id, name, defaultSellingPrice, true)
        {
            if (string.IsNullOrWhiteSpace (brand))
            {
                throw new ArgumentException("Make up brand can not be null or white space", nameof(brand));
            }

            Brand = brand;
            SkinType = string.IsNullOrWhiteSpace(skinType) ? "All skin types" : skinType;
        }
    }
}
