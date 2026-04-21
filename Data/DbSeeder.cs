using RailpenTest.Models;

namespace RailpenTest.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Members.Any()) return;

        var members = new List<Member>
        {
            new() { Id = 1, Name = "Brian McCall",  PensionRef = "P00000970", DateOfBirth = new DateOnly(1965, 8, 1),  Gender = "M", TargetRetirementAge = 60 },
            new() { Id = 2, Name = "Sarah Kramer",  PensionRef = "P00001360", DateOfBirth = new DateOnly(1984, 4, 3),  Gender = "F", TargetRetirementAge = 60 },
            new() { Id = 3, Name = "Lianne Barrow", PensionRef = "P00046570", DateOfBirth = new DateOnly(1975, 9, 26), Gender = "F", TargetRetirementAge = 62 },
            new() { Id = 4, Name = "Kara McCall",   PensionRef = "P00047820", DateOfBirth = new DateOnly(1992, 5, 6),  Gender = "F", TargetRetirementAge = 65 },
        };

        var funds = new List<Fund>
        {
            new() { Id = 1, Name = "Default Fund",        RiskLevel = "Low",    PricePerUnit = 1.25m },
            new() { Id = 2, Name = "Long Term Growth",    RiskLevel = "Low",    PricePerUnit = 1.26m },
            new() { Id = 3, Name = "High Rollers Fund",   RiskLevel = "High",   PricePerUnit = 1.45m },
            new() { Id = 4, Name = "Property Fund",       RiskLevel = "Medium", PricePerUnit = 1.35m },
        };

        var assignments = new List<MemberFundAssignment>
        {
            new() { Id = 1, MemberId = 1, FundId = 4, Units = 102564m },
            new() { Id = 2, MemberId = 2, FundId = 2, Units = 52477m  },
            new() { Id = 3, MemberId = 3, FundId = 1, Units = 25654m  },
            new() { Id = 4, MemberId = 3, FundId = 3, Units = 10000m  },
            new() { Id = 5, MemberId = 4, FundId = 1, Units = 5486m   },
        };

        context.Members.AddRange(members);
        context.Funds.AddRange(funds);
        context.MemberFundAssignments.AddRange(assignments);
        context.SaveChanges();
    }
}
