using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    // Repræsenterer et produkt i en kundes ordre.
    public class OrderLine
    {
        // Ordrelinjens unikke ID.
        public int OrderLineId { get; set; }

        // Den ordre, som ordrelinjen tilhører.
        public int OrderId { get; set; }

        // Produktet, som kunden har valgt.
        public int ProductId { get; set; }

        // Antallet af det bestilte produkt.
        public int Quantity { get; set; } = 1;

        // Kundens valgte protein, herunder NoProtein.
        public int? ProteinChoiceId { get; set; }

        // Kundens valgte smørelse, herunder NoSpread.
        public int? SpreadChoiceId { get; set; }

        // Produktets pris pr. styk.
        public decimal UnitPrice { get; set; }

        // Samlet pris for ordrelinjen.
        public decimal LinePrice { get; set; }

        // ID'er på de ingredienser, kunden ønsker fjernet.
        public List<int> RemovedIngredientIds { get; set; } = new();

        // Registrerer, at en ingrediens skal fjernes.
        public void RemoveIngredient(int ingredientId)
        {
            // Undgår at registrere samme ingrediens flere gange.
            if (!RemovedIngredientIds.Contains(ingredientId))
            {
                RemovedIngredientIds.Add(ingredientId);
            }
        }
    }
}
