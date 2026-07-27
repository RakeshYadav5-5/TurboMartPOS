using System.Configuration;
using System.Data.SqlClient;

public static class Database
{
    public static string ConString => ConfigurationManager.ConnectionStrings["conString"].ConnectionString;

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConString);
    }
}