using Microsoft.AspNetCore.Mvc;
using PCBuilderStudio.Services;
using frontend.Models;

namespace frontend.Controllers;

public class BuildController : Controller
{
    public static PCBuild CurrentBuild { get; } = new();
    private readonly CompatibilityChecker _checker = new();

    public IActionResult Index()
    {
        var checkResult = _checker.Check(CurrentBuild);
        var model = BuildViewModel.FromBuild(CurrentBuild, checkResult);
        return View(model);
    }

    [HttpPost]
    public IActionResult Clear()
    {
        CurrentBuild.Clear();
        return RedirectToAction(nameof(Index));
    }
}
