using PharmacyManagementSystem.Domain.Items;

namespace PharmacyManagementSystem.Domain.Inventory
{
    public class InventoryItem
    {
        public Item Item { get; }
        public int ReorderLevel { get; private set; }
        private readonly List<Batch> _batches;
        public IReadOnlyCollection<Batch> Batches => _batches.AsReadOnly();

        public int AvailableQuantity => _batches
            .Where(b => !b.IsExpired)
            .Sum(b => b.Quantity);
        public int ExpiredQuantity => _batches
            .Where (b => b.IsExpired)
            .Sum(b => b.Quantity);
        public bool IsLowStock => AvailableQuantity <= ReorderLevel;

        public InventoryItem(Item item, int reorderLevel = 3)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "Item can not be null");
            }

            Item = item;
            UpdateReorderLevel(reorderLevel);
            _batches = new List<Batch>();
        }

        public void AddBatch(Batch batch)
        {
            if (batch is null)
            {
                throw new ArgumentNullException(nameof(batch), "batch can not be null");
            }
            if (Item.RequiresExpiryTracking && !batch.ExpiryDate.HasValue)
            {
                throw new ArgumentException("Batch expiry date must have a value for this item", nameof(batch));
            }
            if (batch.IsExpired)
            {
                throw new InvalidOperationException("Can not add an expired batch");
            }
            if (_batches.Any(b => b.BatchID.Equals(batch.BatchID, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Batch '{batch.BatchID}' already exists for this item");
            }

            _batches.Add(batch);
            if (Item.RequiresExpiryTracking)
            {
                _batches.Sort((a, b) => Nullable.Compare(a.ExpiryDate?.Date, b.ExpiryDate?.Date));
            }
        }
        public decimal DeductQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "The quantity must be greater than zero");
            }
            if (quantity > AvailableQuantity)
            {
                throw new InvalidOperationException("The quantity of the item is not enough");
            }

            int index = 0;
            decimal cost = 0;
            while (quantity > 0)
            {
                var currentBatch = _batches[index];
                if (currentBatch.IsExpired)
                {
                    index++;
                    continue;
                }

                int deductedQuantityFromCurrentBatch = currentBatch.Quantity >= quantity ? quantity : currentBatch.Quantity;
                cost += deductedQuantityFromCurrentBatch * currentBatch.CostPrice;
                currentBatch.DeductQuantity(deductedQuantityFromCurrentBatch);
                quantity -= deductedQuantityFromCurrentBatch;

                index++;
            }
            _batches.RemoveAll(b => b.Quantity == 0);

            return cost;
        }
        public decimal RemoveExpiredBatches()
        {
            decimal totalLoss = _batches
                .Where(b => b.IsExpired)
                .Sum(b => b.Quantity *  b.CostPrice);

            _batches.RemoveAll(b => b.IsExpired);
            return totalLoss;
        }
        public void UpdateReorderLevel(int reorderLevel)
        {
            if (reorderLevel < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(reorderLevel) ,"The reorder level can not be negative");
            }
            ReorderLevel = reorderLevel;
        }
    }
}
