using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    // Repræsenterer en smørelse, som kunden kan vælge.
    public class SpreadType
    {
        // Smørelsens unikke ID fra databasen.
        public int SpreadChoiceId { get; set; }

        // Smørelsens navn, fx Hummus eller Chilimayo.
        public string SpreadName { get; set; } = string.Empty;
    }
}
