namespace RailpenTest.Models;

public class MemberFundAssignment
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int FundId { get; set; }
    public Fund Fund { get; set; } = null!;
    public decimal Units { get; set; }
}
