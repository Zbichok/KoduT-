using System;
using System.Collections.Generic;
using System.Text;

namespace KoduTöö_Stoljarov_Timofei
{
    public class allahindlus
{
        public static void allahindlus()
        {
            Console.WriteLine("Sisesta 30% allahindlus");
            double allahindlus = double.Parse(Console.ReadLine());

            double algneHind = allahindlus * 100 / 30; 
            Console.WriteLine("Alghind oli umbes " + algneHind.ToString("F2") + "euro.");
        }
    }
}
