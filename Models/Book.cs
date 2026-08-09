namespace BookstoreManager.Models;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public Genre Genre { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public static Book CreateBook(string title, string author, Genre genre, double price, int stock)
    {
        Guid id = Guid.NewGuid();
        return new Book
        {
            Id = id,
            Title = title,
            Author = author,
            Genre = genre,
            Price = price,
            Stock = stock,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
    }
}
