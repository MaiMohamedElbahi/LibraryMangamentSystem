using LibraryMangamentSystem.Models;

namespace LibraryMangamentSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        List<Member> GetAllMembers();
        Member GetMemberById(int id);
        void AddMember(Member member);
        void UpdateMember(Member member);
        void DeleteMember(int id);
    }
}
