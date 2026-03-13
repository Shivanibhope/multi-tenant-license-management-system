using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class DashboardController : Controller
{
    [Authorize(Roles = "Admin")]
    public IActionResult AdminDashboard()
    {
        return View();
    }

    [Authorize(Roles = "AgencyUser")]
    public IActionResult AgencyDashboard()
    {
        return View();
    }

    public IActionResult Index()
    {
        if (User.IsInRole("Admin"))
            return RedirectToAction("AdminDashboard");

        if (User.IsInRole("AgencyUser"))
            return RedirectToAction("AgencyDashboard");

        return Content("No Role Assigned");
    }
}