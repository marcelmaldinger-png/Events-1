using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events_1
{
    class Taschenlampe
    {
        public event Action BatterieLeer;

        public int BatterieStand { get; set; } = 100;



        public void VerbraucheStrom(int menge)
        {
            BatterieStand -= menge;
            Console.WriteLine($"Batteriestand: {BatterieStand}%");

       
            if (BatterieStand <= 0)
            {
                BatterieLeer?.Invoke();
            }
        }



    }
}



