using ANGELICA.Interface;
using ANGELICA.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using ANGELICA.Datacon;
namespace ANGELICA.Repository
{
    public class BookingRepository : IBookingRepository
    {
        public void AddBooking(Booking b)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string query = "INSERT INTO bookings (BrideName, GroomName, WeddingDate, Venue, GuestCount) " +
                           "VALUES (@Bride, @Groom, @Date, @Venue, @Guest)";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Bride", b.BrideName);
            cmd.Parameters.AddWithValue("@Groom", b.GroomName);
            cmd.Parameters.AddWithValue("@Date", b.WeddingDate);
            cmd.Parameters.AddWithValue("@Venue", b.Venue);
            cmd.Parameters.AddWithValue("@Guest", b.GuestCount);

            cmd.ExecuteNonQuery();
        }

        public void UpdateBooking(Booking b)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string query = "UPDATE bookings SET BrideName=@Bride, GroomName=@Groom, WeddingDate=@Date, " +
                           "Venue=@Venue, GuestCount=@Guest WHERE BookingID=@ID";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Bride", b.BrideName);
            cmd.Parameters.AddWithValue("@Groom", b.GroomName);
            cmd.Parameters.AddWithValue("@Date", b.WeddingDate);
            cmd.Parameters.AddWithValue("@Venue", b.Venue);
            cmd.Parameters.AddWithValue("@Guest", b.GuestCount);
            cmd.Parameters.AddWithValue("@ID", b.BookingID);

            cmd.ExecuteNonQuery();
        }

        public void DeleteBooking(int id)
        {
            using var conn = Database.GetConnection();
            conn.Open();

            string query = "DELETE FROM bookings WHERE BookingID=@ID";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);

            cmd.ExecuteNonQuery();
        }

        public List<Booking> GetAllBookings()
        {
            var list = new List<Booking>();

            using var conn = Database.GetConnection();
            conn.Open();

            string query = "SELECT * FROM bookings";
            using var cmd = new MySqlCommand(query, conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Booking
                {
                    BookingID = reader.GetInt32("BookingID"),
                    BrideName = reader.GetString("BrideName"),
                    GroomName = reader.GetString("GroomName"),
                    WeddingDate = reader.GetDateTime("WeddingDate"),
                    Venue = reader.GetString("Venue"),
                    GuestCount = reader.GetInt32("GuestCount")
                });
            }

            return list;
        }
    }
}
