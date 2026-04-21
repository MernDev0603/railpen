namespace RailpenTest.ViewModels;

public class MemberListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PensionRef { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public int TargetRetirementAge { get; set; }
    public string RetirementDate { get; set; } = string.Empty;
}
