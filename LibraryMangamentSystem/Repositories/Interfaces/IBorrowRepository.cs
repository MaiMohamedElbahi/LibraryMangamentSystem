using LibraryMangamentSystem.Models;

namespace LibraryMangamentSystem.Repositories.Interfaces
{
    public interface IBorrowRepository
    {
        List<Borrow> GetAllBorrows();
        Borrow GetBorrowById(int id);
        void AddBorrow(Borrow borrow);
        void UpdateBorrow(Borrow borrow);
        void DeleteBorrow(int id);
        List<Borrow> FilterBorrows(string? Status);
    }
}
