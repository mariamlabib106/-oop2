namespace ConsoleApp6
{
    #region  part2

    public enum TicketType
    {
        Regular,
        VIP,
        Premium
    }

    public struct SeatLocation
    {
        public int Row { get; set; }
        public int SeatNumber { get; set; }

        public SeatLocation(int row, int seatNumber)
        {
            Row = row;
            SeatNumber = seatNumber;
        }

        public override string ToString()
        {
            return $"Row: {Row}, Seat: {SeatNumber}";
        }
    }

    #endregion

    #region Ticket Class

    public class Ticket
    {
        private string movieName;
        private double price;

        private static int ticketCounter = 0;

        public int TicketId { get; }

        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax
        {
            get => Price * 1.14;
        }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }

    #endregion

    #region Cinema Class

    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public Ticket GetByMovieName(string movieName)
        {
            foreach (var ticket in tickets)
            {
                if (ticket != null &&
                    ticket.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
                    return ticket;
            }
            return null;
        }
    }

    #endregion

    #region BookingHelper

    public static class BookingHelper
    {
        private static int bookingCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                return total * 0.9; // 10% discount

            return total;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }

    #endregion



    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            /*
             * a)
             * the promblem is field is public and not exsit validation in method 
             * b)
             * make field privat ,check the acount check balance
             * c)
             * بنكسر مبدا data hiding ان البيانات متبقاش محميه واى حد يقدر يعدل عليها 
             * مش هنقدر نضيف validation 
             */

            #endregion
            #region q2
            /*
             * field is variable بنخزن فيه الداتا منقدرش نعمل عليه validation  وهو لوحده ومنقدرش نتحكم فى read ,write بتوعه 
             * property هى بتقدر توصلنا ل field من خلال get ,set وتحتوى على logic عاجى ونقدر نعمل فيها validation 
            
      * public class Rectangle
//{
//    public double Width { get; set; }
//    public double Height { get; set; }

//    public double Area
//    {
//        get
//        {
//            return Width * Height;
//        }
//    }
//}
             */
            #endregion
            #region q3
            /*
             *a) called   indexer اغرض منه يخلى oject يتعامل زى array
             * b) IndexOutOfRangeException
           لأن index 10 مش موجود
            indexer safer نضيف validation  


            ------------------------------------
            public string this[int index]
{
    get
    {
        if (index < 0 || index >= names.Length)
            throw new IndexOutOfRangeException("Invalid index");

        return names[index];
    }

    set
    {
        if (index < 0 || index >= names.Length)
            throw new IndexOutOfRangeException("Invalid index");

        names[index] = value;
    }
}
             * 
             * c) yes;
             * ------------------------------------------------------
             * public class Students
{
    private List<string> names = new List<string>();

    // Index by number
    public string this[int index]
    {
        get { return names[index]; }
        set { names[index] = value; }
    }

    // Index by name
    public int this[string name]
    {
        get { return names.IndexOf(name); }
    }
}
             */
            #endregion
            #region q4
            /*a)
             * ده معنا ان field ده كل oject مشتركين فيه معنا ان هو تابع لclass مش object 
             * "item" field كل الoject مشتركين فيه عشان استخدمه لازم اكريت oject فى الاول
             * b)
             * لا لان static method متقدرش تنادى غير static mwmber بس مباشرة متقدرش توصل ل instance member 
             */
            #endregion
            //-----------------------------------------------------------
            #region part2
            static void Main()
            {
                Cinema cinema = new Cinema();

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"\nEnter Data For Ticket {i + 1}");

                    Console.Write("Movie Name: ");
                    string movieName = Console.ReadLine();

                    Console.Write("Ticket Type (0=Regular,1=VIP,2=Premium): ");
                    TicketType type = (TicketType)int.Parse(Console.ReadLine());

                    Console.Write("Seat Row: ");
                    int row = int.Parse(Console.ReadLine());

                    Console.Write("Seat Number: ");
                    int seatNumber = int.Parse(Console.ReadLine());

                    Console.Write("Price: ");
                    double price = double.Parse(Console.ReadLine());

                    Ticket ticket = new Ticket(
                        movieName,
                        type,
                        new SeatLocation(row, seatNumber),
                        price);

                    cinema.AddTicket(ticket);
                }

                Console.WriteLine("\n--- All Tickets ---");

                for (int i = 0; i < 3; i++)
                {
                    var t = cinema[i];

                    Console.WriteLine($"ID: {t.TicketId}");
                    Console.WriteLine($"Movie: {t.MovieName}");
                    Console.WriteLine($"Type: {t.Type}");
                    Console.WriteLine($"Seat: {t.Seat}");
                    Console.WriteLine($"Price: {t.Price}");
                    Console.WriteLine($"After Tax: {t.PriceAfterTax}");
                    Console.WriteLine("---------------------");
                }

                Console.Write("\nSearch Movie Name: ");
                string searchName = Console.ReadLine();

                var found = cinema.GetByMovieName(searchName);

                if (found != null)
                    Console.WriteLine($"Found Ticket ID: {found.TicketId}");
                else
                    Console.WriteLine("Movie Not Found");

                Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

                Console.WriteLine($"Booking Ref 1: {BookingHelper.GenerateBookingReference()}");
                Console.WriteLine($"Booking Ref 2: {BookingHelper.GenerateBookingReference()}");

                double discount = BookingHelper.CalcGroupDiscount(5, 80);
                Console.WriteLine($"Group Discount (5 tickets * 80): {discount}");
            }
            #endregion
        }
    }
}
