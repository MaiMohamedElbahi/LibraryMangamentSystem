using LibraryMangamentSystem.Data;
using LibraryMangamentSystem.Models;
using LibraryMangamentSystem.Repositories.Interfaces;

namespace LibraryMangamentSystem.Repositories.Implementations
{
    public class BorrowRepository : IBorrowRepository
    {
        private readonly AppDbContext _context;
        public BorrowRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Borrow> GetAllBorrows()
        {
            return _context.Borrows.ToList();
        }
        public Borrow GetBorrowById(int id)
        {
            var borrow = _context.Borrows.Find(id);
            if (borrow == null)
            {
                throw new Exception("Borrow not found");
            }
            return borrow;
        }
        public void AddBorrow(Borrow borrow)
        {
            _context.Borrows.Add(borrow);
            _context.Books.Find(borrow.BookId).AvailableCopies -= 1;
            _context.SaveChanges();
        }
        public void UpdateBorrow(Borrow borrow)
        {
            var existingBorrow = _context.Borrows.Find(borrow.BorrowId);
            if (existingBorrow == null)
            {
                throw new Exception("Borrow not found");
            }
            existingBorrow.BorrowDate = borrow.BorrowDate;
            existingBorrow.ReturnDate = borrow.ReturnDate;
            existingBorrow.Status = borrow.Status;
            _context.SaveChanges();
        }
        public void DeleteBorrow(int id)
        {
            var borrow = _context.Borrows.Find(id);
            if (borrow == null)
            {
                throw new Exception("Borrow not found");
            }
            _context.Borrows.Remove(borrow);
            _context.SaveChanges();
        }
        public List<Borrow> FilterBorrows(string? Status)
        {

            var borrows = _context.Borrows.ToList();
            if (!string.IsNullOrEmpty(Status))
            {
             borrows = _context.Borrows.Where(b => b.Status == Status).ToList();
            }
            return borrows;
        }
    }
}
