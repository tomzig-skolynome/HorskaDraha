namespace HorskaDraha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string jmeno;
            int vek;
            int vyska;

            Console.WriteLine("Vitejte na Horske Draze verze 2");
            Console.WriteLine("Zadej sve jmeno a zmackni ENTER");
            jmeno = Console.ReadLine();
            Console.WriteLine("zadej vek");
            vek = int.Parse(Console.ReadLine()); //vysledek ReadLine obalit do konvertni funkce
            Console.WriteLine("zadej vysku");
            vyska = int.Parse(Console.ReadLine());

            if (vek >= 18 && vyska <= 150)
            {
                Console.WriteLine("Vstup povolen, na vlastni riziko");
            }
            else if (vek >= 12 && vyska >= 150)
            {
                Console.WriteLine("Vstup povolen");
            }
            else
            {
                Console.WriteLine("Vstup je zamitnut");
            }

        }
    }
}
