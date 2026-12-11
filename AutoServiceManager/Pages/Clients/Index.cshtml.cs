using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AutoServiceManager.Pages.Clients;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Client> Clients { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; } = 8;
    public int TotalCount { get; set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    [BindProperty]
    public Client NewClient { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadClientsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        NewClient.FullName = (NewClient.FullName ?? string.Empty).Trim();
        NewClient.Phone = (NewClient.Phone ?? string.Empty).Trim();
        NewClient.Email = string.IsNullOrWhiteSpace(NewClient.Email) ? null : NewClient.Email.Trim();

        if (!string.IsNullOrWhiteSpace(NewClient.Phone) &&
            await _context.Clients.AnyAsync(c => c.Phone == NewClient.Phone))
        {
            ModelState.AddModelError($"{nameof(NewClient)}.{nameof(NewClient.Phone)}", "Клієнт із таким номером телефону вже існує.");
        }

        if (!ModelState.IsValid)
        {
            await LoadClientsAsync();
            return Page();
        }

        try
        {
            _context.Clients.Add(NewClient);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Клієнта «{NewClient.FullName}» додано.";
            return RedirectToPage();
        }
        catch (DbUpdateException ex)
        {
            var msg = ex.InnerException is PostgresException pg ? pg.MessageText : "Не вдалося додати клієнта.";
            ModelState.AddModelError(string.Empty, msg);
            await LoadClientsAsync();
            return Page();
        }
    }

    private async Task LoadClientsAsync()
    {
        var query = _context.Clients
            .Include(c => c.Cars)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            var term = SearchString.Trim().ToLower();
            query = query.Where(c =>
                c.FullName.ToLower().Contains(term) ||
                c.Phone.ToLower().Contains(term) ||
                (c.Email != null && c.Email.ToLower().Contains(term)));
        }

        query = query.OrderBy(c => c.FullName);

        TotalCount = await query.CountAsync();
        if (PageNumber < 1) PageNumber = 1;
        if (PageNumber > TotalPages) PageNumber = TotalPages;

        Clients = await query
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }
}
