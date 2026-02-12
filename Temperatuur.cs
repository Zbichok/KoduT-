using System;
using System.Collections.Generic;
using System.Text;

namespace KoduTöö_Stoljarov_Timofei
{
    public class Temperatuur
    {
        public static void temperatuur()
        {
            Console.Write("Sisesta temperatuur: ");
            double temp = double.Parse(Console.ReadLine());

            if (temp > 18)
                Console.WriteLine("Temperatuur on üle 18 kraadi.");
            else
                Console.WriteLine("Temperatuur ei ole üle 18 kraadi.");
        }
    }
}
