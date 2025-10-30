namespace DemoAllocazione
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Biblioteca");

            Libro[] vettore = new Libro[1000];
            vettore[0] = new Libro();
            vettore[0].Titolo = "Il nome della rosa";
            vettore[0].Autore = "Umberto Eco";


            List<Libro> biblioteca = new List<Libro>();
            string continua = "s";
            while (continua == "s")
            {
                Console.WriteLine("Inserisci i dati del nuovo libro: ");
                Libro libro = new Libro();
                Console.WriteLine("Titolo:");
                libro.Titolo = Console.ReadLine();
                Console.WriteLine("Autore:");
                libro.Autore = Console.ReadLine();
                
                biblioteca.Add(libro);

                Console.WriteLine("Continua?");
                continua = Console.ReadLine();
            }

        }
    }
}
