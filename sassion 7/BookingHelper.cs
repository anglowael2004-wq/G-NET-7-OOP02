using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion_7
{
    internal class BookingHelper
    {
        private static int _bookingCounter = 0;
        public static double CalcGroupDiscount (double price,int number)
        {
            double toyalprice = price * number;
            if (number >= 5)
            {
                return toyalprice * 0.9; // Apply a 10% discount for groups of 5 or more
            }
        }
        public static string GetTotalBookings()
        {
           _bookingCounter++;
            return $"_bookingCounter";
        }

    }
}
