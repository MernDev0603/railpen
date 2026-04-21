using Microsoft.AspNetCore.Mvc;
using RailpenTest.Services;

namespace RailpenTest.Controllers;

public class MembersController(IMemberService memberService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var members = await memberService.GetAllMembersAsync();
        return View(members);
    }

    public async Task<IActionResult> Details(int id)
    {
        var member = await memberService.GetMemberByIdAsync(id);
        if (member is null) return NotFound();
        return View(member);
    }
}
