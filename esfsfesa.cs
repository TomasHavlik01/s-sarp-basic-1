using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("kolik jablek is našel? ");
            int počet = int.Parse(Console.ReadLine());
            if (počet > 15)
            {
                Console.WriteLine("máš dost jablek");
            }
            else
            {
                Console.WriteLine("málo jablek");
            }
        }
    }
}
