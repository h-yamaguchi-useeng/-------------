using Npgsql;

namespace 河口サポート項目定義メンテ.Services
{
    public class DatabaseService
    {
        private static readonly string ConnectionString =
            "Host=192.168.1.86;Port=5432;Database=kwgt-db-v4;Username=kwgt;Password=;";

        public static NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }
    }
}
