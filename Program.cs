using Assignment_01_OOP.Classes;
using Assignment_01_OOP.Classes.Childs;
using Assignment_01_OOP.enums;
using Assignment_01_OOP.interfaces;
using Assignment_01_OOP.structs;
using Assignment_01_OOP.utilities;
using System;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Threading.Channels;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_01_OOP
{
    internal class Program
    {
      
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Q1 : What is an interface in C#? Why do we use interfaces instead of depending on concrete classes directly? Mention at least three benefits of using interfaces.
            //An interface in C# is a contract that defines a set of methods (and properties) without implementation.
            //Any class that implements the interface must provide the actual implementation of those members.
            //Loose Coupling
            //Code depends on interface, not a specific class
            //You can easily replace one implementation with another
            //Flexibility & Extensibility
            //You can add new classes without modifying existing code
            //Just implement the same interface
            //Multiple Implementations
            //A class can implement multiple interfaces, allowing for more flexible design
            //Easier Testing(Mocking)
            //You can create fake/ mock implementations for testing
            //No need to rely on real objects(like database, API, etc.)
            //Supports Multiple Inheritance(Indirectly)
            //C# does not support multiple inheritance of classes
            //But a class can implement multiple interfaces
            #endregion
            #region Q2 : Look at the following code and answer the questions below:
            #region a) What is the problem with this design? Both interfaces have a method called Greet() — how does the class handle it currently?
            //Do the exact same thing — we can't give them different behavior!
            //The class provides one single implementation
            #endregion
            #region b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan"? What is this technique called?
            //Explicit Interface Implementation means implementing interface members in a way that they are accessible only through the interface reference.
            #endregion
            #region c) After applying your fix, can you call Greet() directly on a Translator object (e.g. translator.Greet())? Why or why not? How do you call each version?
            //Explicit members are hidden from the class reference. You must cast to the interface first.
            //You MUST use interface reference to call explicit members

            #endregion
            #endregion
            #region Q3 : Explain the difference between a shallow copy and a deep copy. When would you use each one? What is the risk of using a shallow copy when the object has reference-type fields?
            //A shallow copy creates a new object, but copies references of nested objects instead of duplicating them.
            //Value types : copied normally
            //Reference types : shared between original and copy
            //A deep copy creates a new object and duplicates everything, including all nested objects.
            //Value types : copied
            //Reference types : also fully copied(new instances)
            //Use Shallow Copy when:
            //Object contains only value types
            //Or you don’t care if nested objects are shared
            //For performance(faster, less memory)
            //Use Deep Copy when:
            //Object has reference - type fields(lists, objects, etc.)
            //You need a completely independent copy
            //Changes in one object must NOT affect the other
            //Risk of Using Shallow Copy
            //If the object contains reference - type fields, both copies will point to the same internal objects.
            #endregion

            #region Q4 : Look at the following code and determine the output. Explain why.
            //Dev - Testing
            //QA - Testing
            //String is immutable, so when we do dev.Name = "Testing", it creates a new string object and assigns it to dev.Name. QA still references the original "Dev" string, so it remains unchanged.
            //If we had a mutable object (like a class with properties), both dev and qa would reference the same object, and changes through one reference would affect the other. But since strings are immutable, they behave like value types in this context.
            #endregion
            #endregion
            #region Part 02 : Practical (Extending the Movie Ticket Booking System)
            Console.WriteLine("===== Cinema Opened =====");
            Cinema cinema = new Cinema();

           cinema.OpenCinema();
            Ticket t1 = new StandardTicket("Avatar", 100, "A5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Batman", 150, true);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);
            Console.WriteLine("===== All Tickets =====");
            cinema.PrintAllTickets();


            Console.WriteLine("===== Clone Test =====");
            Ticket clonedT1 = (Ticket)t1.Clone();
            clonedT1.MovieName = "Karate Kid";
            t1.PrintTicket();
             clonedT1.PrintTicket();
            Console.WriteLine("===== After Cancellation =====");
            t1.CancelBooking();
                t1.PrintTicket();
            Console.WriteLine("===== BookingHelper.PrintAll =====");
            BookingHelper.PrintAllTickets(new IPrint[] {t1,t2,t3} );
            //Console.WriteLine("===== SetPrice Test =====");
            //t1.SetPrice(150);
            //decimal newPrice = (decimal)t1.Price;
            //Console.WriteLine($"Setting price directly: {newPrice}");
            //t1.SetPrice(100m, 1.5m);
            //newPrice = (decimal)t1.Price;
            //Console.WriteLine($"Setting price with a decimal multiplier: {newPrice}");




            //Console.WriteLine("===== All Tickets =====");
            //cinema.PrintAllTickets();
            //Console.WriteLine("===== Process Single Ticket =====");
            //Cinema.ProcessTicket(t2);
            //Console.WriteLine("===== Cinema Closed =====");
            //cinema.CloseCinema();


            #endregion
        }
    }
}
