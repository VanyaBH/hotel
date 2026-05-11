using System;
using System.Collections.Generic;
using System.Data;
using hotel.Data;
using hotel.Models;
using Npgsql;
using NpgsqlTypes;

namespace hotel.Repositories
{
    public class BookingRepository
    {
        private readonly PostgresConnectionFactory _connectionFactory;

        public BookingRepository(PostgresConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public List<LookupItem> GetRoomTypes()
        {
            RoomTypeRepository repository = new RoomTypeRepository(_connectionFactory);
            return repository.GetLookup();
        }

        public DataTable FindAvailableRooms(DateTime checkIn, DateTime checkOut, int? roomTypeId)
        {
            const string query = @"
select
    r.id as ""Код номера"",
    r.room_number as ""Номер комнаты"",
    rt.id as ""Код типа"",
    rt.name as ""Тип номера"",
    rt.description as ""Описание"",
    rt.price_for_day as ""Цена за сутки""
from rooms r
join room_types rt on rt.id = r.room_type_id
where r.status <> 'Maintenance'
  and (@room_type_id is null or r.room_type_id = @room_type_id)
  and not exists (
        select 1
        from bookings b
        where b.room_id = r.id
          and b.status in ('New', 'Active')
          and not (
              b.check_out_date <= @check_in
              or b.check_in_date >= @check_out
          )
    )
order by r.room_number;";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
            {
                command.Parameters.AddWithValue("@check_in", NpgsqlDbType.Date, checkIn.Date);
                command.Parameters.AddWithValue("@check_out", NpgsqlDbType.Date, checkOut.Date);

                NpgsqlParameter roomTypeParameter = new NpgsqlParameter("@room_type_id", NpgsqlDbType.Integer);
                roomTypeParameter.Value = (object)roomTypeId ?? DBNull.Value;
                command.Parameters.Add(roomTypeParameter);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetBookings(int? guestId)
        {
            const string query = @"
select
    b.id as ""Код бронирования"",
    b.guest_id as ""Код гостя"",
    b.room_id as ""Код номера"",
    r.room_type_id as ""Код типа"",
    g.first_name as ""Имя"",
    g.last_name as ""Фамилия"",
    g.passport_number as ""Паспорт"",
    coalesce(g.phone, '') as ""Телефон"",
    coalesce(g.email, '') as ""Email"",
    g.last_name || ' ' || g.first_name as ""Гость"",
    r.room_number as ""Номер комнаты"",
    rt.name as ""Тип номера"",
    b.check_in_date as ""Дата заезда"",
    b.check_out_date as ""Дата выезда"",
    b.status as ""Статус"",
    b.created as ""Создано""
from bookings b
join guests g on g.id = b.guest_id
join rooms r on r.id = b.room_id
join room_types rt on rt.id = r.room_type_id
where (@guest_id is null or b.guest_id = @guest_id)
order by b.id desc;";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
            {
                NpgsqlParameter guestParameter = new NpgsqlParameter("@guest_id", NpgsqlDbType.Integer);
                guestParameter.Value = (object)guestId ?? DBNull.Value;
                command.Parameters.Add(guestParameter);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public GuestInfo GetGuestInfo(int guestId)
        {
            const string query = @"
select
    first_name,
    last_name,
    passport_number,
    phone,
    email
from guests
where id = @id;";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", guestId);
                connection.Open();

                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new GuestInfo
                    {
                        FirstName = Convert.ToString(reader["first_name"]),
                        LastName = Convert.ToString(reader["last_name"]),
                        PassportNumber = Convert.ToString(reader["passport_number"]),
                        Phone = reader["phone"] == DBNull.Value ? null : Convert.ToString(reader["phone"]),
                        Email = reader["email"] == DBNull.Value ? null : Convert.ToString(reader["email"])
                    };
                }
            }
        }

        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            const string query = "SELECT isroomavailable(@p_room_id, @p_check_in, @p_check_out);";
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@p_room_id", roomId);
                command.Parameters.AddWithValue("@p_check_in", NpgsqlDbType.Date, checkIn.Date);
                command.Parameters.AddWithValue("@p_check_out", NpgsqlDbType.Date, checkOut.Date);
                connection.Open();
                object result = command.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
        }

        public void CreateBooking(GuestInfo guest, int roomId, DateTime checkIn, DateTime checkOut)
        {
            if (!IsRoomAvailable(roomId, checkIn, checkOut))
                throw new InvalidOperationException("Выбранный номер недоступен на указанные даты.");

            CallInsertBookingProc(guest, roomId, checkIn, checkOut);

            if (!string.IsNullOrWhiteSpace(guest.Email))
                UpdateGuestEmailByPassport(guest.PassportNumber, guest.Email.Trim());
        }

        public void CreateBookingForGuest(GuestInfo guest, int roomId, DateTime checkIn, DateTime checkOut)
        {
            CallInsertBookingProc(guest, roomId, checkIn, checkOut);
        }

        private void CallInsertBookingProc(GuestInfo guest, int roomId, DateTime checkIn, DateTime checkOut)
        {
            const string callProc = @"
CALL proc_insertbooking(@p_first_name, @p_last_name, @p_phone,
                        @p_passport, @p_room_id, @p_check_in, @p_check_out);";

            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(callProc, connection))
            {
                command.Parameters.AddWithValue("@p_first_name", guest.FirstName);
                command.Parameters.AddWithValue("@p_last_name", guest.LastName);
                command.Parameters.AddWithValue("@p_phone",
                    string.IsNullOrWhiteSpace(guest.Phone) ? (object)DBNull.Value : guest.Phone.Trim());
                command.Parameters.AddWithValue("@p_passport", guest.PassportNumber);
                command.Parameters.AddWithValue("@p_room_id", roomId);
                command.Parameters.AddWithValue("@p_check_in", NpgsqlDbType.Date, checkIn.Date);
                command.Parameters.AddWithValue("@p_check_out", NpgsqlDbType.Date, checkOut.Date);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void UpdateGuestEmailByPassport(string passportNumber, string email)
        {
            const string query = "UPDATE guests SET email = @email WHERE passport_number = @passport;";
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@passport", passportNumber);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void UpdateGuestByBooking(int bookingId, GuestInfo guest)
        {
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            {
                connection.Open();
                using (NpgsqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int guestId = GetGuestIdByBooking(connection, transaction, bookingId, null);
                        UpdateGuestCard(connection, transaction, guestId, guest);
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateGuest(int guestId, GuestInfo guest)
        {
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            {
                connection.Open();
                using (NpgsqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        EnsureGuestExists(connection, transaction, guestId);
                        UpdateGuestCard(connection, transaction, guestId, guest);
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void CheckIn(int bookingId)
        {
            const string callProc = "CALL proc_checkin(@p_booking_id);";
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(callProc, connection))
            {
                command.Parameters.AddWithValue("@p_booking_id", bookingId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Cancel(int bookingId)
        {
            UpdateStatus(bookingId, null, "New", "Cancelled");
        }

        public void CancelForGuest(int bookingId, int guestId)
        {
            UpdateStatus(bookingId, guestId, "New", "Cancelled");
        }

        public void CheckOut(int bookingId)
        {
            const string callProc = "CALL proc_checkout(@p_booking_id, @p_paid);";
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(callProc, connection))
            {
                command.Parameters.AddWithValue("@p_booking_id", bookingId);
                command.Parameters.AddWithValue("@p_paid", false);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void InsertBooking(NpgsqlConnection connection, NpgsqlTransaction transaction, int guestId, int roomId, DateTime checkIn, DateTime checkOut)
        {
            const string query = @"
insert into bookings(guest_id, room_id, check_in_date, check_out_date, status)
values (@guest_id, @room_id, @check_in_date, @check_out_date, 'New');";

            using (NpgsqlCommand command = new NpgsqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@guest_id", guestId);
                command.Parameters.AddWithValue("@room_id", roomId);
                command.Parameters.AddWithValue("@check_in_date", NpgsqlDbType.Date, checkIn.Date);
                command.Parameters.AddWithValue("@check_out_date", NpgsqlDbType.Date, checkOut.Date);
                command.ExecuteNonQuery();
            }
        }

        private int GetOrCreateGuest(NpgsqlConnection connection, NpgsqlTransaction transaction, GuestInfo guest)
        {
            const string findQuery = @"
select id
from guests
where passport_number = @passport_number
limit 1;";

            using (NpgsqlCommand command = new NpgsqlCommand(findQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@passport_number", guest.PassportNumber);
                object existingId = command.ExecuteScalar();
                if (existingId != null && existingId != DBNull.Value)
                {
                    int guestId = Convert.ToInt32(existingId);
                    UpdateGuestCard(connection, transaction, guestId, guest);
                    return guestId;
                }
            }

            const string insertQuery = @"
insert into guests(first_name, last_name, passport_number, phone, email)
values (@first_name, @last_name, @passport_number, @phone, @email)
returning id;";

            using (NpgsqlCommand command = new NpgsqlCommand(insertQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@first_name", guest.FirstName);
                command.Parameters.AddWithValue("@last_name", guest.LastName);
                command.Parameters.AddWithValue("@passport_number", guest.PassportNumber);
                command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(guest.Phone) ? (object)DBNull.Value : guest.Phone.Trim());
                command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(guest.Email) ? (object)DBNull.Value : guest.Email.Trim());
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void UpdateGuestCard(NpgsqlConnection connection, NpgsqlTransaction transaction, int guestId, GuestInfo guest)
        {
            const string query = @"
update guests
set first_name = @first_name,
    last_name = @last_name,
    passport_number = @passport_number,
    phone = @phone,
    email = @email
where id = @id;";

            using (NpgsqlCommand command = new NpgsqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@id", guestId);
                command.Parameters.AddWithValue("@first_name", guest.FirstName);
                command.Parameters.AddWithValue("@last_name", guest.LastName);
                command.Parameters.AddWithValue("@passport_number", guest.PassportNumber);
                command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(guest.Phone) ? (object)DBNull.Value : guest.Phone.Trim());
                command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(guest.Email) ? (object)DBNull.Value : guest.Email.Trim());
                command.ExecuteNonQuery();
            }
        }

        private static void EnsureGuestExists(NpgsqlConnection connection, NpgsqlTransaction transaction, int guestId)
        {
            using (NpgsqlCommand command = new NpgsqlCommand("select 1 from guests where id = @id;", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", guestId);
                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    throw new InvalidOperationException("Связанный постоялец не найден.");
                }
            }
        }

        private static int GetGuestIdByBooking(NpgsqlConnection connection, NpgsqlTransaction transaction, int bookingId, int? expectedGuestId)
        {
            string query = @"select guest_id from bookings where id = @id" + (expectedGuestId.HasValue ? " and guest_id = @guest_id" : string.Empty) + ";";
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@id", bookingId);
                if (expectedGuestId.HasValue)
                {
                    command.Parameters.AddWithValue("@guest_id", expectedGuestId.Value);
                }

                object value = command.ExecuteScalar();
                if (value == null || value == DBNull.Value)
                {
                    throw new InvalidOperationException("Бронирование не найдено.");
                }

                return Convert.ToInt32(value);
            }
        }

        private void UpdateStatus(int bookingId, int? guestId, string currentStatus, string newStatus)
        {
            string query = @"update bookings set status = @new_status where id = @id and status = @current_status" + (guestId.HasValue ? " and guest_id = @guest_id" : string.Empty) + ";";
            using (NpgsqlConnection connection = _connectionFactory.CreateConnection())
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", bookingId);
                command.Parameters.AddWithValue("@new_status", newStatus);
                command.Parameters.AddWithValue("@current_status", currentStatus);
                if (guestId.HasValue)
                {
                    command.Parameters.AddWithValue("@guest_id", guestId.Value);
                }

                connection.Open();
                int affected = command.ExecuteNonQuery();
                if (affected == 0)
                {
                    throw new InvalidOperationException("Операция не выполнена. Проверьте текущий статус бронирования.");
                }
            }
        }
    }
}
