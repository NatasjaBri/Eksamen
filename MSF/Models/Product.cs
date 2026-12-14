using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    // Repræsenterer et produkt fra Marrakech Street Foods menukort.
    public class Product
    {
        // Produktets unikke ID (Primary Key i databasen).
        public int ProductId { get; set; }

        // Produktets navn, fx Royal Wrap.
        public string Name { get; set; } = string.Empty;

        // Produktets pris.
        // decimal bruges til præcise prisberegninger.
        public decimal Price { get; set; }
    }
}