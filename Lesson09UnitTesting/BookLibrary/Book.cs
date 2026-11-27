namespace BookLibrary;
public class Book
{
    private int _pages;
    public string Title { get; }
    public int pages
    {
        get => _pages;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value),"pages must be > 0 ");
            _pages = value;
        }
    }
    public Book(string title, int pages )
    {
        Title = title;
        _pages = pages;
    }
}
