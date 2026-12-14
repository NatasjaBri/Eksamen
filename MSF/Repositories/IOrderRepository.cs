using System;
using System.Collections.Generic;
using System.Text;
using MSF.Models;

namespace MSF.Repositories
{
    // Interface, der definerer databaseoperationer for ordrer.
    public interface IOrderRepository
    {
        // Gemmer en ny ordre i databasen.
        void Save(Order order);

        // Opdaterer en eksisterende ordre.
        void Update(Order order);

        // Annullerer en ordre ved at ændre dens status.
        // Ordren bevares i databasen.
        void CancelOrder(int orderId);

        // Henter en ordre ud fra dens ID.
        Order GetById(int orderId);

        // Tilføjer en ordrelinje til en eksisterende ordre.
        void AddOrderLine(int orderId, OrderLine orderLine);
    }
}