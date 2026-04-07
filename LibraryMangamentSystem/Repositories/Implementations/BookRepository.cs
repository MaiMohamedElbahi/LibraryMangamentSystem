using LibraryMangamentSystem.Data;
using LibraryMangamentSystem.Models;
using LibraryMangamentSystem.Repositories.Interfaces;

namespace LibraryMangamentSystem.Repositories.Implementations
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;
        public BookRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Book> GetAllBooks()
        {
            return _context.Books.ToList();
        }
        public Book GetBookById(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
            {
                throw new Exception("Book not found");
            }
            return book;
        }
        public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }
        public void UpdateBook(Book book)
        {
            var existingBook = _context.Books.Find(book.BookId);
            if (existingBook == null)
            {
                throw new Exception("Book not found");
            }
            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            _context.SaveChanges();
        }
        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
            {
                throw new Exception("Book not found");
            }
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
    }
}
