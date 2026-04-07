using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LibraryMangamentSystem.Models
{
//    Attributes:
//- BorrowId: Unique identifier
//- BorrowDate: Date of borrowing
//- ReturnDate: Date of return
//- Status: Borrowed / Returned
//- BookId: Refers to the book
//- MemberId: Refers to the member


    public class Borrow
    {
        public int BorrowId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        // Navigation properties
        public Book Book { get; set; }
        public Member Member { get; set; }
    }
}
