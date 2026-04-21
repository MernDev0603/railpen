using Microsoft.EntityFrameworkCore;
using RailpenTest.Data;
using RailpenTest.ViewModels;

namespace RailpenTest.Services;

public class MemberService(AppDbContext context) : IMemberService
{
    public async Task<List<MemberListViewModel>> GetAllMembersAsync()
    {
        return await context.Members
            .OrderBy(m => m.Name)
            .Select(m => new MemberListViewModel
            {
                Id = m.Id,
                Name = m.Name,
                PensionRef = m.PensionRef,
                DateOfBirth = m.DateOfBirth.ToString("dd/MM/yyyy"),
                Gender = m.Gender,
                TargetRetirementAge = m.TargetRetirementAge,
                RetirementDate = m.DateOfBirth.ToDateTime(TimeOnly.MinValue)
                    .AddYears(m.TargetRetirementAge)
                    .ToString("dd/MM/yyyy")
            })
            .ToListAsync();
    }

    public async Task<MemberDetailViewModel?> GetMemberByIdAsync(int id)
    {
        var member = await context.Members
            .Include(m => m.FundAssignments)
                .ThenInclude(a => a.Fund)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member is null) return null;

        return new MemberDetailViewModel
        {
            Id = member.Id,
            Name = member.Name,
            PensionRef = member.PensionRef,
            DateOfBirth = member.DateOfBirth.ToString("dd/MM/yyyy"),
            Gender = member.Gender,
            TargetRetirementAge = member.TargetRetirementAge,
            RetirementDate = member.RetirementDate.ToString("dd/MM/yyyy"),
            FundAssignments = member.FundAssignments.Select(a => new FundAssignmentViewModel
            {
                AssignmentId = a.Id,
                FundName = a.Fund.Name,
                RiskLevel = a.Fund.RiskLevel,
                Units = a.Units,
                PricePerUnit = a.Fund.PricePerUnit
            }).ToList()
        };
    }
}
