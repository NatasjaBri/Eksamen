using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    // Repræsenterer en ingrediens fra produktets opskrift.
    public class Ingredient
    {
        // Ingrediensens unikke ID fra databasen.
        public int IngredientId { get; set; }

        // Ingrediensens navn, fx Avocado.
        public string Name { get; set; } = string.Empty;
    }
}
