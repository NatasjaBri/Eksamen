using System.Data;
using MSF.Data;
using MSF.Models;
using Microsoft.Data.SqlClient;

namespace MSF.Repositories
{
    // Håndterer databaseoperationer for ordrer.
    // Klassen implementerer interfacet IOrderRepository.
    public class OrderRepository : IOrderRepository
    {
        
        private readonly DatabaseConnection databaseConnection;

        // Constructor: Modtager databasekonteksten via Dependency Injection.
        public OrderRepository(DatabaseConnection databaseConnection)
        {
            this.databaseConnection = databaseConnection;
        }

        // Gemmer en ny ordre i databasen.
        public void Save(Order order)
        {
            using SqlConnection connection = databaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand("uspCreateOrder", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@EmployeeId", order.EmployeeId);

            SqlParameter orderIdParameter = new SqlParameter("@OrderId", SqlDbType.Int);

            command.Parameters.Add(orderIdParameter);
            connection.Open();
            command.ExecuteNonQuery();
            order.OrderId = (int)orderIdParameter.Value;

        }

        // Opdaterer en eksisterende ordre.
        public void Update(Order order)
        {
           throw new NotImplementedException();
        }

        // Sletter en ordre ud fra dens ID.
        public void Delete(int orderId)
        {
           throw new NotImplementedException();
        }

        // Finder en ordre ud fra dens ID.
        public Order GetById(int orderId)
        {
            throw new NotImplementedException();
        }

        public void AddOrderLine(int orderId, OrderLine orderLine)
        {
            using SqlConnection connection = databaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand("uspAddOrderLine", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@OrderId", orderId);
            command.Parameters.AddWithValue("@ProductId", orderLine.ProductId);
            command.Parameters.AddWithValue("@Quantity", orderLine.Quantity);
            command.Parameters.AddWithValue("@ProductOptionId", orderLine.ProductOptionId);
            //OUTPUT parameter
            SqlParameter orderLineIdParameter = new SqlParameter("@OrderLineId", SqlDbType.Int);
            orderLineIdParameter.Direction = ParameterDirection.Output;

            command.Parameters.Add(orderLineIdParameter);
            connection.Open();
            command.ExecuteNonQuery();

            orderLine.OrderLineId = (int)orderLineIdParameter.Value;
        }
    }
}
