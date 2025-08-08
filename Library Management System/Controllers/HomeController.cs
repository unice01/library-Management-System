using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

public class LibraryController : Controller
{

    private static List<Author> authors = new List<Author>();
    private static List<User> users = new List<User>();
    private static List<Book> books = new List<Book>();
    private static List<Library> libraries = new List<Library>();


    public IActionResult ViewAllBooks()
    {
        return View(books);
    }

    [HttpPost]
    public IActionResult AddBook(string title, string isbn, int authorId)
    {
        var author = authors.FirstOrDefault(a => a.Id == authorId);
        if (author != null)
        {
            var newBook = new Book
            {
                Id = books.Count + 1,
                Title = title,
                ISBN = isbn,
                AuthorId = author.Id,
                Author = author,
                IsBorrowed = false
            };

            books.Add(newBook);
            author.Books.Add(newBook);
        }

        return RedirectToAction("ViewAllBooks");
    }

    [HttpPost]
    public IActionResult BorrowBook(int userId, int bookId)
    {
        var user = users.FirstOrDefault(u => u.Id == userId);
        var book = books.FirstOrDefault(b => b.Id == bookId && !b.IsBorrowed);

        if (user != null && book != null)
        {
            book.IsBorrowed = true;
            book.BorrowedByUserId = user.Id;
            book.BorrowedByName = user.FullName;
            user.BorrowedBooks.Add(book);
        }

        return RedirectToAction("ViewAllBooks");
    }


    [HttpPost]
    public IActionResult ReturnBook(int userId, int bookId)
    {
        var user = users.FirstOrDefault(u => u.Id == userId);
        var book = user?.BorrowedBooks.FirstOrDefault(b => b.Id == bookId);

        if (book != null)
        {
            book.IsBorrowed = false;
            book.BorrowedByUserId = null;
            book.BorrowedByName = null;
            user.BorrowedBooks.Remove(book);
        }

        return RedirectToAction("ViewAllBooks");
    }


    public IActionResult InitializeSampleData()
    {
    
        authors.Clear();
        users.Clear();
        books.Clear();

        var author1 = new Author { Id = 1, Name = "J.K. Rowling", Biography = "Author of Harry Potter" };
        var author2 = new Author { Id = 2, Name = "George Orwell", Biography = "Author of 1984" };
        authors.AddRange(new[] { author1, author2 });


        var user1 = new User { Id = 1, Username = "unice123", FullName = "Unice Bucio", Email = "unice@example.com" };
        var user2 = new User { Id = 2, Username = "johnDoe", FullName = "John Doe", Email = "john@example.com" };
        users.AddRange(new[] { user1, user2 });

        AddBook("Harry Potter", "ISBN001", 1);
        AddBook("1984", "ISBN002", 2);

        return RedirectToAction("ViewAllBooks");
    }
}
