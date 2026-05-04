using System;
using System.Collections.Generic;

namespace GrandAzureHotel
{
    //  CLASS: GUEST  

    public class Guest
    {
        // Static field: tracks how many Guest objects were ever created 
        private static int totalGuestsCreated = 0;

        // Private fields 
        private string nationalID;   
        private string fullName;     

        //  Properties 

        // Read-only: NationalID cannot be changed after creation
        public string NationalID
        {
            get { return nationalID; }
        }

        // FullName with validation: rejects null or empty strings
        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Error: Guest name cannot be empty.");
                else
                    fullName = value;
            }
        }

        // Parameterized Constructor 
        public Guest(string name, string id)
        {
            FullName    = name;        // goes through the validated setter
            nationalID  = id;
            totalGuestsCreated++;      // increment static counter on every new guest
        }

        // Copy Constructor (Bonus B-03) 
        public Guest(Guest existingGuest)
        {
            FullName   = existingGuest.FullName;
            nationalID = existingGuest.NationalID + "_COPY";   // unique ID for the copy
            totalGuestsCreated++;
        }

        // Static method: returns the total guests ever created 
        public static int GetTotalGuestsCreated()
        {
            return totalGuestsCreated;
        }

        // Instance method: prints guest details 
        public void DisplayInfo()
        {
            Console.WriteLine($"  Guest Name : {FullName}");
            Console.WriteLine($"  National ID: {NationalID}");
        }
    }


    //CLASS: ROOM
    
    public class Room
    {
        // Private fields 
        private int    roomNumber;
        private string roomType;
        private bool   isBooked;

        // Get-only properties (encapsulation: no external setter) 
        public int    RoomNumber { get { return roomNumber; } }
        public string RoomType   { get { return roomType;   } }
        public bool   IsBooked   { get { return isBooked;   } }

        //  Parameterized Constructor 
        public Room(int number, string type)
        {
            roomNumber = number;
            roomType   = type;
            isBooked   = false;   // all rooms start as available
        }

        // Book the room — returns false if already booked 
        public bool Book()
        {
            if (isBooked)
                return false;

            isBooked = true;
            return true;
        }

        // Cancel booking — makes room available again 
        public void CancelBooking()
        {
            isBooked = false;
        }

        // Print room details 
        public void DisplayInfo()
        {
            string status = isBooked ? "Booked" : "Available";
            Console.WriteLine($"  Room {roomNumber,4} | Type: {roomType,-10} | Status: {status}");
        }
    }


   
    // CLASS: BOOKING                        
    
    public class Booking
    {
        // Static counter: starts at 1001 and auto-increments
        private static int nextBookingID = 1001;

        //  Private fields 
        private int   bookingID;
        private Guest guest;
        private Room  room;

        // Get-only properties 
        public int   BookingID { get { return bookingID; } }
        public Guest Guest     { get { return guest;     } }
        public Room  Room      { get { return room;      } }

        // Parameterized Constructor 
        // Assigns the current ID then increments so the next booking gets the next number
        public Booking(Guest guest, Room room)
        {
            bookingID    = nextBookingID++;   // assign then increment
            this.guest   = guest;
            this.room    = room;
        }

        // Print booking details 
        public void DisplayInfo()
        {
            Console.WriteLine($"  Booking ID : {bookingID}");
            Console.WriteLine($"  Guest      : {guest.FullName}  (ID: {guest.NationalID})");
            Console.WriteLine($"  Room       : {room.RoomNumber} — {room.RoomType}");
        }
    }


    //  CLASS: HOTEL                    
    public class Hotel
    {
        // Private list fields 
        private List<Guest>   guests;
        private List<Room>    rooms;
        private List<Booking> bookings;

        // Auto-implemented read-only property 
        public string HotelName { get; private set; }

        // Parameterized Constructor 
        public Hotel(string name)
        {
            HotelName = name;
            guests    = new List<Guest>();
            rooms     = new List<Room>();
            bookings  = new List<Booking>();
        }

        //  Bonus B-04: Static summary — no instance needed 
        public static void PrintStaticSummary()
        {
            Console.WriteLine("  Welcome to the Grand Azure Hotel Management System.");
            Console.WriteLine("  Manage guests, rooms, and bookings from one central console.");
        }

        // GUEST METHODS

        // R-01: Add a new guest — rejects duplicate National IDs
        public void AddGuest(string name, string id)
        {
            // Check for duplicate ID using Find()
            Guest existing = guests.Find(g => g.NationalID == id);
            if (existing != null)
            {
                Console.WriteLine($"  Error: A guest with National ID '{id}' is already registered.");
                return;
            }

            guests.Add(new Guest(name, id));
            Console.WriteLine($"  Guest '{name}' registered successfully.");
        }

        // Search helper — returns Guest or null
        public Guest FindGuest(string nationalID)
        {
            return guests.Find(g => g.NationalID == nationalID);
        }

        //ROOM METHODS 

        // R-02: Add a new room — rejects duplicate room numbers
        public void AddRoom(int number, string type)
        {
            Room existing = rooms.Find(r => r.RoomNumber == number);
            if (existing != null)
            {
                Console.WriteLine($"  Error: Room {number} already exists.");
                return;
            }

            rooms.Add(new Room(number, type));
            Console.WriteLine($"  Room {number} ({type}) added successfully.");
        }

        // R-05: Show all rooms that are currently available
        public void DisplayAvailableRooms()
        {
            Console.WriteLine("\n  ── Available Rooms ──");
            bool found = false;

            foreach (Room r in rooms)
            {
                if (!r.IsBooked)
                {
                    r.DisplayInfo();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("  No rooms are currently available.");
        }

        // R-06: Show all booked rooms with guest and booking info
        public void DisplayBookedRooms()
        {
            Console.WriteLine("\n  ── Booked Rooms ──");

            if (bookings.Count == 0)
            {
                Console.WriteLine("  No rooms are currently booked.");
                return;
            }

            foreach (Booking b in bookings)
            {
                Console.WriteLine(" ");
                b.DisplayInfo();
            }
        }

        // Bonus B-02: Filter available rooms by type
        public void DisplayAvailableRoomsByType(string type)
        {
            Console.WriteLine($"\n  ── Available {type} Rooms ──");
            bool found = false;

            foreach (Room r in rooms)
            {
                if (!r.IsBooked && r.RoomType.ToLower() == type.ToLower())
                {
                    r.DisplayInfo();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine($"  No available rooms of type '{type}' found.");
        }

        // BOOK METHODS

        // R-03: Book a room — validates guest exists, room exists, room is available
        public void BookRoom(string nationalID, int roomNumber)
        {
            // Step 1: find the guest
            Guest guest = FindGuest(nationalID);
            if (guest == null)
            {
                Console.WriteLine($"  Error: No guest found with National ID '{nationalID}'.");
                return;
            }

            // Step 2: find the room
            Room room = rooms.Find(r => r.RoomNumber == roomNumber);
            if (room == null)
            {
                Console.WriteLine($"  Error: Room {roomNumber} does not exist.");
                return;
            }

            // Step 3: check availability then book
            if (!room.Book())
            {
                Console.WriteLine($"  Error: Room {roomNumber} is already booked.");
                return;
            }

            // Step 4: create the booking and add to list
            Booking booking = new Booking(guest, room);
            bookings.Add(booking);

            Console.WriteLine("  ✓ Booking confirmed!");
            Console.WriteLine($"    Booking ID : {booking.BookingID}");
            Console.WriteLine($"    Guest      : {guest.FullName}");
            Console.WriteLine($"    Room       : {room.RoomNumber} ({room.RoomType})");
        }

        // R-04: Cancel booking by booking ID
        public void CancelBooking(int bookingID)
        {
            // Find the booking first
            Booking booking = bookings.Find(b => b.BookingID == bookingID);
            if (booking == null)
            {
                Console.WriteLine($"  Error: No booking found with ID {bookingID}.");
                return;
            }

            // Free up the room
            booking.Room.CancelBooking();

            // Remove from the active bookings list
            bookings.RemoveAll(b => b.BookingID == bookingID);

            Console.WriteLine($"  Booking {bookingID} has been cancelled. Room {booking.Room.RoomNumber} is now available.");
        }

        // R-07: Find a guest and show their active bookings
        public void SearchGuestBookings(string nationalID)
        {
            Guest guest = FindGuest(nationalID);
            if (guest == null)
            {
                Console.WriteLine($"  No guest found with National ID '{nationalID}'.");
                return;
            }

            Console.WriteLine(" Guest Details ");
            guest.DisplayInfo();

            Console.WriteLine("Active Bookings ");
            bool hasBookings = false;

            foreach (Booking b in bookings)
            {
                if (b.Guest.NationalID == nationalID)
                {
                    Console.WriteLine(" ");
                    b.DisplayInfo();
                    hasBookings = true;
                }
            }

            if (!hasBookings)
                Console.WriteLine("  This guest has no active bookings.");
        }

        // R-08: Hotel statistics report
        public void DisplayStatistics()
        {
            int bookedCount    = bookings.Count;
            int availableCount = rooms.Count - bookedCount;

            Console.WriteLine(" Hotel Statistics ");
            Console.WriteLine($"  Hotel Name         : {HotelName}");
            Console.WriteLine($"  Registered Guests  : {guests.Count}");
            Console.WriteLine($"  Total Rooms        : {rooms.Count}");
            Console.WriteLine($"  Booked Rooms       : {bookedCount}");
            Console.WriteLine($"  Available Rooms    : {availableCount}");
            Console.WriteLine($"  Active Bookings    : {bookings.Count}");
            Console.WriteLine($"  Total Guests Ever  : {Guest.GetTotalGuestsCreated()}");
            Console.WriteLine("  ");
        }
    }


    // CLASS: PROGRAM (ENTRY POINT)             
 
    internal class Program
    {
        static void Main(string[] args)
        {
            // Bonus B-04: static summary — called before creating an instance
            Console.WriteLine(" ");
            Hotel.PrintStaticSummary();
            Console.WriteLine("  ");

            // Create one Hotel instance
            Hotel hotel = new Hotel("Grand Azure");

            //  Seed some rooms and guests so the system is usable immediately 
            hotel.AddRoom(101, "Standard");
            hotel.AddRoom(102, "Standard");
            hotel.AddRoom(201, "Deluxe");
            hotel.AddRoom(202, "Deluxe");
            hotel.AddRoom(301, "Suite");

            hotel.AddGuest("Sara Ahmed",  "OM001");
            hotel.AddGuest("Ali Hassan",  "OM002");
            hotel.AddGuest("Hana Khalid", "OM003");

            // Bonus B-03: demonstrate copy constructor 
            Guest original = new Guest("Omar Nasser", "OM999");
            Guest copy     = new Guest(original);
            Console.WriteLine("\n  [Bonus B-03 — Copy Constructor Demo]");
            Console.WriteLine("  Original:"); original.DisplayInfo();
            Console.WriteLine("  Copy:");     copy.DisplayInfo();
            Console.WriteLine();

            bool running = true;

            while (running)
            {
                Console.WriteLine(" Grand Azure Hotel System ");
                Console.WriteLine("  1. Add Guest");
                Console.WriteLine("  2. Add Room");
                Console.WriteLine("  3. Book a Room");
                Console.WriteLine("  4. Cancel Booking");
                Console.WriteLine("  5. Display Available Rooms");
                Console.WriteLine("  6. Display Booked Rooms");
                Console.WriteLine("  7. Search Guest by National ID");
                Console.WriteLine("  8. Show Hotel Statistics");
                Console.WriteLine("  9. Filter Available Rooms by Type  [Bonus]");
                Console.WriteLine("  0. Exit");
                Console.Write("\n  Enter your choice: ");

                int choice = 0;
                try
                {
                    choice = int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("  Invalid input. Please enter a number.");
                    continue;
                }

                Console.WriteLine();

                switch (choice)
                {
                    // R-01: Add Guest 
                    case 1:
                        Console.Write("  Guest Name       : ");
                        string gName = Console.ReadLine().Trim();

                        Console.Write("  National ID      : ");
                        string gID = Console.ReadLine().Trim();

                        if (string.IsNullOrWhiteSpace(gName) || string.IsNullOrWhiteSpace(gID))
                            Console.WriteLine("  Name and ID cannot be empty.");
                        else
                            hotel.AddGuest(gName, gID);
                        break;

                    //  R-02: Add Room 
                    case 2:
                        Console.Write("  Room Number      : ");
                        int rNum = 0;
                        try { rNum = int.Parse(Console.ReadLine()); }
                        catch (FormatException) { Console.WriteLine("  Invalid room number."); break; }

                        Console.Write("  Room Type (Standard / Deluxe / Suite): ");
                        string rType = Console.ReadLine().Trim();

                        if (string.IsNullOrWhiteSpace(rType))
                            Console.WriteLine("  Room type cannot be empty.");
                        else
                            hotel.AddRoom(rNum, rType);
                        break;

                    // R-03: Book a Room 
                    case 3:
                        Console.Write("  Guest National ID: ");
                        string bGuestID = Console.ReadLine().Trim();

                        Console.Write("  Room Number      : ");
                        int bRoomNum = 0;
                        try { bRoomNum = int.Parse(Console.ReadLine()); }
                        catch (FormatException) { Console.WriteLine("  Invalid room number."); break; }

                        hotel.BookRoom(bGuestID, bRoomNum);
                        break;

                    // R-04: Cancel Booking 
                    case 4:
                        Console.Write("  Booking ID to cancel: ");
                        int cancelID = 0;
                        try { cancelID = int.Parse(Console.ReadLine()); }
                        catch (FormatException) { Console.WriteLine("  Invalid booking ID."); break; }

                        hotel.CancelBooking(cancelID);
                        break;

                    //  R-05: Available Rooms ──
                    case 5:
                        hotel.DisplayAvailableRooms();
                        break;

                    // R-06: Booked Rooms 
                    case 6:
                        hotel.DisplayBookedRooms();
                        break;

                    // R-07: Search Guest 
                    case 7:
                        Console.Write("  Enter National ID: ");
                        string sID = Console.ReadLine().Trim();
                        hotel.SearchGuestBookings(sID);
                        break;

                    // R-08: Statistics 
                    case 8:
                        hotel.DisplayStatistics();
                        break;

                    // Bonus B-02: Filter by room type 
                    case 9:
                        Console.Write("  Enter type (Standard / Deluxe / Suite): ");
                        string filterType = Console.ReadLine().Trim();
                        hotel.DisplayAvailableRoomsByType(filterType);
                        break;

                    // Exit
                    case 0:
                        Console.WriteLine("  Thank you for using Grand Azure Hotel System. Goodbye!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("  Invalid choice. Please enter a number between 0 and 9.");
                        break;
                }
            }
        }
    }
}
