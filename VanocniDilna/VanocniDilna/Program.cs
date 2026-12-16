namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine(AddGift());
        
    }
    static List<string> wishes = new List<string>();
    static string AddGift()
    {
        string wish;
        do
        {
            Console.WriteLine("What do you wish for?");
            wish = Console.ReadLine();
            wishes.Add(wish);
        } while (!wish.IsWhiteSpace());

        return "Merry Christmas!";
    }

    static void WishList()
    {
        foreach (string wish in wishes)
        {
            Console.WriteLine($"");
        }
    }
}