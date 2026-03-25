using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Assignment_01_OOP.interfaces;
namespace Assignment_01_OOP.Classes
{
    internal class Cinema 
    {
        private Projector projector = new Projector();
        public string CinemaName { get; set; }
        //Array of tickets       
        //3. Create a `Cinema` class that 
        //holds up to 20 tickets 
        //using a private array.Add the following:
        private Ticket[] Projector = new Ticket[20];
        #region Allow User To get and set tickets by index if the index is out of range, the getter returns null and the setter does nothing.


        public Ticket this[int index]
        {
            get
            {
                if (index < Projector.Length)
                    return Projector[index];
                else
                    return null;
            }
            set
            {
                if (index < Projector.Length)
                    Projector[index] = value;

            }

        }
        #endregion
        #region Allow User To Get Movie By movieName that returns the first ticket found matching the given movie name, or null if not found.

        public Ticket this[string movieName]
        {
            get
            {
                foreach (Ticket ticket in Projector)
                {
                    if (ticket.MovieName == movieName)
                    {
                        return ticket;
                    }
                }
                    return null;
            }


        }
        #endregion
        //Methods
        #region Methods
        #region A method `AddTicket(Ticket t)` that adds a ticket to the first available (null) slot. Returns true if added, false if the cinema is full.
       public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < Projector.Length; i++)
            {
                if (Projector[i]==null)
                {
                    Projector[i] = t;
                    return true;
                }
            }
            return false;
            
        }
        #endregion
        #region PrintAllTickets() — prints all tickets.
        public void PrintAllTickets()
        {
            foreach (IPrint t in Projector)
            {
                if (t != null)
                    t.PrintTicket();
            }
        }

        public void OpenCinema()
        {
            projector.Start();
        }
        public void CloseCinema()
        {
            projector.Stop();
        }
        //public static void ProcessTicket(IPrint t)
        //{
        //   t.PrintTicket(); 
        //}
        #endregion
        #endregion

    }
}
