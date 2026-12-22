namespace PharmacyManagementSystem.Domain.Items
{
    public abstract class Item
    {
        public int Id { get; }
        public string Name { get; private set; }
        public decimal DefaultSellingPrice { get; private set; }
        public bool RequiresExpiryTracking { get; }

        protected Item(int id, string name, decimal defaultSellingPrice, bool requiresExpiryTracking)
        {
            if (id <= 0) 
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Item ID must be greater than zero");
            } 
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Item name can not be Null or white space", nameof(name));
            }

            Id = id;
            Name = name;
            UpdatePrice(defaultSellingPrice);
            RequiresExpiryTracking = requiresExpiryTracking;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(newPrice), "Item selling price must be greater than zero");
            }
            DefaultSellingPrice = newPrice;
        }
    }
}
