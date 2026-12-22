using PharmacyManagementSystem.Domain.Items;

namespace PharmacyManagementSystem.Domain.Inventory
{
    public class Inventory
    {
        private readonly Dictionary<int, InventoryItem> _items;
        public IReadOnlyCollection<InventoryItem> Items => _items.Values;

        public Inventory()
        {
            _items = new Dictionary<int, InventoryItem>();
        }

        public void ReceiveStock(Item item, Batch batch)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "Inventory item can not be null");
            }
            if (batch is null)
            {
                throw new ArgumentNullException(nameof(batch), "Item batch can not be null");
            }

            if (_items.TryGetValue(item.Id, out InventoryItem? inventoryItem))
            {
                inventoryItem.AddBatch(batch);
            }
            else
            {
                inventoryItem = new InventoryItem(item);
                inventoryItem.AddBatch(batch);
                _items.Add(item.Id, inventoryItem);
            }
        }
        public decimal DeductStock(int itemId, int quantity)
        {
            if (_items.TryGetValue(itemId, out InventoryItem? inventoryItem))
            {
                return inventoryItem.DeductQuantity(quantity);
            }
            
            throw new InvalidOperationException("Item is not found in the inventory");
        }
        public int GetAvailableQuantity(int itemId)
        {
            if (_items.TryGetValue(itemId, out InventoryItem? inventoryItem))
            {
                return inventoryItem.AvailableQuantity;
            }
            return 0;
        }
        public InventoryItem? GetInventoryItem(int itemId)
        {
            _items.TryGetValue(itemId, out InventoryItem? inventoryItem);
            return inventoryItem;
        }
        public int GetExpiredQuantity(int itemId)
        {
            if (_items.TryGetValue(itemId, out InventoryItem? inventoryItem))
            {
                return inventoryItem.ExpiredQuantity;
            }
            return 0;
        }
        public decimal RemoveAllExpiredBatches()
        {
            decimal allLoss = 0;
            foreach (InventoryItem item in _items.Values)
            {
                allLoss += item.RemoveExpiredBatches();
            }
            return allLoss;
        }
        public IReadOnlyCollection<InventoryItem> GetLowStockItems()
        {
            return _items.Values
                .Where(i => i.IsLowStock)
                .OrderBy(i => i.AvailableQuantity)
                .ToList();
        }
        public IReadOnlyCollection<InventoryItem> GetItemsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Item name can not be null or white space", nameof(name));
            }

            string trimmedName = name.Trim();

            return _items.Values
                .Where(i => i.Item.Name.Contains(trimmedName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        public IReadOnlyCollection<(Item Item, Batch Batch)> GetExpiringSoonBatches(int daysThreshold)
        {
            if (daysThreshold <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(daysThreshold), "Day threshold must be positive");
            }
            DateTime threshold = DateTime.Today.AddDays(daysThreshold);

            return _items.Values
                .SelectMany(invItem => invItem.Batches
                .Where(b => !b.IsExpired
                         && b.ExpiryDate.HasValue
                         && b.ExpiryDate.Value.Date <= threshold)
                .Select(b => (item: invItem.Item, batch: b)))
                .OrderBy(x => x.batch.ExpiryDate)
                .ToList();
        }
    }
}
