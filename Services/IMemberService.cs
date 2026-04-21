using RailpenTest.ViewModels;

namespace RailpenTest.Services;

public interface IMemberService
{
    Task<List<MemberListViewModel>> GetAllMembersAsync();
    Task<MemberDetailViewModel?> GetMemberByIdAsync(int id);
}
