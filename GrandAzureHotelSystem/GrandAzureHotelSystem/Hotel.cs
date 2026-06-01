using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GrandAzureHotelSystem
{
    public class Hotel
    {
        private List<Guest> guests;
        private List<Room> rooms;
        private List<Booking> bookings;
        private string hotelName;

        public string HotelName { get { return hotelName; } }

        public Hotel(string name) 
        {
            hotelName = name;
            guests= new List<Guest>();
            rooms = new List<Room>();
            bookings= new List<Booking>();
        }

        //Guest methods
        public void AddGuest(string name, string id)
        {
            if (name == "" || name == null)
            {
                Console.WriteLine(" Name can not be empty");
                return;
            }

            Guest existingGuest = FindGuest(id);
            if (existingGuest != null)
            {
                Console.WriteLine("The guest is already exists.");
                return;
            }
            Guest newGuest = new Guest(name,id);
            guests.Add(newGuest);
            Console.WriteLine($" Guest {name} added.");

        }
         public Guest FindGuest(string nationalId)
        {
            return guests.Find(g => g.NationalID == nationalId);
        }

        //Room methode
        public void AddRoom(int number, string type)
        {
            bool roomExists= rooms.Exists (r => r.RoomNumber ==number);
            if (roomExists = true)
            {
                Console.WriteLine("This Room is already exists.");
                return ;
            }
            if (type != "Standard" && type != "Deluxe" && type != "Suite");
            {
                Console.WriteLine("Chose (Standard/Deluxe/Suite");
                return;
            }
            Room newRoom = new Room(number, type);
            rooms.Add(newRoom);
            Console.WriteLine($"Room {number} added.");
        }
        public void DisplayAvailableRooms()
        {
            Console.WriteLine("------- Available Rooms -------");
            bool hasAvailabe= false;
            foreach (Room room in rooms)
            {
                if (room.IsBooked == false)
                {
                    Console.WriteLine($"Room Number: {room.RoomNumber}, Room Type: {room.RoomType}");
                    hasAvailabe = true;
                }
            }
        }

        public void DisplayBookedRooms()
        {
            Console.WriteLine("---- Booked Rooms Info ---");
            if (bookings.Count == 0)
            {
                Console.WriteLine("No rooms is booked.");
                return;
            }
            foreach (Booking booking in bookings)
            {
                Console.WriteLine($"Room: {booking.Room.RoomNumber}, Type:{booking.Room.RoomType}, Booked by:{booking.Guest.FullName}, Booking ID: {booking.BookingID}");
            }
        }

        //Booking methods
        public void BookRoom(string nationalID, int roomNumber)
        {
            Guest guest = FindGuest(nationalID);
            if (guest == null)
            {
                Console.WriteLine("Guest Not Found");
                return;
            }

            Room room = rooms.Find(r => r.RoomNumber == roomNumber);
            if (room == null)
            {
                Console.WriteLine("Room number does not exist.");
                return;
            }

            if (room.IsBooked == true)
            {
                Console.WriteLine("This Room is Already booked.");
                return;
            }

            bool done = room.Book();
            if (done == true)
            {

                Booking newBooking = new Booking(guest, room);
                bookings.Add(newBooking);

                Console.WriteLine("------- Booking confirmation ---------");
                Console.WriteLine("");
                Console.WriteLine($"Booking ID  :{newBooking.BookingID}");
                Console.WriteLine($"Guest Name  :{guest.FullName}");
                Console.WriteLine($"Room Number :{room.RoomNumber} ({room.RoomType}");
                Console.WriteLine("");
            }
        }
        public void CancelBooking(int bookingID)
        {
            Booking booking = bookings.Find(b=>b.BookingID==bookingID);
            if (booking == null)
            {
                Console.WriteLine("Thier is No booking by this ID");
                return;
            }
            booking.Room.CancelBooking();
            bookings.RemoveAll(b => b.BookingID == bookingID);
            Console.WriteLine($"Booking : {bookings} is canceled. Room : {booking.Room.RoomNumber} is Availabe.");
        }

        public void SearchGuestBookings(string nationalID)
        {
            Guest guest = FindGuest(nationalID);
            if (guest == null)
            {
                Console.WriteLine(" Guest Not found.");
                return;
            }

            Console.WriteLine("--- Guest Info ----");
            guest.DisplayInfo();

            Console.WriteLine("-- Guest Bookings ---");
            bool hasBooking =false;

            foreach (Booking booking in bookings) {
                if (booking.Guest.NationalID == nationalID)
                {
                    booking.DisplayInfo();
                    hasBooking = true;

                }
            }
            if (hasBooking == false)
            {
                Console.WriteLine("No Booking found for this guest.");

            }
        }

        public void DisplayStatistics()
        {
            int totalRooms = rooms.Count;
            int bookedRoomsCount = 0;
            foreach (Room r in rooms)
            {
                if (r.IsBooked == true) { bookedRoomsCount = bookedRoomsCount + 1; }
            }
            int availableRoomCount = totalRooms - bookedRoomsCount;
            Console.WriteLine("");
            Console.WriteLine($"--- {HotelName} Statics Report ------");
            Console.WriteLine("");
            Console.WriteLine($"Total Registered Guest(active): {guests.Count}");
            Console.WriteLine($"Total Hotel Rooms: {totalRooms}");
            Console.WriteLine($"Booked Rooms: {bookedRoomsCount}");
            Console.WriteLine($"Available Rooms: {availableRoomCount}");
            Console.WriteLine($"Total Guests:{Guest.GetTotalGuestsCreated()} ");
            Console.WriteLine("");
        }
    }
}
