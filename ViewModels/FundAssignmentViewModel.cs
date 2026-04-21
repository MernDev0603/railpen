namespace RailpenTest.ViewModels;

public class FundAssignmentViewModel
{
    public int AssignmentId { get; set; }
    public string FundName { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = string.Empty;
    public decimal Units { get; set; }
    public decimal PricePerUnit { get; set; }
    public decimal Value => Units * PricePerUnit;
}
