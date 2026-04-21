using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RailpenTest.Data;
using RailpenTest.Models;
using RailpenTest.ViewModels;

namespace RailpenTest.Services;

public class FundService(AppDbContext context) : IFundService
{
    public async Task<List<FundSelectViewModel>> GetAllFundsAsync()
    {
        return await context.Funds
            .OrderBy(f => f.Name)
            .Select(f => new FundSelectViewModel(f.Id, f.Name, f.RiskLevel, f.PricePerUnit))
            .ToListAsync();
    }

    public async Task<ReassignViewModel?> GetReassignViewModelAsync(int assignmentId)
    {
        var assignment = await context.MemberFundAssignments
            .Include(a => a.Member)
            .Include(a => a.Fund)
            .FirstOrDefaultAsync(a => a.Id == assignmentId);

        if (assignment is null) return null;

        var otherFunds = await context.Funds
            .Where(f => f.Id != assignment.FundId)
            .OrderBy(f => f.Name)
            .ToListAsync();

        return new ReassignViewModel
        {
            AssignmentId = assignment.Id,
            MemberId = assignment.MemberId,
            MemberName = assignment.Member.Name,
            SourceFundName = assignment.Fund.Name,
            AvailableUnits = assignment.Units,
            AvailableFunds = otherFunds.Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),
                Text = $"{f.Name} ({f.RiskLevel} risk) — £{f.PricePerUnit:F4}/unit"
            }).ToList()
        };
    }

    public async Task<ReassignResult> ReassignUnitsAsync(int assignmentId, int targetFundId, decimal units)
    {
        var sourceAssignment = await context.MemberFundAssignments
            .Include(a => a.Fund)
            .FirstOrDefaultAsync(a => a.Id == assignmentId);

        if (sourceAssignment is null)
            return new ReassignResult(false, "Source fund assignment not found.");

        if (sourceAssignment.FundId == targetFundId)
            return new ReassignResult(false, "Cannot reassign units to the same fund.");

        if (units <= 0)
            return new ReassignResult(false, "Units must be greater than zero.");

        if (units > sourceAssignment.Units)
            return new ReassignResult(false, $"Cannot reassign {units:F4} units — only {sourceAssignment.Units:F4} units are available.");

        var targetFund = await context.Funds.FindAsync(targetFundId);
        if (targetFund is null)
            return new ReassignResult(false, "Target fund not found.");

        decimal saleValue = units * sourceAssignment.Fund.PricePerUnit;
        decimal unitsBought = Math.Round(saleValue / targetFund.PricePerUnit, 4);

        sourceAssignment.Units -= units;
        if (sourceAssignment.Units == 0)
            context.MemberFundAssignments.Remove(sourceAssignment);

        var targetAssignment = await context.MemberFundAssignments
            .FirstOrDefaultAsync(a => a.MemberId == sourceAssignment.MemberId && a.FundId == targetFundId);

        if (targetAssignment is null)
        {
            context.MemberFundAssignments.Add(new MemberFundAssignment
            {
                MemberId = sourceAssignment.MemberId,
                FundId = targetFundId,
                Units = unitsBought
            });
        }
        else
        {
            targetAssignment.Units += unitsBought;
        }

        await context.SaveChangesAsync();
        return new ReassignResult(true);
    }
}
