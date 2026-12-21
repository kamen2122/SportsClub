using Microsoft.Data.SqlClient;
using System;



public class Db
{
    public static string ConnectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SportsClub;Integrated Security=True;TrustServerCertificate=True";

    // Връща броя редове в таблицата
    public static int CountRows(string tableName)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM " + tableName, connection))
        {
            connection.Open();
            return (int)command.ExecuteScalar();
        }
    }
}

