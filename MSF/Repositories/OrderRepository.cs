using MSF.Data;
using MSF.Models;
using Microsoft.EntityFrameworkCore;

namespace MSF.Repositories
{
    // Håndterer databaseoperationer for ordrer.
    // Klassen implementerer interfacet IOrderRepository.
    public class OrderRepository : IOrderRepository
    {
        // readonly betyder, at _context ikke kan gentildeles efter oprettelse.
        private readonly AppDbContext _context;

        // Constructor: Modtager databasekonteksten via Dependency Injection.
        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        // Gemmer en ny ordre i databasen.
        public void Save(Order order)
        {
            // Add registrerer ordren som ny.
            _context.Set<Order>().Add(order);

            // SaveChanges gemmer ændringerne i databasen.
            _context.SaveChanges();
        }

        // Opdaterer en eksisterende ordre.
        public void Update(Order order)
        {
            // Update markerer ordren som ændret.
            _context.Set<Order>().Update(order);

            // Gemmer ændringerne i databasen.
            _context.SaveChanges();
        }

        // Sletter en ordre ud fra dens ID.
        public void Delete(int orderId)
        {
            // Find søger efter ordren via dens Primary Key.
            var order = _context.Set<Order>().Find(orderId);

            // Kontrollerer, om ordren eksisterer.
            if (order != null)
            {
                // Remove markerer ordren til sletning.
                _context.Set<Order>().Remove(order);

                // Udfører sletningen i databasen.
                _context.SaveChanges();
            }
        }

        // Finder en ordre ud fra dens ID.
        public Order GetById(int orderId)
        {
            // Include henter også ordrens tilhørende ordrelinjer.
            var order = _context.Set<Order>()
                .Include(o => o.OrderLines)
                .FirstOrDefault(o => o.OrderId == orderId);

            // Hvis ordren ikke findes, kastes en exception.
            if (order == null)
            {
                throw new KeyNotFoundException("Order not found");
            }

            // Returnerer den fundne ordre.
            return order;
        }
    }
}
