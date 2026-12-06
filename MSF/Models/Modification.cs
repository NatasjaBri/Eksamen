using MSF.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Models
{
    // Klassen repræsenterer én ændring af en bestilt ret.
    public class Modification
    {
        // Angiver hvilken ingrediens der skal ændres.
        // string.Empty giver en tom startværdi ("").
        public string Ingredient { get; set; } = string.Empty;

        // Angiver ændringstypen, fx "Extra" eller "Remove".
        public ModificationType ModificationType { get; set; }
    }
}
