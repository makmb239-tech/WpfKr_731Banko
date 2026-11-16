using System;
using System.Collections.Generic;
using System.Text;

namespace WpfKr_731Banko
{
    public class Assortment
    {
        public string Name { get; set; }
        public string Company { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Assortment(string name, string company, decimal price, int quantity)
        {
            Name = name;
            Company = company;
            Price = price;
            Quantity = quantity;
        }
    }
}
   
    
