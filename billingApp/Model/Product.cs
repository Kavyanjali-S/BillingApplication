using System;
using System.Collections.Generic;
using System.Text;

namespace billingApp.Model
{
    public class Product
    {
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double Total => Price * Quantity;
    }

}
