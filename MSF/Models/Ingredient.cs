
namespace MSF.Models
{
    // Repræsenterer en ingrediens fra produktets opskrift.
    public class Ingredient
    {
        public int IngredientId { get; set; }

        public string Name { get; set; } = string.Empty;

        // Angiver, om ingrediensen kan fjernes fra produktet.
        public bool IsRemovable { get; set; }
    }
}
