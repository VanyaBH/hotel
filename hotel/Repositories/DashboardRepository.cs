using System;
using System.Data;
using hotel.Data;
using Npgsql;
using NpgsqlTypes;

namespace hotel.Repositories
{
    public class DashboardRepository
    {
        private readonly PostgresConnectionFactory _connectionFactory;

        public DashboardRepository(PostgresConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException("connectionFactory");
        }

        public (int FreeRooms, int ActiveBookings, int Invoices) GetCounts()
        {
            const string query = @"
select
    (select count(*) from rooms where status = 'Available') as free_rooms,
    (select count(*) from bookings where status in ('New', 'Active')) as active_bookings,
    (select count(*) from invoices) as invoices_count;";

            return ExecuteCounts(query, null);
        }

        public (int FreeRooms, int ActiveBookings, int Invoices) GetGuestCounts(int guestId)
        {
            const string query = @"
select
    (select count(*) from rooms where status = 'Available') as free_rooms,
    (select count(*) from bookings where guest_id = @guest_id and status in ('New', 'Active')) as active_bookings,
    (select count(*) from invoices i join bookings b on b.id = i.booking_id where b.guest_id = @guest_id) as invoices_count;";

            return ExecuteCounts(query, new NpgsqlParameter("@guest_id", guestId));
        }


        public DataTable GetLatestBookings(int? guestId, int limit)
        {
            const string query = @"
select
    b.id as ""Бронь"",
    g.last_name || ' ' || g.first_name as ""Гость"",
    r.room_number as ""Номер"",
    rt.name as ""Тип номера"",
    b.check_in_date as ""Заезд"",
    b.check_out_date as ""Выезд"",
    b.status as ""Статус""
from bookings b
join guests g on g.id = b.guest_id
join rooms r on r.id = b.room_id
join room_types rt on rt.id = r.room_type_id
where (@guest_id is null or b.guest_id = @guest_id)
order by b.created desc, b.id desc
limit @limit;";

            NpgsqlParameter guestParameter = new NpgsqlParameter("@guest_id", NpgsqlDbType.Integer);
            guestParameter.Value = guestId.HasValue ? (object)guestId.Value : DBNull.Value;

            return FillTable(query,
                guestParameter,
                new NpgsqlParameter("@limit", limit));
        }

        public DataTable GetLatestInvoices(int? guestId, int limit)
        {
            const string query = @"
select
    i.id as ""Счет"",
    r.room_number as ""Номер"",
    i.amount as ""Сумма"",
    i.issue_date as ""Дата"",
    case when i.paid then 'Да' else 'Нет' end as ""Оплачен""
from invoices i
join bookings b on b.id = i.booking_id
join rooms r on r.id = b.room_id
where (@guest_id is null or b.guest_id = @guest_id)
order by i.issue_date desc, i.id desc
limit @limit;";

            NpgsqlParameter guestParameter = new NpgsqlParameter("@guest_id", NpgsqlDbType.Integer);
            guestParameter.Value = guestId.HasValue ? (object)guestId.Value : DBNull.Value;

            return FillTable(query,
                guestParameter,
                new NpgsqlParameter("@limit", limit));
        }

        public DataTable GetCurrentGuests(int limit)
        {
            const string query = @"
select
    g.last_name || ' ' || g.first_name as ""Гость"",
    r.room_number as ""Номер"",
    rt.name as ""Тип номера"",
    b.check_in_date as ""Заезд"",
    b.check_out_date as ""Выезд""
from bookings b
join guests g on g.id = b.guest_id
join rooms r on r.id = b.room_id
join room_types rt on rt.id = r.room_type_id
where b.status = 'Active'
order by b.check_out_date, b.id desc
limit @limit;";

            return FillTable(query, new NpgsqlParameter("@limit", limit));
        }

        private DataTable FillTable(string query, params NpgsqlParameter[] parameters)
        {
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private (int FreeRooms, int ActiveBookings, int Invoices) ExecuteCounts(string query, NpgsqlParameter parameter)
        {
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                if (parameter != null)
                {
                    command.Parameters.Add(parameter);
                }

                connection.Open();
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (
                            Convert.ToInt32(reader["free_rooms"]),
                            Convert.ToInt32(reader["active_bookings"]),
                            Convert.ToInt32(reader["invoices_count"]));
                    }
                }
            }

            return (0, 0, 0);
        }
    }
}
