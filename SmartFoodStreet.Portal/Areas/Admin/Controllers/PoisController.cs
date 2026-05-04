using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartFoodStreet.Portal.Models;
using SmartFoodStreet.Portal.Services;

namespace SmartFoodStreet.Portal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PoisController : Controller
{
    private readonly PoiApiClient _poiApiClient;

    public PoisController(PoiApiClient poiApiClient)
    {
        _poiApiClient = poiApiClient;
    }

    public async Task<IActionResult> Index()
    {
        var pois = await _poiApiClient.GetAllAsync();
        return View(pois);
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

        return View(poi);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PoiDto poi)
    {
        if (id != poi.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(poi);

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

        return View(poi);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var success = await _poiApiClient.DeleteAsync(id);

        if (!success)
        {
            TempData["Error"] = "Không thể xóa quán. Vui lòng kiểm tra API.";
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Approve(int id)
    {
        var poi = await _poiApiClient.GetByIdAsync(id);

        if (poi == null)
            return NotFound();

        poi.IsActive = true;

        var success = await _poiApiClient.UpdateAsync(poi);

        if (!success)
        {
            TempData["Error"] = "Không thể duyệt quán. Vui lòng kiểm tra API.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Deactivate(int id)
    {
        var poi = await _poiApiClient.GetByIdAsync(id);

        if (poi == null)
            return NotFound();

        poi.IsActive = false;

        var success = await _poiApiClient.UpdateAsync(poi);

        if (!success)
        {
            TempData["Error"] = "Không thể tắt quán. Vui lòng kiểm tra API.";
        }

        return RedirectToAction(nameof(Index));
    }
}