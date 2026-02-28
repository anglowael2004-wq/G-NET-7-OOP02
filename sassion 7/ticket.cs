using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion_7
{
    internal class Ticket
    {
        private string _movieName;
        private double _price;
        private static int _totalcoticketCounter=0;
        public int Ticketid { get; private set; }
        public string MovieName
        {
            get { return _movieName; }
            set { if (!string.IsNullOrWhiteSpace(value))
                    _movieName = value; }
        }
        public double Price
        {
            get { return _price; }
            set { if (value > 0)
                    _price = value; }
        }
        public double priceaftertax=> Price * 1.14;
        public Ticket(string movieName, double price)
        {
            MovieName = movieName;
            Price = price;
            _totalcoticketCounter++;
            Ticketid = _totalcoticketCounter;
        }
        public static int GetTotalTickets()
        {
            return _totalcoticketCounter;
        }
    }
}
