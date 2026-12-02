using Npgsql;

namespace Domain.Data;
public static class Database
{
    private static string connectionString = "Server=localhost;Port=5432;Database=bookautor;User=postgres;Password=1234;";

    public static NpgsqlConnection Connection()
    {
        return new NpgsqlConnection(connectionString);
    }


}
