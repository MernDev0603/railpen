namespace RailpenTest.Models;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PensionRef { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int TargetRetirementAge { get; set; }

    public DateTime RetirementDate =>
        DateOfBirth.ToDateTime(TimeOnly.MinValue).AddYears(TargetRetirementAge);

    public ICollection<MemberFundAssignment> FundAssignments { get; set; } = new List<MemberFundAssignment>();
}
