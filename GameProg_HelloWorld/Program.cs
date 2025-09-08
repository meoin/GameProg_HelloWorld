using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg_HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Michael";
            string nscc_id;
            int obligatory_integer_variable = 7;
            obligatory_integer_variable -= 1;
            bool verify_name = false;

            Console.ForegroundColor = ConsoleColor.DarkGreen;

            Console.WriteLine("Hello World!");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Wait your name isn't World. What's your name?:");
            name = Console.ReadLine();
            Console.Clear();
            Console.WriteLine("Hello " + name + "!");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("What's your NSCC ID? Including the w! (please do a lower case w):");
            nscc_id = Console.ReadLine();
            if (nscc_id == Environment.UserName) { verify_name = true; }
            Console.Clear();
            Console.WriteLine("That could be " + verify_name + "!");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Anyways, have a nice day! Stop pressing buttons on the keyboard please. It hurts...");
            Console.ReadKey();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.DarkRed;

            Console.WriteLine("Ouch! Stop it!!!");
            Console.ReadKey();
            Console.Clear();
            Console.Write("Yeowch!! ");
            Console.ReadKey();
            Console.Write(" OOF!! ");
            Console.ReadKey();
            Console.Write(" YOWWIEEE!! ");
            Console.ReadKey();
            Console.Write(" OWA OWA OWWW!!!");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("ENOUGH!!! Do that again and I'll turn this whole command prompt window around. Don't test me!");
            Console.ReadKey();
        }
    }
}
