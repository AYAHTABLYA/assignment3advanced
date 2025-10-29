namespace MyApp;

public delegate string BookDelegate(Book B);
internal class Program
{
    static void Main()
    {
        List<Book> books = new List<Book>()
        {
            new Book("111","C# Basics", new string[]{"Yara"}, new DateTime(2020,5,5), 150),
            new Book("222","ASP.NET", new string[]{"Ali","Sara"}, new DateTime(2022,10,1), 250)
        };

        BookDelegate del = new BookDelegate(Bookfunction.GetTitle);

        Func<Book, string> f = new Func<Book, string>(del);

        LibraryEngine.ProcessBooks(books, f);


        Console.WriteLine("\n(B) BCL Delegate (Func<Book,string>):");

        Func<Book, string> funcPtr = Bookfunction.GetAuthors;

        LibraryEngine.ProcessBooks(books, funcPtr);


        Console.WriteLine("\n(C) Anonymous Method (GetISBN):");

        Func<Book, string> fPtr = delegate (Book B)
        {
            return B.ISBN;
        };

        LibraryEngine.ProcessBooks(books, fPtr);


        Console.WriteLine("\n(D) Lambda Expression (GetPublicationDate):");

        Func<Book, string> fPtr2 = (B) => B.PublicationDate.ToShortDateString();

        LibraryEngine.ProcessBooks(books, fPtr2);
    }
}
public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; }

    public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
    {
        ISBN = _ISBN;
        Title = _Title;
        Authors = _Authors;
        PublicationDate = _PublicationDate;
        Price = _Price;
    }

    public override string ToString()
    {
        return $"ISBN: {ISBN}\nTitle: {Title}\nAuthors: {string.Join(", ", Authors)}\nPublication Date: {PublicationDate.ToShortDateString()}\nPrice: {Price} EGP";
    }
}


public class Bookfunction
{
    public static string GetTitle(Book B)
    {
        return B.Title;
    }

    public static string GetAuthors(Book B)
    {
        return string.Join(", ", B.Authors);
    }

    public static string GetPrice(Book B)
    {
        return B.Price.ToString() + " EGP";
    }

    public static string GetISBN(Book B)
    {
        return B.ISBN;
    }

    public static string GetPublicationDate(Book B)
    {
        return B.PublicationDate.ToShortDateString();
    }
}

public class LibraryEngine
{
    public static void ProcessBooks(List<Book> bList, Func<Book, string> fPtr)
    {
        foreach (Book B in bList)
        {
            Console.WriteLine(fPtr(B));
        }
    }
}

