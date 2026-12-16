namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        AddGift();

    }
    static List<string> wishes = new List<string>();
    static void AddGift()
    {
        string wish;
        do
        {
            Console.WriteLine("What do you wish for?");
            wish = Console.ReadLine();
            if (wish.IsWhiteSpace() != true)
            {
                wishes.Add(wish);
            }
        } while (!wish.IsWhiteSpace());
        
         Console.WriteLine("Merry Christmas! \n" + WishList());
         WishAmount();
    }

    static string WishList()
    {
        int i = 0;
        foreach (string wish in wishes)
        {
            i++;
            Console.WriteLine($"{i}. {wish}"); 
        }
        return "";
    }

    static void WishAmount()
    {
        Console.WriteLine(wishes.Count);
        Console.WriteLine("Press Key to end.");
        Console.ReadKey();
    }
}