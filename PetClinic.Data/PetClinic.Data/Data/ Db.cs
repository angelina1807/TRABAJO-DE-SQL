using System.Data;
using System.Data.SqlClient;

namespace PetClinic.Data
{
    public class Db
    {
        public static string ConnectionString { get; set; } = @"Server=localhost\SQLEXPRESS;Database=PetClinic;Trusted_Connection=True;";

        public static IDbConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
