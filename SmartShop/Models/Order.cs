using System;
using System.Collections.Generic;

namespace SmartShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string Address { get; set; }

        public DateTime OrderDate { get; set; }
    }
    
}

