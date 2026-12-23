using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.Common;
using System.Text;



public class Db
{
    public static string ConnectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SportsClub;Integrated Security=True;TrustServerCertificate=True";

    // връща броя на редовете в дадена таблица
    public static int CountRows(string tableName)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM " + tableName, connection))
        {
            connection.Open();
            return (int)command.ExecuteScalar();
        }

    }
    // връща таблица с резултатите от дадена заявка
    public static DataTable GetTable(string query)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;

            }
        }
    }
    // добавя ред в дадена таблица
    public static void AddRow(string tableName, Dictionary<string, object> values)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            string columns = string.Join(", ", values.Keys);
            string parameters = string.Join(", ", values.Keys.Select(k => "@" + k));
            string query = $"INSERT INTO {tableName} ({columns}) VALUES ({parameters})";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                foreach (var kvp in values)
                {
                    command.Parameters.AddWithValue("@" + kvp.Key, kvp.Value);
                }
                command.ExecuteNonQuery();
            }
        }
    }
    // актуализира ред в дадена таблица
    public static void UpdateRow(string tableName, Dictionary<string, object> values,
                             string idColumn, int id)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string setClause = string.Join(", ", values.Keys.Select(k => $"{k} = @{k}"));
            string query = $"UPDATE {tableName} SET {setClause} WHERE {idColumn} = @id";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                foreach (var kvp in values)
                    command.Parameters.AddWithValue("@" + kvp.Key, kvp.Value ?? DBNull.Value);
                command.Parameters.AddWithValue("@id", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
    // изтрива ред от дадена таблица
    public static void DeleteRow(string tableName, string idColumn, int id)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            using (SqlCommand command = new SqlCommand(
             $"DELETE FROM {tableName} WHERE {idColumn} = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
    // изпълнява произволна SQL заявка и връща броя на засегнатите редове
    public static int Execute(string query)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            connection.Open();
            return command.ExecuteNonQuery();
        }
    }
}
