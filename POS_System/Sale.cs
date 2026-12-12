using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace POS_System
{
    public class Sale
    {
        public int Quantity { get; set; }
        public string OrderedProduct { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}
