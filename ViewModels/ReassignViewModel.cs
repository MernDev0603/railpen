using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RailpenTest.ViewModels;

public class ReassignViewModel
{
    public int AssignmentId { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string SourceFundName { get; set; } = string.Empty;
    public decimal AvailableUnits { get; set; }

    [Required(ErrorMessage = "Please enter the number of units to reassign.")]
    [Range(0.0001, double.MaxValue, ErrorMessage = "Units must be greater than zero.")]
    [Display(Name = "Units to Reassign")]
    public decimal? UnitsToReassign { get; set; }

    [Required(ErrorMessage = "Please select a target fund.")]
    [Display(Name = "Target Fund")]
    public int? TargetFundId { get; set; }

    public List<SelectListItem> AvailableFunds { get; set; } = [];
}
