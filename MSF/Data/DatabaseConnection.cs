using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Data
{
    public class DatabaseConnection
    {
        private readonly string connectionString;

        public DatabaseConnection()
        {
            connectionString = connectionString = "Server=localhost\\SQL2025NY;Database=MarrakechStreetFoodDB_V2;Trusted_Connection=True;TrustServerCertificate=True;";

            //"Server=.\\SQL2025;Database=MarrakechStreetFoodDB_V2;Trusted_Connection=True;TrustServerCertificate=True;";
            //connectionString = "Server=localhost;Database=MarrakechStreetFoodDB_V2;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
