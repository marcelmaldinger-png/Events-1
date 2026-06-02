using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events_1
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Taschenlampe meineLampe = new Taschenlampe();

           
            meineLampe.BatterieLeer += () => Console.WriteLine("Lampe geht aus!");

            
            meineLampe.VerbraucheStrom(50);
            meineLampe.VerbraucheStrom(60); 
        }

    }
}