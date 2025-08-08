public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string ISBN { get; set; }

    public int AuthorId { get; set; } 
    public Author Author { get; set; }

    public bool IsBorrowed { get; set; } = false;
    public int? BorrowedByUserId { get; set; }
    public string BorrowedByName { get; set; } 
}
