using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AutoServiceManager.Pages.Services;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<ServiceItem> Services { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty]
    public ServiceItem NewService { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadServicesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        NewService.Name = (NewService.Name ?? string.Empty).Trim();

        if (!ModelState.IsValid)
        {
            await LoadServicesAsync();
            return Page();
        }

        try
        {
            _context.Services.Add(NewService);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Послугу «{NewService.Name}» додано до прайсу.";
            return RedirectToPage();
        }
        catch (DbUpdateException ex)
        {
            var msg = ex.InnerException is PostgresException pg ? pg.MessageText : "Не вдалося додати послугу.";
            ModelState.AddModelError(string.Empty, msg);
            await LoadServicesAsync();
            return Page();
        }
    }

    private async Task LoadServicesAsync()
    {
        var query = _context.Services.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            var term = SearchString.Trim().ToLower();
            query = query.Where(s => s.Name.ToLower().Contains(term));
        }

        Services = await query.OrderBy(s => s.Name).ToListAsync();
    }
}
