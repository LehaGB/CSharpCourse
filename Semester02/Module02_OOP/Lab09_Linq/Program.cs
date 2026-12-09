MovieCatalog movieCatalogs = new MovieCatalog();

movieCatalogs.Add(new Movie("Крёстный отец", 1972, "Фрэнсис Форд Коппола", 9.2));
movieCatalogs.Add(new Movie("Тёмный рыцарь", 2008, "Кристофер Нолан", 8.9));
movieCatalogs.Add(new Movie("Форрест Гамп", 1994, "Роберт Земекис", 8.8));

Console.WriteLine("=== Все фильмы ===");
movieCatalogs.PrintAll();


Console.WriteLine("\n=== Поиск ===");
Movie? found = movieCatalogs.FindByTitle("Крёстный отец");
if (found != null)
    Console.WriteLine($"Найден: {found}");
else
    Console.WriteLine("Не найден");

Movie? missing = movieCatalogs.FindByTitle("Титаник");
if (missing != null)
    Console.WriteLine($"Найден: {missing}");
else
    Console.WriteLine("Титаник не найден");

Console.WriteLine("\n=== Топ-2 ===");

foreach (Movie item in movieCatalogs.GetTopRated(2))
{
    Console.WriteLine(item);
}

Console.WriteLine("\n=== Фильмы Нолана ===");
foreach (Movie m in movieCatalogs.GetByDirector("Кристофер Нолан"))
    Console.WriteLine(m);

Console.WriteLine($"\nСредний рейтинг: {movieCatalogs.GetAverageRating():F2}");

public class Movie
{
    private int _year;
    private double _rating;
    public string Title { get; }
    public string Director { get; }
    public int Year
    {
        get { return _year; }
        set
        {
            if(value >= 1888 && value <= 2026)
            {
                _year = value;
            }
            else
            {
                throw new ArgumentException("Фильм не может быть из будущего или раньше созданного первого фильма 1888 года");
            }
        }
    }

    public double Rating
    {
        get { return _rating; }
        set
        {
            if(value >= 0.0 && value <= 10.0)
            {
                _rating = value;
            }
            else
            {
                throw new ArgumentException("Некорректная оценка фильма");
            }
        }
    }

    public override string ToString()
    {
        return $"«{Title}» : {Year} год, режиссер: {Director}, рейтинг: {Rating}";
    }
    public Movie(string title, int year, string director, double rating)
    {
        Title = title;
        Year = year;
        Director = director;
        Rating = rating;
    }
}
class MovieCatalog
{
    private List<Movie> _movies = new List<Movie>();
    private Dictionary<string, Movie> _byTitle = new Dictionary<string, Movie>();
    public void Add(Movie movie)
    {
        _movies.Add(movie);
        _byTitle[movie.Title] = movie;
    }
    public void PrintAll()
    {
        foreach (Movie item in _movies)
        {
            Console.WriteLine($"{item}");
        }
    }

    public Movie? FindByTitle(string title)
    {
        if(_byTitle.TryGetValue(title, out var value))
        {
            return value;
        }
        return null;
    }

    public List<Movie> GetTopRated(int count)
    {
        return _movies.OrderByDescending(m => m.Rating).Take(count).ToList();
    }

    public List<Movie> GetByDirector(string director)
    {
        return _movies.Where(m => m.Director == director).ToList();
    }

    public double GetAverageRating()
    {
        return _movies.Average(m => m.Rating);
    }
}
