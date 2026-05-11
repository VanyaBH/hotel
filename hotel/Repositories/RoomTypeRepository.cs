using System;
using System.Collections.Generic;
using System.Data;
using hotel.Data;
using hotel.Models;
using Npgsql;

namespace hotel.Repositories
{
    public class RoomTypeRepository
    {
        private readonly PostgresConnectionFactory _connectionFactory;

        public RoomTypeRepository(PostgresConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public DataTable GetAll()
        {
            const string query = @"
select
    id as ""Код"",
    name as ""Наименование"",
    description as ""Описание"",
    price_for_day as ""Цена за сутки""
from room_types
order by id;";

            return LoadTable(query);
        }

        public List<LookupItem> GetLookup()
        {
            const string query = @"
select
    id,
    name,
    description,
    price_for_day
from room_types
order by name, price_for_day, id;";

            List<LookupItem> items = new List<LookupItem>();

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                connection.Open();
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new LookupItem
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Name = Convert.ToString(reader["name"]),
                            Description = reader["description"] == DBNull.Value
                                ? null
                                : Convert.ToString(reader["description"]),
                            Price = reader["price_for_day"] == DBNull.Value
                                ? (decimal?)null
                                : Convert.ToDecimal(reader["price_for_day"])
                        });
                    }
                }
            }

            return items;
        }

        public void Add(string name, string description, decimal priceForDay)
        {
            const string query = @"
insert into room_types(name, description, price_for_day)
values (@name, @description, @price_for_day);";

            ExecuteNonQuery(query,
                new NpgsqlParameter("@name", name),
                new NpgsqlParameter("@description", string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim()),
                new NpgsqlParameter("@price_for_day", priceForDay));
        }

        public void Update(int id, string name, string description, decimal priceForDay)
        {
            const string query = @"
update room_types
set name = @name,
    description = @description
where id = @id;";

            ExecuteNonQuery(query,
                new NpgsqlParameter("@id", id),
                new NpgsqlParameter("@name", name),
                new NpgsqlParameter("@description", string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim()));

            ChangePrice(id, priceForDay);
        }

        public void ChangePrice(int id, decimal newPrice)
        {
            const string callProc = "CALL proc_changeprice(@p_type_id, @p_new_price);";
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(callProc, connection))
            {
                command.Parameters.AddWithValue("@p_type_id", id);
                command.Parameters.AddWithValue("@p_new_price", newPrice);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            const string query = "delete from room_types where id = @id;";
            ExecuteNonQuery(query, new NpgsqlParameter("@id", id));
        }

        private DataTable LoadTable(string query)
        {
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private void ExecuteNonQuery(string query, params NpgsqlParameter[] parameters)
        {
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
