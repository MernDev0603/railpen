using Microsoft.AspNetCore.Mvc;
using RailpenTest.Services;
using RailpenTest.ViewModels;

namespace RailpenTest.Controllers;

public class FundsController(IFundService fundService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Reassign(int assignmentId)
    {
        var model = await fundService.GetReassignViewModelAsync(assignmentId);
        if (model is null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reassign(ReassignViewModel model)
    {
        if (model.UnitsToReassign.HasValue && model.UnitsToReassign.Value > model.AvailableUnits)
        {
            ModelState.AddModelError(nameof(model.UnitsToReassign),
                $"Cannot exceed available units ({model.AvailableUnits:F4}).");
        }

        if (!ModelState.IsValid)
        {
            var refreshed = await fundService.GetReassignViewModelAsync(model.AssignmentId);
            if (refreshed is null) return NotFound();
            model.AvailableFunds = refreshed.AvailableFunds;
            model.AvailableUnits = refreshed.AvailableUnits;
            model.SourceFundName = refreshed.SourceFundName;
            model.MemberName = refreshed.MemberName;
            return View(model);
        }

        var result = await fundService.ReassignUnitsAsync(
            model.AssignmentId,
            model.TargetFundId!.Value,
            model.UnitsToReassign!.Value);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Reassignment failed.");
            var refreshed = await fundService.GetReassignViewModelAsync(model.AssignmentId);
            if (refreshed is null) return NotFound();
            model.AvailableFunds = refreshed.AvailableFunds;
            model.AvailableUnits = refreshed.AvailableUnits;
            model.SourceFundName = refreshed.SourceFundName;
            model.MemberName = refreshed.MemberName;
            return View(model);
        }

        TempData["SuccessMessage"] = "Units successfully reassigned.";
        return RedirectToAction("Details", "Members", new { id = model.MemberId });
    }
}
