namespace PharmacyManagementSystem.Domain.Inventory
{
    public class Batch
    {
        public string BatchID {  get; }
        public int Quantity { get; private set; }
        public decimal CostPrice { get; }
        public DateTime? ExpiryDate { get; }
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value.Date <= DateTime.Today;

        public Batch(string batchID, int quantity, decimal costPrice, DateTime? expiryDate)
        {
            if (string.IsNullOrWhiteSpace(batchID))
            {
                throw new ArgumentException("Batch ID can not be null or white space", nameof(batchID));
            }     
            if (costPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(costPrice), "Cost Price must be greater than 0");
            }
            if (expiryDate.HasValue && expiryDate.Value.Date <= DateTime.Today)
            {
                throw new ArgumentOutOfRangeException(nameof(expiryDate), "Expiry Date must be in the future");
            }

            BatchID = batchID.Trim();
            AddQuantity(quantity);
            CostPrice = costPrice;
            ExpiryDate = expiryDate;
        }

        internal void AddQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "quantity must be greater than 0");
            }
            Quantity += quantity;
        }
        internal void DeductQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "quantity must be greater than 0");
            }
            if (quantity > Quantity)
            {
                throw new InvalidOperationException("The quantity in this batch is not enough");
            }
            Quantity -= quantity;
        }
    }
}
