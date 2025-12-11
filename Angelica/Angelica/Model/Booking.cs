using System;
using System.Collections.Generic;
using System.Text;

namespace ANGELICA.Model
{
    public class Booking
    {
        public int BookingID { get; set; }
        public string BrideName { get; set; }
        public string GroomName { get; set; }
        public DateTime WeddingDate { get; set; }
        public string Venue { get; set; }
        public int GuestCount { get; set; }
    }
}
