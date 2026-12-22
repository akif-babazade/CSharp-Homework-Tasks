using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShoping
{
    interface IProductService
    {
        void AddProduct(Product product);
        List<Product> GetAllProducts();
        Product? GetProductById(int id);
        bool DeleteProduct(int id);
    }
}
