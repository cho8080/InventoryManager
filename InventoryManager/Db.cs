using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManager
{
    internal static class Db
    {
        private const string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=InventoryDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection Open()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
