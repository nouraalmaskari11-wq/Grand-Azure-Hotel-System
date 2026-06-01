using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrandAzureHotelSystem
{
    public class Booking
    {
        private static int nextBookingID=1001;
        private int bookingID;
        private Guest guest;
        private Room room;

        public int BookingID { get { return bookingID; } }
        public Guest Guest { get { return guest; } }
        public Room Room { get { return room; } }

        public Booking(Guest guest, Room room)
        {
            guest = guest;
            room = room;
            bookingID = nextBookingID;
            nextBookingID = nextBookingID + 1;
        }
        public void DisplayInfo() { Console.WriteLine($" Booking ID: {bookingID}, Guest Name: {Guest.FullName},Room Number:{Room.RoomNumber} Room Type: {Room.RoomType}"); }

    }
}
