using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentInformationSystem
{
    public static class DbHelper
    {
        // Change the Server value to your own server name
        private static readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentInformationSystem;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // For SELECT queries that return rows
        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                new SqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        // For INSERT, UPDATE, DELETE
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}