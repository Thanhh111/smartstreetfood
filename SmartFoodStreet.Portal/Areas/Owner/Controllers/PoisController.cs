using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartFoodStreet.Portal.Models;
using SmartFoodStreet.Portal.Services;

namespace SmartFoodStreet.Portal.Areas.Owner.Controllers;

[Area("Owner")]
[Authorize(Roles = "Owner")]
public class PoisController : Controller
{
    private readonly PoiApiClient _poiApiClient;

    public PoisController(PoiApiClient poiApiClient)
    {
        _poiApiClient = poiApiClient;
    }

    private string CurrentOwnerId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public async Task<IActionResult> Index()
    {
        var allPois = await _poiApiClient.GetAllAsync();

        var myPois = allPois
            .Where(p => p.OwnerUserId == CurrentOwnerId)
            .ToList();

        return View(myPois);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new PoiDto
        {
            RadiusMeters = 30,
            IsActive = true
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PoiDto poi)
    {
        if (!ModelState.IsValid)
            return View(poi);

        poi.OwnerUserId = CurrentOwnerId;
        poi.IsActive = false;

        var success = await _poiApiClient.CreateAsync(poi);

        if (!success)
        {
            ModelState.AddModelError("", "Không thể thêm quán. Vui lòng kiểm tra API.");
            return View(poi);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var poi = await _poiApiClient.GetByIdAsync(id);

        if (poi == null)
            return NotFound();

        if (poi.OwnerUserId != CurrentOwnerId)
            return Forbid();

        return View(poi);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PoiDto poi)
    {
        if (id != poi.Id)
            return BadRequest();

        var existing = await _poiApiClient.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        if (existing.OwnerUserId != CurrentOwnerId)
            return Forbid();

        if (!ModelState.IsValid)
            return View(poi);

        poi.OwnerUserId = CurrentOwnerId;

        var success = await _poiApiClient.UpdateAsync(poi);

        if (!success)
        {
            ModelState.AddModelError("", "Không thể cập nhật quán. Vui lòng kiểm tra API.");
            return View(poi);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var poi = await _poiApiClient.GetByIdAsync(id);

        if (poi == null)
            return NotFound();

        if (poi.OwnerUserId != CurrentOwnerId)
            return Forbid();

        return View(poi);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var poi = await _poiApiClient.GetByIdAsync(id);

        if (poi == null)
            return NotFound();

        if (poi.OwnerUserId != CurrentOwnerId)
            return Forbid();

        var success = await _poiApiClient.DeleteAsync(id);

        if (!success)
        {
            TempData["Error"] = "Không thể xóa quán. Vui lòng kiểm tra API.";
        }

        return RedirectToAction(nameof(Index));
    }
}