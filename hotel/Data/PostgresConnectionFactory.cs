using System;
using System.Configuration;
using Npgsql;

namespace hotel.Data
{
    /// <summary>
    /// Создает подключение к PostgreSQL из App.config.
    /// Нужен, чтобы строка подключения хранилась в одном месте.
    /// </summary>
    public class PostgresConnectionFactory
    {
        private const string ConnectionName = "HotelDb";

        public NpgsqlConnection CreateConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];

            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException(
                    "В App.config не найдена строка подключения 'HotelDb'.");
            }

            return new NpgsqlConnection(settings.ConnectionString);
        }
    }
}
