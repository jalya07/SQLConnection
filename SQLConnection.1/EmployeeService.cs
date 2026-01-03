using System;
using System.Data.SqlClient;
namespace SQLConnection._1
{
	internal class EmployeeService
	{
		private readonly string _connectionString = "Server=localhost; Database=Office;Trusted_Connection=True";
		public SqlConnection CreateConnection()
		{
            SqlConnection connection = new SqlConnection(_connectionString);
			connection.Open();
			return connection;
		}
    }
}
