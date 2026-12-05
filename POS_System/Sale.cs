using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace POS_System
{
    public class Sale
    {
        Product product = new Product();
        public int Quantity { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public int Total = 0;

        public int Pay()
        {
            for(int i = 0; i < this.Quantity; i++)
            {
                if (this.product.ID == this.product.ID)
                {
                    this.Total += this.product.Price;
                }
            }
            return this.Total;
        }
    }
}
