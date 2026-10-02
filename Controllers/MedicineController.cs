using MedicalInventorySystem.Data;
using MedicalInventorySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalInventorySystem.Controllers;

public class MedicineController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int ExpiryWarningDays = 30;
    private const int LowStockLimit = 10;

    public MedicineController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? search, string? filter)
    {
        var medicines = await _context.Medicines.OrderBy(m => m.ExpiryDate).ToListAsync();
        if (!string.IsNullOrWhiteSpace(search))
        {
            medicines = medicines.Where(m =>
                m.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                m.Category.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                m.BatchNumber.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        filter = filter?.ToLowerInvariant();
        medicines = filter switch
        {
            "expired" => medicines.Where(m => m.DaysToExpiry < 0).ToList(),
            "expiring" => medicines.Where(m => m.DaysToExpiry >= 0 && m.DaysToExpiry <= ExpiryWarningDays).ToList(),
            "lowstock" => medicines.Where(m => m.Quantity > 0 && m.Quantity <= LowStockLimit).ToList(),
            "outofstock" => medicines.Where(m => m.Quantity == 0).ToList(),
            _ => medicines
        };

        ViewBag.Search = search;
        ViewBag.Filter = filter;
        return View(medicines);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var medicine = await _context.Medicines.FirstOrDefaultAsync(m => m.Id == id);
        return medicine == null ? NotFound() : View(medicine);
    }

    public IActionResult Create() => View(new Medicine
    {
        ManufacturingDate = DateTime.Today,
        ExpiryDate = DateTime.Today.AddYears(2)
    });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Medicine medicine)
    {
        if (medicine.ExpiryDate < medicine.ManufacturingDate)
            ModelState.AddModelError("ExpiryDate", "Expiry date cannot be before manufacturing date.");
        if (!ModelState.IsValid) return View(medicine);

        _context.Add(medicine);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Medicine added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var medicine = await _context.Medicines.FindAsync(id);
        return medicine == null ? NotFound() : View(medicine);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Medicine medicine)
    {
        if (id != medicine.Id) return NotFound();
        if (medicine.ExpiryDate < medicine.ManufacturingDate)
            ModelState.AddModelError("ExpiryDate", "Expiry date cannot be before manufacturing date.");
        if (!ModelState.IsValid) return View(medicine);

        try
        {
            _context.Update(medicine);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Medicine updated successfully.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MedicineExists(medicine.Id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var medicine = await _context.Medicines.FirstOrDefaultAsync(m => m.Id == id);
        return medicine == null ? NotFound() : View(medicine);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var medicine = await _context.Medicines.FindAsync(id);
        if (medicine != null)
        {
            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Medicine deleted successfully.";
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Alerts()
    {
        var medicines = await _context.Medicines.OrderBy(m => m.ExpiryDate).ToListAsync();
        var model = medicines.Where(m => m.Quantity <= LowStockLimit || m.DaysToExpiry <= ExpiryWarningDays).ToList();
        ViewBag.LowStockLimit = LowStockLimit;
        ViewBag.ExpiryWarningDays = ExpiryWarningDays;
        return View(model);
    }

    private bool MedicineExists(int id) => _context.Medicines.Any(e => e.Id == id);
}
