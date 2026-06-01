namespace GrandAzureHotelSystem
{
     class Program
    {
        static void Main(string[] args)
        {
            Hotel grandAzure = new Hotel("Grand Azure");
            string choice = "";

            while (choice != "0")
            {
                Console.WriteLine($" ==== {grandAzure.HotelName} Hotel System ====");
                Console.WriteLine("1.Add Guest");
                Console.WriteLine("2.Add Room");
                Console.WriteLine("3.Book a Room");
                Console.WriteLine("4.Cancel Booking");
                Console.WriteLine("5.Display Available Rooms");
                Console.WriteLine("6.Display Booked Rooms");
                Console.WriteLine("7.Search Guest by National ID");
                Console.WriteLine("8.Show Hotel Statistics");
                Console.WriteLine("0.Exit");

                choice= Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        Console.WriteLine("Enter Guest Name");
                        string name = Console.ReadLine();
                        Console.WriteLine("Enter National ID");
                        string id = Console.ReadLine();
                        grandAzure.AddGuest(name, id);
                        break;
                    case "2":
                        Console.WriteLine("Enter Room Number)");
                        string roomInput = Console.ReadLine();
                        if (int.TryParse(roomInput, out int roomNum))
                        {
                            Console.WriteLine("Enter Room type (Standard / Deluxe / Suite):");
                            string type = Console.ReadLine();
                            grandAzure.AddRoom(roomNum, type);
                        }
                        else
                        {
                            Console.WriteLine("enter Numbers only");
                        }
                        break;
                    case "3":
                        Console.WriteLine("Enter Guest National ID:");
                        string guestId = Console.ReadLine();
                        Console.WriteLine("Enter Room number");
                        string roomN = Console.ReadLine();
                        if (int.TryParse(roomN, out int room1))
                        {
                            grandAzure.BookRoom(guestId, room1);
                        }
                        else
                        {
                            Console.WriteLine("enter Numbers only");
                        }
                        break;
                    case "4":
                        Console.WriteLine("Enter Booking ID To cancel.");
                        if (int.TryParse(Console.ReadLine(), out int boodID))
                        {
                            grandAzure.CancelBooking(boodID);
                        }
                        else
                        {
                            Console.WriteLine("Enter numbers only.");
                        }
                        break;
                    case "5":
                        grandAzure.DisplayAvailableRooms();
                        break;
                    case "6":
                        grandAzure.DisplayBookedRooms();
                        break;
                    case "7":
                        Console.WriteLine("Enter National ID to search:");
                        string searchId = Console.ReadLine();
                        grandAzure.SearchGuestBookings(searchId);
                        break;
                    case "8":
                        grandAzure.DisplayStatistics();
                        break;
                    case "0":
                        Console.WriteLine("Thank you. Good Bay");
                        break;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Plz Enter Number between 0 and 1");
                        break;

                        if (choice != "0")
                        {
                            Console.WriteLine("Press enter to continue.");
                            Console.ReadLine();
                        }
                }
                }
        }
    }
}
