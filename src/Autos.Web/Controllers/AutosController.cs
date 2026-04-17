using Autos.Web.Models;
using Autos.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Autos.Web.Controllers;

public class AutosController : Controller
{
    private readonly AutosApiClient _autosApiClient;
    private readonly ILogger<AutosController> _logger;

    public AutosController(AutosApiClient autosApiClient, ILogger<AutosController> logger)
    {
        _autosApiClient = autosApiClient;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var autos = await _autosApiClient.GetAutosAsync(cancellationToken);
            return View(autos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar autos.");
            TempData["ErrorMessage"] = "No se pudo obtener la lista de autos desde la API.";
            return View(Array.Empty<AutoViewModel>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var auto = await _autosApiClient.GetAutoAsync(id, cancellationToken);

        if (auto is null)
        {
            TempData["ErrorMessage"] = "El auto solicitado no existe.";
            return RedirectToAction(nameof(Index));
        }

        return View(auto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AutoViewModel { Anio = DateTime.UtcNow.Year, CantidadAsientos = 5, NumeroPuertas = 4 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AutoViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _autosApiClient.CreateAutoAsync(model, cancellationToken);

        if (!result.success)
        {
            ModelState.AddModelError(string.Empty, result.errorMessage ?? "No se pudo crear el auto.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Auto creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var auto = await _autosApiClient.GetAutoAsync(id, cancellationToken);

        if (auto is null)
        {
            TempData["ErrorMessage"] = "El auto solicitado no existe.";
            return RedirectToAction(nameof(Index));
        }

        return View(auto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AutoViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _autosApiClient.UpdateAutoAsync(id, model, cancellationToken);

        if (!result.success)
        {
            ModelState.AddModelError(string.Empty, result.errorMessage ?? "No se pudo actualizar el auto.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Auto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var auto = await _autosApiClient.GetAutoAsync(id, cancellationToken);

        if (auto is null)
        {
            TempData["ErrorMessage"] = "El auto solicitado no existe.";
            return RedirectToAction(nameof(Index));
        }

        return View(auto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await _autosApiClient.DeleteAutoAsync(id, cancellationToken);

        if (!result.success)
        {
            TempData["ErrorMessage"] = result.errorMessage ?? "No se pudo eliminar el auto.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["SuccessMessage"] = "Auto eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
