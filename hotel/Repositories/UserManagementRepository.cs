using System;
using System.Collections.Generic;
using System.Data;
using hotel.Data;
using hotel.Models;
using Npgsql;

namespace hotel.Repositories
{
    public class UserManagementRepository
    {
        private readonly PostgresConnectionFactory _connectionFactory;

        public UserManagementRepository(PostgresConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public DataTable GetAll()
        {
            const string query = @"
select
    u.id as ""Код"",
    u.login as ""Логин"",
    r.id as ""Код роли"",
    r.name as ""Роль"",
    u.guest_id as ""Код гостя"",
    case
        when g.id is null then ''
        else g.last_name || ' ' || g.first_name || ' (' || g.passport_number || ')'
    end as ""Постоялец"",
    u.is_active as ""Активна""
from users u
join roles r on r.id = u.role_id
left join guests g on g.id = u.guest_id
order by u.id;";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public List<LookupItem> GetRoles()
        {
            const string query = @"
select id, name
from roles
order by name, id;";

            return LoadLookup(query, "name");
        }

        public List<LookupItem> GetGuests()
        {
            const string query = @"
select
    id,
    last_name || ' ' || first_name || ' (' || passport_number || ')' as name
from guests
order by last_name, first_name, id;";

            return LoadLookup(query, "name");
        }

        public void Add(string login, string passwordHash, int roleId, bool isActive, int? guestId)
        {
            const string query = @"
insert into users(login, password_hash, role_id, is_active, guest_id)
values (@login, @password_hash, @role_id, @is_active, @guest_id);";

            ExecuteNonQuery(query,
                new NpgsqlParameter("@login", login),
                new NpgsqlParameter("@password_hash", passwordHash),
                new NpgsqlParameter("@role_id", roleId),
                new NpgsqlParameter("@is_active", isActive),
                new NpgsqlParameter("@guest_id", (object)guestId ?? DBNull.Value));
        }

        public void Update(int id, string login, string passwordHashOrNull, int roleId, bool isActive, int? guestId)
        {
            string query = string.IsNullOrWhiteSpace(passwordHashOrNull)
                ? @"update users set login = @login, role_id = @role_id, is_active = @is_active, guest_id = @guest_id where id = @id;"
                : @"update users set login = @login, password_hash = @password_hash, role_id = @role_id, is_active = @is_active, guest_id = @guest_id where id = @id;";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@role_id", roleId);
                command.Parameters.AddWithValue("@is_active", isActive);
                command.Parameters.AddWithValue("@guest_id", (object)guestId ?? DBNull.Value);

                if (!string.IsNullOrWhiteSpace(passwordHashOrNull))
                {
                    command.Parameters.AddWithValue("@password_hash", passwordHashOrNull);
                }

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void SetActive(int id, bool isActive)
        {
            const string query = "update users set is_active = @is_active where id = @id;";
            ExecuteNonQuery(query,
                new NpgsqlParameter("@id", id),
                new NpgsqlParameter("@is_active", isActive));
        }

        private List<LookupItem> LoadLookup(string query, string displayColumn)
        {
            List<LookupItem> items = new List<LookupItem>();
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            List<Tuple<int, string>> rawItems = new List<Tuple<int, string>>();

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                connection.Open();
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id"]);
                        string name = Convert.ToString(reader[displayColumn]);
                        rawItems.Add(Tuple.Create(id, name));
                        string key = name ?? string.Empty;
                        counts[key] = counts.ContainsKey(key) ? counts[key] + 1 : 1;
                    }
                }
            }

            foreach (Tuple<int, string> item in rawItems)
            {
                string displayName = item.Item2;
                if (!string.IsNullOrWhiteSpace(item.Item2) && counts[item.Item2] > 1)
                {
                    displayName = string.Format("{0} [id {1}]", item.Item2, item.Item1);
                }

                items.Add(new LookupItem { Id = item.Item1, Name = displayName });
            }

            return items;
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
