# C# Homework Tasks

Two C# console applications (.NET 10) written as homework assignments.
Both live in a single solution: `CSharp-Homework-Tasks.slnx`.

| # | Project | Topics |
|---|---------|--------|
| 1 | [Task1-InterfaceStaticExtension](Task1-InterfaceStaticExtension) | Interfaces, abstract classes, inheritance, extension methods |
| 2 | [Task2-OnlineShopping](Task2-OnlineShopping) | Interfaces, dependency injection via constructor, service classes |

## Task 1 - Bank cards (Interface + Static Extension)

A small card management system.

- `Card` - abstract base class with `Id`, `Balance`, `Bonus` and a validated `CardNumber` (exactly 16 digits).
- `DebitCard` - can only spend the money on the balance.
- `CreditCard` - can spend the balance and then dip into its `Limit`.
- `ICardService` / `CardService` - add cards (duplicate numbers are rejected) and find a card by number.
- `CardExtensions.MaskCardNumber()` - extension method that prints a card number as `1234********3456`.

## Task 2 - Online shop

A simple product and order system.

- `Product` - `Id`, `Name`, `Price`, `StockCount`.
- `IProductService` / `ProductService` - add, list, find and delete products.
- `IOrderService` / `OrderService` - create an order (checks that the product exists, the quantity is positive and enough stock is available) and calculate the total price. `OrderService` receives `IProductService` through its constructor.

## How to run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
# Task 1
dotnet run --project Task1-InterfaceStaticExtension

# Task 2
dotnet run --project Task2-OnlineShopping
```

Or open `CSharp-Homework-Tasks.slnx` in Visual Studio, right-click the project you want, choose **Set as Startup Project** and press `F5`.

## Project structure

```
CSharp-Homework-Tasks/
├── CSharp-Homework-Tasks.slnx
├── Task1-InterfaceStaticExtension/
└── Task2-OnlineShopping/
```
