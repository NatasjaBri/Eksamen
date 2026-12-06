using MSF.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    // Klassen repræsenterer en samlet kundebestilling.
    public class Order
    {
        // Unikt ordrenummer (Primary Key i databasen).
        public int OrderId { get; set; }

        
        public int EmployeeId { get; set; }

        // Dato og tidspunkt for oprettelsen af ordren.
        public DateTime OrderDate { get; set; }

        // Samlet pris for ordren.
        // decimal bruges til præcise prisberegninger.
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = string.Empty;

        // En ordre kan indeholde flere ordrelinjer (1:M-relation).
        // new() opretter en tom liste, så vi kan tilføje retter.
        public List<OrderLine> OrderLines { get; set; } = new();
    }
}
