using Assignment_01_OOP.enums;
using Assignment_01_OOP.interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_OOP.Classes.Childs
{
    internal class IMAXTicket:Ticket 
    {
        // fields
        #region Fields
        private bool is3D;

        #endregion
        //Constructors
        #region Constructors
        public IMAXTicket(string movieName, double price, bool Is3d) : base(movieName, price, true)
        {
            this.Is3D = Is3d;
            if (Is3d)
                price += 30;

        }

        #endregion
        //Properties
        #region Properties
        public bool Is3D
        {
            get { return is3D; }
            set
            {
                is3D = value;
            }
        }

        #endregion

        //Overwrite toString()
        #region MyRegion
        public override string ToString()
        {



            double beforeDiscount = disountAmount;

            ApplyDiscount(disountAmount);

            string IMAX = (Is3D) ? "Yes" : "No";
            string tikectInfo = $"Found : Ticket #{TicketId} Movie : {MovieName}  | Price : {Price:F} | After tax ({14}% tax) : {CalcTotal(14):F} | IMAX : {IMAX}";
            return tikectInfo;
        }
        #endregion
        //OverRidden Methods
        public override void  PrintTicket()
        {
         string booking= (BookingStatus) ? "Yes" : "No";
            Console.WriteLine($"TicketId : {TicketId} | Movie Name {MovieName} | Price : {Price} | Price After Tax : {PriceAfterTax} | IMAX 3D : {Is3D} | Booking : {booking}");
        }

        public override object Clone()
        {
        IMAXTicket copy = (IMAXTicket)base.Clone();
            return (Ticket)copy;
        }
    }
}
