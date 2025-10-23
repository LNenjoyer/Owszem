namespace Owszem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===ORGANIZATOR WYCIECZKI===");
            Console.Write("Liczba uczniów z klasy A: ");

            int A=Convert.ToInt32(Console.ReadLine());
            Console.Write("Liczba uczniów z klasy B: ");
            int B=Convert.ToInt32(Console.ReadLine());
            int aa=A; int bb=B;
            while (aa != bb)
            {
                if (aa > bb)
                {
                    aa -= bb;
                }
                else if (aa < bb)
                {
                    bb -= aa;
                }
            }
            Console.WriteLine($"Maksymalny rozmiar zespołu: {aa} osób");
            Console.WriteLine($"Liczba zespołów z klasy A: {A/aa}");
            Console.WriteLine($"Liczba zespołów z klasy B: {B/aa}");
            Console.WriteLine($"Łączna liczba zespołów: {(B+A)/aa}");
        }
    }
}