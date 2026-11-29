using Microsoft.Data.SqlClient;

Console.WriteLine($"Runtime Version: {Environment.Version}");

string connectionString =
    @"Server=.\SQLEXPRESS;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

try
{
    using SqlConnection connection = new SqlConnection(connectionString);

    connection.Open();

    string query = "SELECT COUNT(*) FROM Studentet";

    using SqlCommand command = new SqlCommand(query, connection);

    int count = Convert.ToInt32(command.ExecuteScalar());

    Console.WriteLine($"Numri i studenteve: {count}");
}
catch (Exception ex)
{
    Console.WriteLine($"Gabim: {ex.Message}");
}

Console.ReadKey();