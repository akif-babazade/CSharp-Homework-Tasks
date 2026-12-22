using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShoping
{
    class ProductService : IProductService
    {
        private readonly List<Product> _products = new List<Product>();

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public List<Product> GetAllProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            foreach (Product product in _products)
            {
                if (product.Id == id)
                {
                    return product;
                }

            }
            return null;
        }

        public bool DeleteProduct(int id)
        {
            Product? product = GetProductById(id);
            if (product == null)
            {
                return false;
            }
            _products.Remove(product);
            return true;
        }
    }
}
