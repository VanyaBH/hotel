using System;
using hotel.Data;
using hotel.Models;
using Npgsql;

namespace hotel.Repositories
{
    public class UserRepository
    {
        private readonly PostgresConnectionFactory _connectionFactory;

        public UserRepository(PostgresConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        public UserAccount GetByLogin(string login)
        {
            const string query = @"
select
    u.id,
    u.login,
    u.password_hash,
    u.is_active,
    u.guest_id,
    r.name as role_name,
    case
        when g.id is null then null
        else g.last_name || ' ' || g.first_name || ' (' || g.passport_number || ')'
    end as guest_display_name
from users u
join roles r on r.id = u.role_id
left join guests g on g.id = u.guest_id
where lower(u.login) = lower(@login)
limit 1;";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@login", login);
                connection.Open();

                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    string roleName = Convert.ToString(reader["role_name"]);

                    return new UserAccount
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Login = Convert.ToString(reader["login"]),
                        PasswordHash = Convert.ToString(reader["password_hash"]),
                        IsActive = Convert.ToBoolean(reader["is_active"]),
                        RoleName = roleName,
                        Role = UserRoleMapper.FromDatabase(roleName),
                        GuestId = reader["guest_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["guest_id"]),
                        GuestDisplayName = reader["guest_display_name"] == DBNull.Value ? null : Convert.ToString(reader["guest_display_name"])
                    };
                }
            }
        }
    }
}
