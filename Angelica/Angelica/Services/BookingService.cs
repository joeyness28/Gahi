using ANGELICA.Interface;
using ANGELICA.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ANGELICA.Services
{
    public class BookingService
    {
        private readonly IBookingRepository _repo;

        public BookingService(IBookingRepository repository)
        {
            _repo = repository;
        }

        public void Add(Booking b) => _repo.AddBooking(b);

        public void Update(Booking b) => _repo.UpdateBooking(b);

        public void Delete(int id) => _repo.DeleteBooking(id);

        public List<Booking> GetAll() => _repo.GetAllBookings();
    }
}
