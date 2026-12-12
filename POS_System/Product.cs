using System;
using System.Collections.Generic;
using System.Text;

namespace POS_System
{
    public class Product
    {
        public int ID { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
