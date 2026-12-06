using System;
using System.Collections.Generic;
using System.Text;
using MSF.Models;

namespace MSF.Repositories
{
    // Interface, der definerer databaseoperationer for ordrer.
    public interface IOrderRepository
    {
        // Gemmer en ordre i databasen.
        void Save(Order order);

        // Opdaterer en eksisterende ordre.
        void Update(Order order);

        // Sletter en ordre ud fra dens ID.
        void Delete(int orderId);

        // Henter en ordre ud fra dens ID.
        Order GetById(int orderId);

        void AddOrderLine(int orderId, OrderLine orderLine);
    }
}
