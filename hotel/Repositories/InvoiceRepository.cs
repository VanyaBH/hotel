using System;
using System.Data;
using hotel.Data;
using Npgsql;
using NpgsqlTypes;

namespace hotel.Repositories
{
    public class InvoiceRepository
    {
        private readonly PostgresConnectionFactory _connectionFactory;

        public InvoiceRepository(PostgresConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException("connectionFactory");
        }

        public DataTable GetInvoices(int? guestId)
        {
            const string query = @"
select
    i.id as ""Код счета"",
    i.booking_id as ""Код бронирования"",
    g.last_name || ' ' || g.first_name as ""Гость"",
    r.room_number as ""Номер"",
    i.amount as ""Сумма"",
    i.issue_date as ""Дата выставления"",
    i.paid as ""Оплачен""
from invoices i
join bookings b on b.id = i.booking_id
join guests g on g.id = b.guest_id
join rooms r on r.id = b.room_id
where (@guest_id is null or b.guest_id = @guest_id)
order by i.id desc;";

            NpgsqlParameter guestParameter = new NpgsqlParameter("@guest_id", NpgsqlDbType.Integer);
            guestParameter.Value = (object)guestId ?? DBNull.Value;
            return Fill(query, guestParameter);
        }

        public DataTable GetRevenueReport(DateTime dateFrom, DateTime dateTo, bool onlyPaid)
        {
            string query = @"
select
    i.id as ""Счет"",
    g.last_name || ' ' || g.first_name as ""Гость"",
    r.room_number as ""Номер"",
    rt.name as ""Тип номера"",
    b.check_in_date as ""Заезд"",
    b.check_out_date as ""Выезд"",
    (b.check_out_date - b.check_in_date) as ""Дней"",
    rt.price_for_day as ""Цена за сутки"",
    i.amount as ""Сумма"",
    i.issue_date as ""Дата счета"",
    i.paid as ""Оплачен""
from invoices i
join bookings b on b.id = i.booking_id
join guests g on g.id = b.guest_id
join rooms r on r.id = b.room_id
join room_types rt on rt.id = r.room_type_id
where i.issue_date between @date_from and @date_to" + (onlyPaid ? " and i.paid = true" : string.Empty) + @"
order by i.issue_date desc, i.id desc;";

            return Fill(query,
                new NpgsqlParameter("@date_from", NpgsqlDbType.Date) { Value = dateFrom.Date },
                new NpgsqlParameter("@date_to", NpgsqlDbType.Date) { Value = dateTo.Date });
        }

        public void MarkAsPaid(int invoiceId)
        {
            const string query = "update invoices set paid = true where id = @id;";
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", invoiceId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public (decimal TotalAmount, int PaidCount) GetSummary(DateTime dateFrom, DateTime dateTo, bool onlyPaid)
        {
            string query = @"
select
    coalesce(sum(i.amount), 0) as total_amount,
    count(*) filter (where i.paid = true) as paid_count
from invoices i
where i.issue_date between @date_from and @date_to" + (onlyPaid ? " and i.paid = true" : string.Empty) + ";";

            return ExecuteSummary(query,
                new NpgsqlParameter("@date_from", NpgsqlDbType.Date) { Value = dateFrom.Date },
                new NpgsqlParameter("@date_to", NpgsqlDbType.Date) { Value = dateTo.Date });
        }

        public (decimal TotalAmount, int PaidCount) GetGuestSummary(int guestId)
        {
            const string query = @"
select
    coalesce(sum(i.amount), 0) as total_amount,
    count(*) filter (where i.paid = true) as paid_count
from invoices i
join bookings b on b.id = i.booking_id
where b.guest_id = @guest_id;";

            return ExecuteSummary(query, new NpgsqlParameter("@guest_id", guestId));
        }

        private (decimal TotalAmount, int PaidCount) ExecuteSummary(string query, params NpgsqlParameter[] parameters)
        {
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (Convert.ToDecimal(reader["total_amount"]), Convert.ToInt32(reader["paid_count"]));
                    }
                }
            }

            return (0m, 0);
        }

        private DataTable Fill(string query, params NpgsqlParameter[] parameters)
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
    }
}
