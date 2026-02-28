using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion_7
{
    internal class Cinema
    {
        private Ticket[] _tickets = new Ticket[20];
        public Ticket this[int index]
        {
            get { return _tickets[index]; }
            set { _tickets[index] = value; }
        }
        public Ticket GetMovieByName(string name)
        { 
         foreach (var t in _tickets)
            {
                if (t != null && t.MovieName == name)
                {
                    return t;
                }
            }
            return null; // Return null if no matching ticket is found
        }
        public bool addTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true; // Ticket added successfully
                }
            }
            return false; // No space to add the ticket
        }
    }
}
