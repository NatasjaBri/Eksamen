using MSF.Data;
using MSF.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.Data.SqlClient;


namespace MSF.Repositories
{
    // This class implements the IProductRepository interface and provides methods to manage product data.
    public class ProductRepository : IProductRepository
    {
        private readonly DatabaseConnection databaseConnection;
        public ProductRepository(DatabaseConnection databaseConnection)
        {
            this.databaseConnection = databaseConnection;
        }
        public List<Product> GetAllProducts()
        {
            List<Product> products = new();
            using SqlConnection connection = databaseConnection.GetConnection();
            string sql =
                @"SELECT ProductId, 
                 Name, 
                 Price 
                 FROM Product";

            using SqlCommand command = new(sql, connection);
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Product product = new Product
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    Name = reader["Name"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(reader["Price"])
                };

                // Tilføjer produktet til listen.
                products.Add(product);
            }

            return products;

           }
        

        public Product? GetProductById(int productId)
        {
            using SqlConnection connection = databaseConnection.GetConnection();

            string sql =
                @"SELECT ProductId,
                 Name,
                 Price
                 FROM Product
                 WHERE ProductId = @ProductId";

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@ProductId", productId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Product
                {
                    ProductId = Convert.ToInt32(reader["ProductId"]),
                    // Sikrer, at Name aldrig får værdien null.
                    Name = reader["Name"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(reader["Price"])
                };
            }

            // Returnerer null, hvis produktet ikke findes i databasen.
            return null; 
        }
    }
}
