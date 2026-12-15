
using System.Collections.Generic;

namespace MSF.Models
{
    // Repræsenterer et produkt fra Marrakech Street Foods menukort.
    public class Product
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        // Produktets tilgængelige proteinvalg.
        public List<ProteinType> ProteinTypes { get; set; } = new();

        // Produktets tilgængelige smørelsesvalg.
        public List<SpreadType> SpreadTypes { get; set; } = new();

        // Produktets ingredienser.
        public List<Ingredient> Ingredients { get; set; } = new();
    }
}
