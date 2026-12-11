using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace AutoServiceManager.Pages.Orders;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Order Order { get; set; } = default!;

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .Include(o => o.Car)
            .Include(o => o.Mechanic)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        Order = order;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var order = await _context.Orders
            .Include(o => o.Car)
            .Include(o => o.Mechanic)
            .FirstOrDefaultAsync(o => o.Id == Order.Id);

        if (order is null)
        {
            return RedirectToPage("/Index");
        }

        try
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Index");
        }
        catch (DbUpdateException ex)
        {
            Order = order;
            ErrorMessage = ex.InnerException is PostgresException pg
                ? pg.MessageText
                : "Не вдалося видалити замовлення, оскільки воно пов'язане з іншими записами в базі даних.";
            return Page();
        }
    }
}