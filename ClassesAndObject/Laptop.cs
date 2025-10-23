using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesAndObject
{
    class Laptop
    {

        public string Brand { get; set; }



        public string ScreenSize { get; set; }



        public int BatteryLife { get; set; }



        public bool PowerOn()
        {

            Console.WriteLine($"Booting up....{Brand}");
            return true;
        }
        public void OpenApplication(string applicationName)
        {
            Console.WriteLine("Opening" + applicationName);
        }
        public void sleep(int sleepInSeconds)
        {
            Console.WriteLine("Computer will sleep" + sleepInSeconds);

        }
    }
}
