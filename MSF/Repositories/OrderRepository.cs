using System.Data;
using MSF.Data;
using MSF.Models;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Collections.Generic;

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

        // Opdaterer status på en eksisterende ordre.
        public void Update(Order order)
        {
            using SqlConnection connection = databaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(
                "dbo.uspUpdateOrderStatus", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@OrderId", SqlDbType.Int).Value =
                order.OrderId;

            command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value =
                order.Status;

            connection.Open();

            command.ExecuteNonQuery();
        }

        // Annullerer en ordre ved at ændre status i databasen.
        // Ordren bevares i databasen, så ordrehistorikken ikke mistes.
        public void CancelOrder(int orderId)
        {
            using SqlConnection connection = databaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand("dbo.uspCancelOrder", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@OrderId", orderId);

            connection.Open();

            command.ExecuteNonQuery();
        }

        // Finder en ordre ud fra dens ID.
        public Order GetById(int orderId)
        {
            using SqlConnection connection = databaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand("dbo.uspGetOrderById", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@OrderId", orderId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            Order? order = null;

            Dictionary<int, OrderLine> orderLines = new();

            while (reader.Read())
            {
                // Opretter ordren første gang, der læses en række.
                if (order == null)
                {
                    order = new Order
                    {
                        OrderId = Convert.ToInt32(reader["OrderId"]),
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                        TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                        Status = reader["Status"].ToString() ?? string.Empty
                    };
                }

                // Kontrollerer, om der findes en ordrelinje.
                if (reader["OrderLineId"] == DBNull.Value)
                {
                    continue;
                }

                int orderLineId = Convert.ToInt32(reader["OrderLineId"]);

                // Opretter kun ordrelinjen én gang.
                if (!orderLines.ContainsKey(orderLineId))
                {
                    OrderLine orderLine = new OrderLine
                    {
                        OrderLineId = orderLineId,
                        OrderId = order.OrderId,
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                        LinePrice = Convert.ToDecimal(reader["LinePrice"]),

                        ProteinChoiceId = reader["ProteinChoiceId"] == DBNull.Value
                            ? null
                            : Convert.ToInt32(reader["ProteinChoiceId"]),

                        SpreadChoiceId = reader["SpreadChoiceId"] == DBNull.Value
                            ? null
                            : Convert.ToInt32(reader["SpreadChoiceId"])
                    };

                    orderLines.Add(orderLineId, orderLine);
                    order.OrderLines.Add(orderLine);
                }

                // Registrerer ingredienser, der er fjernet fra ordrelinjen.
                if (reader["IngredientId"] != DBNull.Value &&
                    Convert.ToBoolean(reader["IsRemoved"]))
                {
                    int ingredientId = Convert.ToInt32(reader["IngredientId"]);

                    OrderLine currentOrderLine = orderLines[orderLineId];

                    if (!currentOrderLine.RemovedIngredientIds.Contains(ingredientId))
                    {
                        currentOrderLine.RemovedIngredientIds.Add(ingredientId);
                    }
                }
            }

            return order ?? throw new InvalidOperationException(
                "Ordren blev ikke fundet.");
        }

        // Tilføjer en ordrelinje til en eksisterende ordre.
        // Metoden kalder stored procedure "uspAddOrderLine".
        public void AddOrderLine(int orderId, OrderLine orderLine)
        {
            using SqlConnection connection = databaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand("uspAddOrderLine", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@OrderId", orderId);
            command.Parameters.AddWithValue("@ProductId", orderLine.ProductId);
            command.Parameters.AddWithValue("@Quantity", orderLine.Quantity);

            command.Parameters.Add("@ProteinChoiceId", SqlDbType.Int).Value =
                (object?)orderLine.ProteinChoiceId ?? DBNull.Value;

            command.Parameters.Add("@SpreadChoiceId", SqlDbType.Int).Value =
                (object?)orderLine.SpreadChoiceId ?? DBNull.Value;

            // Omdanner fravalgte ingredienser til kommaseparerede ID'er.
            string removedIngredientIds =
                string.Join(",", orderLine.RemovedIngredientIds);

            command.Parameters.Add("@RemovedIngredientIds", SqlDbType.NVarChar, -1).Value =
                string.IsNullOrEmpty(removedIngredientIds)
                    ? DBNull.Value
                    : removedIngredientIds;

            // Modtager det genererede OrderLineId.
            SqlParameter orderLineIdParameter =
                new SqlParameter("@OrderLineId", SqlDbType.Int);

            orderLineIdParameter.Direction = ParameterDirection.Output;

            command.Parameters.Add(orderLineIdParameter);

            connection.Open();

            command.ExecuteNonQuery();

            orderLine.OrderLineId = (int)orderLineIdParameter.Value;
        }
    }
}

