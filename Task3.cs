/// <summary>
/// Представляет книгу.
/// </summary>
public class Book
{
    private string _title;
    private string _author;
    private int _year;

    /// <summary>
    /// Название книги.
    /// </summary>
    public string Title
    {
        get
        {
            return _title;
        }
        set
        {
            _title = value;
        }
    }

    /// <summary>
    /// Автор книги.
    /// </summary>
    public string Author
    {
        get
        {
            return _author;
        }
        set
        {
            _author = value;
        }
    }

    /// <summary>
    /// Год издания книги.
    /// </summary>
    public int Year
    {
        get
        {
            return _year;
        }
        set
        {
            _year = value;
        }
    }

    /// <summary>
    /// Создает книгу с заданными данными.
    /// </summary>
    public Book(string title, string author, int year)
    {
        _title = title;
        _author = author;
        _year = year;
    }
}