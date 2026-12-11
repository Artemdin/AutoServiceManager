using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AutoServiceManager.Pages.Orders;

public class CreateModel : PageModel
{
    private static readonly string[] AllowedStatuses = ["новий", "в роботі", "виконано", "скасовано"];
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Order Order { get; set; } = new() { Status = "новий" };

    [BindProperty]
    public List<int> SelectedServiceIds { get; set; } = new();

    public SelectList CarOptions { get; set; } = default!;
    public SelectList MechanicOptions { get; set; } = default!;
    public List<ServiceItem> ServiceOptions { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadDropdownsAsync();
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

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }

        Order.CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);

        var distinctServiceIds = SelectedServiceIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (distinctServiceIds.Count > 0)
        {
            var selectedServices = await _context.Services
                .Where(s => distinctServiceIds.Contains(s.Id))
                .ToListAsync();

            foreach (var service in selectedServices)
            {
                Order.OrderServices.Add(new OrderService
                {
                    ServiceId = service.Id,
                    Quantity = 1,
                    ActualPrice = service.Price
                });
            }
        }

        try
        {
            _context.Orders.Add(Order);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Замовлення #{Order.Id} успішно створено.";
            return RedirectToPage("/Index");
        }
        catch (DbUpdateException ex)
        {
            var msg = ex.InnerException is PostgresException pg ? pg.MessageText : "Помилка збереження замовлення в базі даних.";
            ModelState.AddModelError(string.Empty, msg);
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