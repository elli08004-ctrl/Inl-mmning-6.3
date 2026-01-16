using System;
namespace upg_6._3
{
    class Program
    {
        static void Meny()
        {
            Console.WriteLine("Välj ett alternativ:");
            Console.WriteLine("1. Addera tre tal");
            Console.WriteLine("2. Jämför två tal");
            Console.WriteLine("3. Avsluta programmet");
        }
        static int Addera(int tal1, int tal2, int tal3)
        {
            return tal1 + tal2 + tal3;
        }

        static int Störst(int tal1, int tal2)
        {
            if (tal1 > tal2)
            {
                return tal1;
            }
            else if (tal2 > tal1)
            {
                return tal2;
            }
            else
            {
                return tal1;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Det här är ett meny program");
            Meny();
            string användare = Console.ReadLine();

            while(användare != "3")
            {
                
                switch (användare)
                {
                    case "1":
                        Console.WriteLine("Vilka tal vill du addera?");
                        int T1 = int.Parse(Console.ReadLine());
                        int T2 = int.Parse(Console.ReadLine());
                        int T3 = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Summan är {Addera(T1, T2, T3)}");
                        break;

                    case "2":
                        Console.WriteLine("Vilka tal vill du jämföra?");
                        int J1 = int.Parse(Console.ReadLine());
                        int J2 = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Det största talet är {Störst(J1, J2)}");
                        break;

                    default:
                        Console.WriteLine("Du gav inte ett giltigt elternativ >:(");
                        break;
                }
                Meny();
                användare = Console.ReadLine();
            }
        }
        

    }
}