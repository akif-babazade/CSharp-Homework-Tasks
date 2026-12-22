using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShoping
{
    interface IOrderService
    {
        bool CreateOrder(int productId, int quantity);
        decimal GetTotalPrice(int productId, int quantity);
    }
}
