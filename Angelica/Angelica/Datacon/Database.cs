using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
namespace ANGELICA.Datacon
{
    public class Database
    {
        private static string _connectionString =
           "server=localhost;user id=root;password=0000a;database=weddingdb";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
