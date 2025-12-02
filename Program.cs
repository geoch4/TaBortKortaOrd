namespace TaBortKortaOrd
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Skapar en lista med ord
            List<string> words = new List<string>()
        {
            "hej", "på", "dig", "min", "vän", "i", "dag"
        };

            // RemoveAll tar bort alla ord som matchar villkoret
            // w.Length < 3 betyder: ord med färre än 3 bokstäver
            words.RemoveAll(w => w.Length < 3);

            // Skriver ut resultatet
            Console.WriteLine("Ord som är 3 bokstäver eller längre:");

            foreach (string word in words)
            {
                Console.WriteLine(word);
            }
        }
    }
}
//5.Ta Bort Korta Ord
//Givet en lista med ord, ta bort alla ord som är kortare än 3 bokstäver.
// 💡 Tips: Använd.RemoveAll() med ett villkor (lambda-uttryck).