using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    public class OrderLine
    {
        public int OrderLineId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal LinePrice { get; set; }
        public int ProductOptionId { get; set; }
    }
}
