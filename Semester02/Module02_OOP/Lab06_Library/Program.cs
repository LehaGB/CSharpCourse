Book book1 = new Book("Война и мир", "Л. Н. Толстой", 1869, 1225);
Book book2 = new Book("C# в действии", "Джон Скит", 2021, 850);
Magazine magazine = new Magazine("Наука и Жизнь", 2024, 5);

Reader ivan = new Reader("Иван");
Reader petr = new Reader("Пётр");

Console.WriteLine("=== Иван берёт книгу 1 ===");
ivan.BorrowItem(book1);

Console.WriteLine("\n=== Иван пытается взять ту же книгу ===");
ivan.BorrowItem(book1);              // уже выдана — отказ (через Borrow)

Console.WriteLine("\n=== Пётр пытается взять журнал ===");
petr.BorrowItem(magazine);           // не IBorrowable — отказ

Console.WriteLine("\n=== Пётр берёт книгу 2 ===");
petr.BorrowItem(book2);

Console.WriteLine("\n=== Что взяли ===");
ivan.PrintBorrowed();
petr.PrintBorrowed();

Console.WriteLine("\n=== Иван возвращает книгу 1 ===");
book1.Return();

Console.WriteLine("\n=== Пётр берёт книгу 1 ===");
petr.BorrowItem(book1);              // теперь можно

Console.WriteLine();
petr.PrintBorrowed();


Console.WriteLine("\n=== Проверка: место кончилось ===");

Reader reader = new Reader("Тестовый");
for (int i = 0; i < 6; i++)
{
    Book testBook = new Book($"Книга {i + 1}", "Автор", 2020, 100);
    reader.BorrowItem(testBook);
}


Console.WriteLine("\n=== Пётр резервирует журнал ===");
if (magazine is IReservable res)
{
    res.Reserve("Пётр");
}

abstract class LibraryItem
{
    private int _year;
    public  string Title { get; }
    public abstract string ItemType { get; }

    protected LibraryItem(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public int Year
    {
        get
        {
            return _year;
        }
        set
        {
            if(value >= 1450 && value <= 2026)
            {
                _year = value;
            }
            else
            {
                throw new ArgumentException("Год должен быть в диапазоне 1450..2026");
            }
        }
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"{ItemType} : {Title}, {_year} год");
    }
}

class Book : LibraryItem, IBorrowable
{
    private int _pages;
    private bool _isBorrowed;

    public bool IsBorrowed => _isBorrowed;

    public string Author { get; }

    public int Pages
    {
        get
        {
            return _pages;
        }
        set
        {
            if(value > 0)
            {
                _pages = value;
            }
            else
            {
                throw new ArgumentException("Страниц должно быть больше 0");
            }
        }
    }

    public override string ItemType => "Книга";

    public Book(string title, string author, int year, int pages) : base(title, year)
    {
        Author = author;
        Pages = pages;
    }
     

    public bool Borrow(string readerName)
    {
        if (_isBorrowed)
        {
            Console.WriteLine($"{Title} уже выдана");
            return false;
        }
        _isBorrowed = true;
        Console.WriteLine($"Книга «{Title}» выдана читателю {readerName}");
        return true;
    }


    public void Return()
    {
        if (!_isBorrowed)
        {
            Console.WriteLine($"{Title} не была выдана");
            return;
        }
        _isBorrowed = false;
        Console.WriteLine($"Книга «{Title}» была возвращена");
    }


    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Автор: {Author}, {Pages} страниц");
    }
}

class Magazine : LibraryItem, IReservable
{
    private int _issueNumber;
    public override string ItemType => "Журнал";

    public int IssueNumber
    {
        get
        {
            return _issueNumber;
        }
        set
        {
            if(value > 0)
            {
                _issueNumber = value;
            }
            else
            {
                throw new ArgumentException("Номер выпуска не может быть меньше или равному 0");
            }
        }

    }

    public Magazine(string title, int year, int issueNumber) : base(title, year)
    {
        IssueNumber = issueNumber;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Выпуск № {_issueNumber}");
    }

    public void Reserve(string readerName)
    {
        Console.WriteLine($"Журнал «{Title}» зарезервирован для {readerName}");
    }
}


class Reader
{
    public string Name { get; }

    private LibraryItem[] _borrowedItems;
    private int _count;

    public Reader(string name)
    {
        Name = name;
        _borrowedItems = new LibraryItem[5];
        _count = 0;
    }

    

    public void BorrowItem(LibraryItem item)
    {
        // 1. Проверка: умеет ли предмет браться домой?
        if (item is not IBorrowable borrowable)
        {
            Console.WriteLine($"{Name} не может взять «{item.Title}» — домой не выдаётся");
            return;
        }

        // 2. Проверка: есть ли место?
        if(_count >= _borrowedItems.Length)
        {
            Console.WriteLine($"{Name} не может взять больше {_borrowedItems.Length} предметов");
            return;
        }

        // 4. Если выдача успешна — добавляем в массив
        if (borrowable.Borrow(Name))
        {
            _borrowedItems[_count] = item;
            _count++;
        }
    }

    public void PrintBorrowed()
    {
        Console.WriteLine($"=== Что взял {Name} ===");
        if (_count == 0)
        {
            Console.WriteLine("(ничего)");
            return;
        }

        for (int i = 0; i < _count; i++)   // ← до _count, не до Length!
        {
            _borrowedItems[i].PrintInfo();
            Console.WriteLine();
        }
    }
}



interface IBorrowable
{
    bool Borrow(string readerName);
    void Return();
    bool IsBorrowed { get; }
}

interface IReservable
{
    void Reserve(string readerName);
}
