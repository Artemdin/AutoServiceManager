using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AutoServiceManager.Pages.Orders;

public class EditModel : PageModel
{
    private static readonly string[] AllowedStatuses = ["новий", "в роботі", "виконано", "скасовано"];
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Order Order { get; set; } = default!;

    [BindProperty]
    public List<int> SelectedServiceIds { get; set; } = new();

    public SelectList CarOptions { get; set; } = default!;
    public SelectList MechanicOptions { get; set; } = default!;
    public List<ServiceItem> ServiceOptions { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .Include(o => o.OrderServices)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        Order = order;
        SelectedServiceIds = order.OrderServices.Select(os => os.ServiceId).ToList();
        await LoadDropdownsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Order.CarId <= 0)
        {
            ModelState.AddModelError($"{nameof(Order)}.{nameof(Order.CarId)}", "Оберіть авто.");
        }

        if (string.IsNullOrWhiteSpace(Order.Status) || !AllowedStatuses.Contains(Order.Status))
        {
            ModelState.AddModelError($"{nameof(Order)}.{nameof(Order.Status)}", "Оберіть коректний статус.");
        }

        if (Order.Mileage < 0)
        {
            ModelState.AddModelError($"{nameof(Order)}.{nameof(Order.Mileage)}", "Пробіг не може бути від'ємним.");
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }

        var existingOrder = await _context.Orders
            .Include(o => o.OrderServices)
            .FirstOrDefaultAsync(o => o.Id == Order.Id);
        if (existingOrder is null)
        {
            return NotFound();
        }

        existingOrder.CarId = Order.CarId;
        existingOrder.MechanicId = Order.MechanicId;
        existingOrder.Mileage = Order.Mileage;
        existingOrder.Status = Order.Status;

        var selectedSet = SelectedServiceIds.Where(id => id > 0).ToHashSet();
        var toRemove = existingOrder.OrderServices.Where(os => !selectedSet.Contains(os.ServiceId)).ToList();
        foreach (var item in toRemove)
        {
            _context.OrderServices.Remove(item);
        }

        var existingServiceIds = existingOrder.OrderServices.Select(os => os.ServiceId).ToHashSet();
        var toAddIds = selectedSet.Where(id => !existingServiceIds.Contains(id)).ToList();
        if (toAddIds.Count > 0)
        {
            var servicesToAdd = await _context.Services.Where(s => toAddIds.Contains(s.Id)).ToListAsync();
            foreach (var service in servicesToAdd)
            {
                existingOrder.OrderServices.Add(new OrderService
                {
                    OrderId = existingOrder.Id,
                    ServiceId = service.Id,
                    Quantity = 1,
                    ActualPrice = service.Price
                });
            }
        }

        try
        {
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Замовлення #{existingOrder.Id} оновлено.";
            return RedirectToPage("/Index");
        }
        catch (DbUpdateException ex)
        {
            var msg = ex.InnerException is PostgresException pg ? pg.MessageText : "Не вдалося зберегти зміни.";
            ModelState.AddModelError(string.Empty, msg);
            Order.CreatedAt = existingOrder.CreatedAt;
            await LoadDropdownsAsync();
            return Page();
        }
    }

    private async Task LoadDropdownsAsync()
    {
        var cars = await _context.Cars
            .Include(c => c.Client)
            .OrderBy(c => c.PlateNumber)
            .Select(c => new
            {
                c.Id,
                Display = $"{c.PlateNumber} — {c.Brand} {c.Model}" + (c.Client != null ? $" ({c.Client.FullName})" : "")
            })
            .ToListAsync();

        var mechanics = await _context.Mechanics
            .OrderBy(m => m.FullName)
            .ToListAsync();

        ServiceOptions = await _context.Services
            .OrderBy(s => s.Name)
            .ToListAsync();

        CarOptions = new SelectList(cars, "Id", "Display", Order?.CarId);
        MechanicOptions = new SelectList(mechanics, "Id", "FullName", Order?.MechanicId);
    }
}