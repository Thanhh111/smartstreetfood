using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartFoodStreet.Portal.Areas.Owner.Controllers;

[Area("Owner")]
[Authorize(Roles = "Owner")]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}