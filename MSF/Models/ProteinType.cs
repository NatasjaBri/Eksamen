using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    // Repræsenterer et proteinvalg fra databasen.
    public class ProteinType
    {
        // Proteinets unikke ID.
        public int ProteinChoiceId { get; set; }

        // Proteinets navn, fx Kebab eller Falafel.
        public string ProteinName { get; set; } = string.Empty;
    }
}
