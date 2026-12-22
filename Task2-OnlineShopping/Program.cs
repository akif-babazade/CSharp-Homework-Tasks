using OnlineShoping;

Console.OutputEncoding = System.Text.Encoding.UTF8;

IProductService productService = new ProductService();

IOrderService orderService = new OrderService(productService);


// Adding products


Product Laptop = new Product { Id = 1, Name = "Laptop", Price = 2000m, StockCount = 5 };
Product Mouse = new Product { Id = 2, Name = "Mouse", Price = 30m, StockCount = 10 };

// Adding products using variables

productService.AddProduct(Laptop);
productService.AddProduct(Mouse);

// Display all products

foreach (Product p in productService.GetAllProducts())
{
    Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Price: {p.Price} AZN, Stock: {p.StockCount}");
}

// Search by ID

Product? found = productService.GetProductById(1);
if (found != null)
{
    Console.WriteLine($"Found product: Id: {found.Id}, Name: {found.Name}, Price: {found.Price} AZN, Stock: {found.StockCount}");

}
else
{
    Console.WriteLine("Product not found.");
}



// Create an order

if (orderService.CreateOrder(1, 2))
{
    Console.WriteLine($"Total price: {orderService.GetTotalPrice(1, 2)} AZN");
}

// Check Stock

Console.WriteLine($"Remaining stock: {Laptop.StockCount}");

// Order More Than Available Stock

orderService.CreateOrder(1, 50);


// Delete the product, then try adding the same product again

Console.WriteLine($"Product deleted: {productService.DeleteProduct(2)}");
Console.WriteLine($"Delete again: {productService.DeleteProduct(2)}");
