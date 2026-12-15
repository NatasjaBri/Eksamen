
using MSF.Data;
using MSF.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace MSF.Repositories
{
    // Henter produkter og deres tilhørende valgmuligheder fra databasen.
    public class ProductRepository : IProductRepository
    {
        private readonly DatabaseConnection databaseConnection;

        public ProductRepository(DatabaseConnection databaseConnection)
        {
            this.databaseConnection = databaseConnection;
        }

        // Henter alle produkter med protein, smørelse og ingredienser.
        // Henter alle produkter med protein, smørelse og ingredienser.
        public List<Product> GetAllProducts()
        {
            List<Product> products = new();

            using SqlConnection connection = databaseConnection.GetConnection();
            connection.Open();

            string sql =
                @"SELECT ProductId, Name, Price
                 FROM dbo.Product";

            // Henter først alle produkterne fra databasen.
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = new Product
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            Name = reader["Name"].ToString() ?? string.Empty,
                            Price = Convert.ToDecimal(reader["Price"])
                        };

                        products.Add(product);
                    }
                }
            }

            // Henter valgmuligheder, efter den første DataReader er lukket.
            foreach (Product product in products)
            {
                LoadProductOptions(connection, product);
            }

            return products;
        }

        // Henter ét produkt med dets valgmuligheder og ingredienser.
        public Product? GetProductById(int productId)
        {
            using SqlConnection connection = databaseConnection.GetConnection();
            connection.Open();

            string sql =
                @"SELECT ProductId, Name, Price
                  FROM dbo.Product
                  WHERE ProductId = @ProductId";

            Product? product = null;

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ProductId", productId);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    product = new Product
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Name = reader["Name"].ToString() ?? string.Empty,
                        Price = Convert.ToDecimal(reader["Price"])
                    };
                }
            }

            if (product != null)
            {
                LoadProductOptions(connection, product);
            }

            return product;
        }

        // Henter proteinvalg, smørelsesvalg og ingredienser for ét produkt.
        private void LoadProductOptions(SqlConnection connection, Product product)
        {
            // Henter produktets tilladte proteinvalg.
            string proteinSql =
                @"SELECT pt.ProteinChoiceId, pt.ProteinName
                  FROM dbo.ProductProteinType ppt
                  INNER JOIN dbo.ProteinType pt
                      ON ppt.ProteinChoiceId = pt.ProteinChoiceId
                  WHERE ppt.ProductId = @ProductId";

            using (SqlCommand command = new SqlCommand(proteinSql, connection))
            {
                command.Parameters.AddWithValue("@ProductId", product.ProductId);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    product.ProteinTypes.Add(new ProteinType
                    {
                        ProteinChoiceId = Convert.ToInt32(reader["ProteinChoiceId"]),
                        ProteinName = reader["ProteinName"].ToString() ?? string.Empty
                    });
                }
            }

            // Henter produktets tilladte smørelsesvalg.
            string spreadSql =
                @"SELECT st.SpreadChoiceId, st.SpreadName
                  FROM dbo.ProductSpreadType pst
                  INNER JOIN dbo.SpreadType st
                      ON pst.SpreadChoiceId = st.SpreadChoiceId
                  WHERE pst.ProductId = @ProductId";

            using (SqlCommand command = new SqlCommand(spreadSql, connection))
            {
                command.Parameters.AddWithValue("@ProductId", product.ProductId);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    product.SpreadTypes.Add(new SpreadType
                    {
                        SpreadChoiceId = Convert.ToInt32(reader["SpreadChoiceId"]),
                        SpreadName = reader["SpreadName"].ToString() ?? string.Empty
                    });
                }
            }

            // Henter produktets ingredienser og deres fravalgsstatus.
            string ingredientSql =
                @"SELECT i.IngredientId, i.Name, pi.IsRemovable
                  FROM dbo.ProductIngredient pi
                  INNER JOIN dbo.Ingredient i
                      ON pi.IngredientId = i.IngredientId
                  WHERE pi.ProductId = @ProductId";

            using (SqlCommand command = new SqlCommand(ingredientSql, connection))
            {
                command.Parameters.AddWithValue("@ProductId", product.ProductId);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    product.Ingredients.Add(new Ingredient
                    {
                        IngredientId = Convert.ToInt32(reader["IngredientId"]),
                        Name = reader["Name"].ToString() ?? string.Empty,
                        IsRemovable = Convert.ToBoolean(reader["IsRemovable"])
                    });
                }
            }
        }
    }
}
