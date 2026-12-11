using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceManager.Pages.Orders;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public Order Order { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .Include(o => o.Car) // формування запит до автомобіля
                .ThenInclude(c => c!.Client) // продовження ланцюга
            .Include(o => o.Mechanic)
            .Include(o => o.OrderServices)
                .ThenInclude(os => os.Service)
            .FirstOrDefaultAsync(o => o.Id == id); // замикання запита

        if (order is null)
        {
            return NotFound();
        }

        Order = order;
        return Page();
    }
}