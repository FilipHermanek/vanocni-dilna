namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        AddGift();
    }

    static void AddGift()
    {
        string wish;
        List<string> wishes = new List<string>();
        do
        {
            Console.WriteLine("What do you wish for?");
            wish = Console.ReadLine();
            wishes.Add(wish);
        } while (!wish.IsWhiteSpace());

        Console.WriteLine("Merry Christmas.");
    }
    
}