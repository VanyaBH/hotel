using System;
using System.Collections.Generic;
using System.Data;
using hotel.Data;
using hotel.Models;
using Npgsql;

namespace hotel.Repositories
{
    public class RoomRepository
    {
        private readonly PostgresConnectionFactory _connectionFactory;

        public RoomRepository(PostgresConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public DataTable GetAll()
        {
            const string query = @"
select
    r.id as ""Код"",
    r.room_number as ""Номер комнаты"",
    r.room_type_id as ""Код типа"",
    rt.name as ""Тип номера"",
    r.status as ""Статус""
from rooms r
join room_types rt on rt.id = r.room_type_id
order by r.room_number;";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public List<LookupItem> GetRoomTypes()
        {
            RoomTypeRepository repository = new RoomTypeRepository(_connectionFactory);
            return repository.GetLookup();
        }

        public void Add(int roomNumber, int roomTypeId, string status)
        {
            const string query = @"
insert into rooms(room_number, room_type_id, status)
values (@room_number, @room_type_id, @status);";

            ExecuteNonQuery(query,
                new NpgsqlParameter("@room_number", roomNumber),
                new NpgsqlParameter("@room_type_id", roomTypeId),
                new NpgsqlParameter("@status", status));
        }

        public void Update(int id, int roomNumber, int roomTypeId, string status)
        {
            const string query = @"
update rooms
set room_number = @room_number,
    room_type_id = @room_type_id,
    status = @status
where id = @id;";

            ExecuteNonQuery(query,
                new NpgsqlParameter("@id", id),
                new NpgsqlParameter("@room_number", roomNumber),
                new NpgsqlParameter("@room_type_id", roomTypeId),
                new NpgsqlParameter("@status", status));
        }

        public void Delete(int id)
        {
            const string query = "delete from rooms where id = @id;";
            ExecuteNonQuery(query, new NpgsqlParameter("@id", id));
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
