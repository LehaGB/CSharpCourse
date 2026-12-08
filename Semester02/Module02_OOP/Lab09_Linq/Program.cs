
List<Book> books = new List<Book>
{
    new Book("Война и мир", "Л. Н. Толстой", 1869, 1225),
    new Book("C# в действии", "Джон Скит", 2021, 850),
    new Book("Мастер и Маргарита", "М. А. Булгаков", 1967, 480),
    new Book("Чистый код", "Роберт Мартин", 2008, 464),
};

var modern = books.Where(b => b.Year >= 2000).OrderBy(b => b.Title).ToList();

foreach (Book b in modern)
{
    Console.WriteLine(b.Title);
}

int total = books.Sum(b => b.Pages);
Console.WriteLine(total);


bool hasTolstoy = books.Any(b => b.Author == "Л. Н. Толстой");
Console.WriteLine($"Толстой есть? {hasTolstoy}");


class Book
{
    private int _pages;

    public string Author { get; }

    public int Year { get; }

    public int Pages
    {
        get
        {
            return _pages;
        }
        set
        {
            if (value > 0)
            {
                _pages = value;
            }
            else
            {
                throw new ArgumentException("Страниц должно быть больше 0");
            }
        }
    }

    public string Title{ get; }

    public Book(string title, string author, int year, int pages)
    {
        Title = title;
        Author = author;
        Year = year;
        Pages = pages;
    }
}
