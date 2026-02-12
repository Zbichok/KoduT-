using System;
using System.Collections.Generic;
using System.Text;

namespace KoduTöö_Stoljarov_Timofei
{
    public class Pood
    {
        public static void Pood()
        {
            double hindPiim = 1.20;
            double hindSai = 0.90;
            double hindLeib = 1.50;

            double summa = 0;
            string ostud = "";

            Console.Write("Kas soovid osta piima?: ");
            string piim = Console.ReadLine();
            if (piim == "jah")
            {
                summa += hindPiim;
                ostud += "piim ";
            }

            Console.Write("Kas soovid osta saia?: ");
            string sai = Console.ReadLine();
            if (sai == "jah")
            {
                summa += hindSai;
                ostud += "sai ";
            }

            Console.Write("Kas soovid osta leiba?: ");
            string leib = Console.ReadLine();
            if (leib == "jah")
            {
                summa += hindLeib;
                ostud += "leib ";
            }

            if (ostud == "")
                Console.WriteLine("Sa ei ostnud midagi.");
            else
                Console.WriteLine("Ostetud: " + ostud + "Kokku: " + summa + " €.");
        }
    }
}
