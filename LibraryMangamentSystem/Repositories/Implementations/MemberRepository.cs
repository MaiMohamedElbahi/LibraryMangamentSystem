using LibraryMangamentSystem.Data;
using LibraryMangamentSystem.Models;
using LibraryMangamentSystem.Repositories.Interfaces;

namespace LibraryMangamentSystem.Repositories.Implementations
{
    public class MemberRepository : IMemberRepository
    {
        private readonly AppDbContext _context;
        public MemberRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Member> GetAllMembers()
        {
            var Members = _context.Members.ToList();
            return Members;
        }
        public Member GetMemberById(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null)
            {
                throw new Exception("Book not found");
            }
            return member;
        }
        public void AddMember(Member book)
        {
            _context.Members.Add(book);
            _context.SaveChanges();
        }
        public void UpdateMember(Member member)
        {
            var existingMember = _context.Members.Find(member.MemberId);
            if (existingMember == null)
            {
                throw new Exception("Book not found");
            }
            existingMember.Name = member.Name;
            existingMember.Email = member.Email;
            _context.SaveChanges();
        }
        public void DeleteMember(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null)
            {
                throw new Exception("Member not found");
            }
            _context.Members.Remove(member);
            _context.SaveChanges();
        }
    }
}
