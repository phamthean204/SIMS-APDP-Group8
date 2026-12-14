using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.Core.Interfaces;
using SIMS.Core.Models;

namespace SIMS.Web.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService) => _studentService = studentService;

    [Authorize(Roles = "Admin,Faculty")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? search = null)
    {
        var sw = Stopwatch.StartNew();
        var pagedStudents = await _studentService.GetStudentsAsync(page, pageSize, search);
        sw.Stop();

        ViewBag.SearchTerm = search;
        ViewBag.QueryLatencyMs = sw.ElapsedMilliseconds;
        ViewBag.MemoryMb = Math.Round(GC.GetTotalMemory(false) / (1024.0 * 1024.0), 1);
        return View(pagedStudents);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Register() => View(new StudentEntity());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register(StudentEntity model)
    {
        var result = await _studentService.RegisterStudentAsync(model);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }
        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
