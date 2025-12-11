using System;
using System.Collections.Generic;
using System.Text;
using ANGELICA.Model;
namespace ANGELICA.Interface
{
    public interface IBookingRepository
    {
        void AddBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(int id);
        List<Booking> GetAllBookings();
    }
}
