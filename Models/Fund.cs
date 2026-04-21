namespace RailpenTest.Models;

public class Fund
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = string.Empty;
    public decimal PricePerUnit { get; set; }

    public ICollection<MemberFundAssignment> MemberAssignments { get; set; } = new List<MemberFundAssignment>();
}
