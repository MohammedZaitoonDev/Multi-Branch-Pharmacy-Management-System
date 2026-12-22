# Multi-Branch Pharmacy Management System

> **Project Status:** Active Development — Core Domain Layer (Product Hierarchy, FEFO Inventory Engine, and RBAC Security) implemented.

A modular **C# / .NET** backend domain engine for managing pharmacy operations across branches. The project focuses on clean object-oriented architecture, strict invariant enforcement, batch-level expiry tracking with **FEFO (First-Expired, First-Out)** stock deduction, LINQ-based operational reporting, and bitwise **Role-Based Access Control (RBAC)**.

---

## Implemented Features (Core Domain Layer)

### 1. Product Domain Hierarchy (`Domain/Items/`)
- **`Item` (Abstract Base Class):** Enforces core invariants (positive ID, non-empty name, positive selling price) and defines whether an item requires expiry tracking (`RequiresExpiryTracking`).
- **`Medicine`:** Tracks `ActiveIngredient`, `PrescriptionOnly`, and `FridgeItem` requirements (expiry tracking enabled).
- **`MakeUp`:** Tracks `Brand` and `SkinType` with a default fallback to `"All skin types"` (expiry tracking enabled).
- **`Supply`:** Represents non-expiring pharmacy supplies (expiry tracking disabled).

### 2. Batch-Level Inventory & FEFO Engine (`Domain/Inventory/`)
- **`Batch`:** Encapsulates batch ID, stock quantity, unit `CostPrice`, optional `ExpiryDate`, and live expiration status (`IsExpired`), validating against negative quantities, invalid costs, and already-expired stock on creation.
- **`InventoryItem`:**
  - Maintains expiry-sorted batches for tracked items and exposes read-only collections (`IReadOnlyCollection<Batch>`) to protect encapsulation.
  - **FEFO Stock Deduction (`DeductQuantity`):** Deducts stock starting from the earliest non-expired batch, skips expired batches, removes depleted batches automatically, and returns the exact deducted inventory cost.
  - **Expired Loss Accounting (`RemoveExpiredBatches`):** Purges expired batches and calculates total financial loss based on each batch's `CostPrice`.
  - **Low-Stock Monitoring:** Tracks `AvailableQuantity`, `ExpiredQuantity`, and `IsLowStock` against a configurable `ReorderLevel`.
- **`Inventory`:**
  - Backed by a `Dictionary<int, InventoryItem>` for $O(1)$ item lookups by product ID.
  - Supports stock receiving (`ReceiveStock`), deduction (`DeductStock`), and global expired-batch cleanup (`RemoveAllExpiredBatches`).
  - **LINQ Reporting Queries:**
    - `GetLowStockItems()` — items at or below reorder threshold, ordered by lowest available quantity.
    - `GetItemsByName(string)` — case-insensitive substring search.
    - `GetExpiringSoonBatches(int daysThreshold)` — active batches expiring within a configurable number of days, sorted by nearest expiry date.

### 3. Role-Based Access Control & Security (`Domain/Security/`)
- **Bitwise `[Flags]` Permissions (`Permissions`):** Fine-grained permission flags (`PerformSale`, `PerformReturn`, `ManageUsers`, `DefineProduct`, `ManageBranches`, `TransferStock`, `ViewFinancialReports`, `ReceiveStock`).
- **Extensible Role Hierarchy (`Role`, `AdminRole`, `PharmacistRole`):** Uses `Enum.HasFlag` to authorize actions per role.
- **`User`:** Validates credentials (minimum 6-character password), hashes passwords using **SHA-256** (`SHA256.HashData`), and exposes `CheckPassword` and `CanDo(Permissions)` authorization checks.

---

## Project Structure

```text
PharmacyManagementSystem/
├── PharmacyManagementSystem.csproj    # Project configuration (.NET 10.0)
├── Program.cs                         # Application entry point
└── Domain/
    ├── Items/
    │   ├── Item.cs                    # Abstract base product with invariant validation
    │   ├── Medicine.cs                # Prescription & cold-chain medication entity
    │   ├── MakeUp.cs                  # Cosmetic product entity
    │   └── Supply.cs                  # Non-expiring supply entity
    ├── Inventory/
    │   ├── Batch.cs                   # Batch quantity, cost price, and expiry state
    │   ├── InventoryItem.cs           # FEFO deduction, expiry cleanup, and reorder tracking
    │   └── Inventory.cs               # Dictionary-backed inventory store & LINQ queries
    └── Security/
        ├── Permissions.cs             # Bitwise [Flags] permission definitions
        ├── Role.cs                    # Abstract role with HasPermission check
        ├── AdminRole.cs               # Full-access admin role
        ├── PharmacistRole.cs          # Sales, returns, and stock receiving role
        └── User.cs                    # User entity with SHA-256 hashing & authorization
```

---

## Roadmap

- [x] Core product hierarchy with strict domain invariants (`Item`, `Medicine`, `MakeUp`, `Supply`)
- [x] Batch-level FEFO inventory engine and expired-stock financial loss calculation
- [x] LINQ reporting queries (low stock, expiring soon, search)
- [x] Bitwise RBAC security module and SHA-256 password hashing
- [ ] Multi-branch management (`Branch` entity & inter-branch stock transfers)
- [ ] Sales, returns, and invoice transaction workflows
- [ ] Unit testing suite (xUnit) covering FEFO edge cases and RBAC rules
- [ ] Persistent storage integration (SQL Server / EF Core) & REST API layer

---

## Getting Started

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)

### Build & Run
```bash
git clone [https://github.com/MohammedZaitoonDev/Multi-Branch-Pharmacy-Management-System.git](https://github.com/MohammedZaitoonDev/Multi-Branch-Pharmacy-Management-System.git)
cd Multi-Branch-Pharmacy-Management-System
dotnet build
dotnet run --project PharmacyManagementSystem
```

---

## Tech Stack
- **Language:** C#
- **Framework:** .NET 10.0
- **Core Concepts:** OOP, Domain Modeling, LINQ, Bitwise Flags RBAC, SHA-256 Cryptography
