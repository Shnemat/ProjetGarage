using System;
using System.Globalization;
namespace ProjetGarage.couchePresentation {
 internal static class AccesConsole {
  public static void CreerEcran(string t){Console.Clear();Console.WriteLine(t);Console.WriteLine(new string('-',t.Length));}
  public static string SaisirChaine(string m){Console.Write(m);return Console.ReadLine()??"";}
  public static int SaisirInt(string m){while(true){Console.Write(m);if(int.TryParse(Console.ReadLine(),out int v))return v;Console.WriteLine("Saisissez un entier valide.");}}
  public static decimal SaisirDecimal(string m){while(true){Console.Write(m);if(decimal.TryParse(Console.ReadLine(),NumberStyles.Number,CultureInfo.CurrentCulture,out decimal v))return v;Console.WriteLine("Saisissez un nombre valide.");}}
        public static DateTime SaisirDate(string m)
        {
            while (true)
            {
                Console.Write(m);

                if (DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime d))
                {
                    return d;
                }

                Console.WriteLine("Date invalide. Format attendu : jj/MM/aaaa.");
            }
        }
        public static TimeSpan SaisirHeure(string m)
        {
            while (true)
            {
                Console.Write(m);

                if (TimeSpan.TryParseExact(
                    Console.ReadLine(),
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out TimeSpan h))
                {
                    return h;
                }

                Console.WriteLine("Heure invalide. Format attendu : HH:mm.");
            }
        }
        public static void Attendre(){Console.WriteLine("\nPressez une touche pour continuer...");Console.ReadKey();Console.WriteLine();}
 }
}
