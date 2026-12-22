using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShoping
{
    class OrderService : IOrderService
    {
        private readonly IProductService _productService;

        public OrderService(IProductService productService)
        {
            _productService = productService;
        }   

        public bool CreateOrder(int productId, int quantity)
        {
            Product? product = _productService.GetProductById(productId);
            if (product == null)
            {
                return false;
            }
            if (quantity <= 0)
            {
                return false;
            }
            if (quantity > product.StockCount)
            {
                return false;
            }
            product.StockCount -= quantity;
            return true;
        }

        public decimal GetTotalPrice(int productId, int quantity)
        {
            Product? product = _productService.GetProductById(productId);
            if (product == null)
            {
                return 0;
            }
            return product.Price * quantity;
        }
    }
}
