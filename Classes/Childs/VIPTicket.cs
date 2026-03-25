using Assignment_01_OOP.interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_OOP.Classes.Childs
{
    internal class VIPTicket : Ticket, IPrint
    { 
        // fields
        #region Fields
        private bool loungeAccess;
        private decimal serviceFee;
        #endregion
        //Constructors
        #region Constructors
        public VIPTicket(string movieName, double price, bool loungeAccess) : base(movieName, price, true)
        {
            this.loungeAccess= loungeAccess;

            this.serviceFee = 50;
        }
        #endregion
        //Properties
        #region Properties
        public bool LoungeAccess
        {
            get { return loungeAccess; }
            set
            {
                loungeAccess = value;
            }
        }
        public decimal ServiceFee
        {
            get { return serviceFee; }
            set
            {
                serviceFee = value;
            }
        }   
        #endregion

        //Overwrite toString()
        #region MyRegion
        public override string ToString()
        {



            double beforeDiscount = disountAmount;

            ApplyDiscount(disountAmount);


            string tikectInfo = $"Found : Ticket #{TicketId} Movie : {MovieName}  | Price : {Price:F} | After tax ({14}% tax) : {CalcTotal(14):F} | Lounge : {loungeAccess} | Service Fee : {serviceFee} EGP";
            return tikectInfo;
        }
        #endregion
        //OverRidden Methods
        public override void PrintTicket()
        {
            string booking = (BookingStatus) ? "Yes" : "No";
            Console.WriteLine($"TicketId : {TicketId} | Movie Name {MovieName} | Price : {Price} | Price After Tax : {PriceAfterTax} | Lounge Access : {LoungeAccess} | Service Fee : {ServiceFee} | Booking : {booking}");
        }
        public override object Clone()
        {
            StandardTicket copy = (StandardTicket)base.Clone();
            return (Ticket)copy;
        }
    }
}
