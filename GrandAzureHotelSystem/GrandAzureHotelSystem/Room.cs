using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrandAzureHotelSystem
{
    public class Room
    {
        private int roomNumber;
        private string roomType;
        private bool isBooked;

        public int RoomNumber { get { return roomNumber; } } 
        public string RoomType { get { return roomType; } }
        public bool IsBooked { get { return isBooked; } }

        public Room(int number, string type) {
            roomNumber = number;
            roomType= type;
            isBooked = false;
        }
        public bool Book()
        {
            if (isBooked == true) { return false; }
            isBooked= true;
            return true;
        }
        public void CancelBooking() { isBooked = false; }

        public void DisplayInfo() {
            string status = "Availble";
            if (isBooked == true) { status = "Booked"; }
            Console.WriteLine($"Room Number :{RoomNumber}, Room Type:{RoomType}, Status: {status}"); }

    }
}
