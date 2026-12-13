# Coffee Shop Console App

A console application in C# (.NET Framework) that simulates a simple coffee shop. It manages coffee stock, pre-order bookings and invoice generation. Built for Software Construction Lab 12 at Air University.

## Features

- Add Coffee: increase stock
- Subtract Coffee: decrease stock
- Remaining Coffee: view current stock
- Pre-order Booking: reserve cups for a customer (deducted from stock)
- Invoice: generate an invoice from a pre-order ID

## Project Structure

```
CoffeeShopApp/
├── Program.cs      Console menu and user input/output
├── CoffeeShop.cs   Stock management, pre-orders and invoice generation
├── PreOrder.cs     Model for a single pre-order booking
└── Invoice.cs      Model for an invoice with total calculation
```

## Requirements

- Windows
- Visual Studio 2017 or later
- .NET Framework 4.5 or later

## Getting Started

1. Clone the repository:
   ```
   git clone https://github.com/<your-username>/CoffeeShopApp.git
   ```
2. Open the `.sln` file in Visual Studio.
3. Build the solution (`Ctrl + Shift + B`).
4. Run the project (`F5`).

## Usage

The program shows a menu. Enter an option number and follow the prompts.

| Option | Input | Output |
|--------|-------|--------|
| 1. Add Coffee | Quantity | Updated stock |
| 2. Subtract Coffee | Quantity | Updated stock |
| 3. Remaining Coffee | None | Current stock |
| 4. Pre-order Booking | Customer name, quantity | Order ID |
| 5. Invoice | Order ID | Printed invoice |
| 0. Exit | None | Program closes |

The shop starts with 50 cups at 250 per cup. Change these values in `Program.cs`:

```csharp
CoffeeShop shop = new CoffeeShop(50, 250m);
```

## Sample Run

```
===== COFFEE SHOP =====
1. Add Coffee
2. Subtract Coffee
3. Remaining Coffee
4. Pre-order Booking
5. Invoice
0. Exit
Choose an option: 4

Enter customer name: Hammad
Enter quantity: 3
Pre-order booked. Order ID: 1

Choose an option: 5

Enter order ID: 1
========== INVOICE ==========
Order ID   : 1
Customer   : Hammad
Date       : 13-Dec-2026 14:30
Quantity   : 3 cup(s)
Unit Price : 250.00
Total      : 750.00
=============================
```

## Error Handling

- Quantity of zero or less: `Quantity must be greater than zero.`
- Quantity above available stock: `Not enough coffee in stock.`
- Unknown order ID: `No pre-order found with ID ...`
- Empty customer name: `Customer name is required.`
- Non-numeric input: the program asks again.

## Author

Hammad
Software Engineering, Air University, Karachi
