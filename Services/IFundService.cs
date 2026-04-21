using RailpenTest.ViewModels;

namespace RailpenTest.Services;

public interface IFundService
{
    Task<List<FundSelectViewModel>> GetAllFundsAsync();
    Task<ReassignViewModel?> GetReassignViewModelAsync(int assignmentId);
    Task<ReassignResult> ReassignUnitsAsync(int assignmentId, int targetFundId, decimal units);
}

public record FundSelectViewModel(int Id, string Name, string RiskLevel, decimal PricePerUnit);

public record ReassignResult(bool Success, string? ErrorMessage = null);
