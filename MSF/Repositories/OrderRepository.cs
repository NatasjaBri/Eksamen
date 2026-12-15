
using System.Data;
using MSF.Data;
using MSF.Models;
using Microsoft.Data.SqlClient;
using System.Linq;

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
            // Fortæller SQL Server, at parameteren skal returnere det nye ordre-ID.
            orderIdParameter.Direction = ParameterDirection.Output;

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

        // Annullerer en ordre ved at ændre status til "Cancelled".
        // Ordren skal bevares i databasen, så ordrehistorikken ikke mistes.
        public void CancelOrder(int orderId)
        {
            // Databaseoperationen implementeres, når V2 er klar.
            throw new NotImplementedException();
        }

        // Finder en ordre ud fra dens ID.
        public Order GetById(int orderId)
        {
            throw new NotImplementedException();
        }

        // Tilføjer en ordrelinje til en eksisterende ordre.
        // Metoden kalder vores stored procedure "uspAddOrderLine" i databasen.
        // som opretter ordrelinjen i databasen og beregner prisen.
        public void AddOrderLine(int orderId, OrderLine orderLine)
        {
            // Opretter en forbindelse til databasen.
            using SqlConnection connection = databaseConnection.GetConnection();

            // Opretter en SqlCommand til at kalde stored procedure "uspAddOrderLine".
            using SqlCommand command = new SqlCommand("uspAddOrderLine", connection);

            // Angiver, at kommandoen er en stored procedure.
            command.CommandType = CommandType.StoredProcedure;

            // Tilføjer parametre til vores stored procedure "uspAddOrderLine".
            command.Parameters.AddWithValue("@OrderId", orderId);
            command.Parameters.AddWithValue("@ProductId", orderLine.ProductId);
            command.Parameters.AddWithValue("@Quantity", orderLine.Quantity);

            command.Parameters.Add("@ProteinChoiceId", SqlDbType.Int).Value =
                (object?)orderLine.ProteinChoiceId ?? DBNull.Value;

            command.Parameters.Add("@SpreadChoiceId", SqlDbType.Int).Value =
                (object?)orderLine.SpreadChoiceId ?? DBNull.Value;

            // Omdanner listen over fravalgte ingredienser til kommaseparerede ID'er.
            string removedIngredientIds =
                string.Join(",", orderLine.RemovedIngredientIds);

            command.Parameters.Add("@RemovedIngredientIds", SqlDbType.NVarChar, -1).Value =
                string.IsNullOrEmpty(removedIngredientIds)
                    ? DBNull.Value
                    : removedIngredientIds;

            // Opretter en output parameter til at modtage det genererede OrderLineId fra stored procedure.
            SqlParameter orderLineIdParameter = new SqlParameter("@OrderLineId", SqlDbType.Int);
            orderLineIdParameter.Direction = ParameterDirection.Output;

            command.Parameters.Add(orderLineIdParameter);

            // Åbner forbindelsen til databasen.
            connection.Open();

            // Udfører vores stored procedure.
            command.ExecuteNonQuery();

            // Gemmer det genererede OrderLineId fra output parameteren til vores OrderLine objekt.
            orderLine.OrderLineId = (int)orderLineIdParameter.Value;
        }
    }
}
