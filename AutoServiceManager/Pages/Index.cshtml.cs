using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceManager.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly AppDbContext _context;

        public IndexModel(ILogger<IndexModel> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public List<Order> Orders { get; set; } = new();
        public SelectList MechanicOptions { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? StatusFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? MechanicFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SortBy { get; set; } = "created";

        [BindProperty(SupportsGet = true)]
        public string SortDir { get; set; } = "desc";

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; } = 6;
        public int TotalCount { get; set; }
        public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

        public string NextSortDir(string column) =>
            SortBy == column && SortDir == "asc" ? "desc" : "asc";

        public async Task OnGetAsync()
        {
            var mechanics = await _context.Mechanics
                .OrderBy(m => m.FullName)
                .ToListAsync();
            MechanicOptions = new SelectList(mechanics, "Id", "FullName", MechanicFilter);

            var query = _context.Orders
                .Include(o => o.Car)
                    .ThenInclude(c => c!.Client)
                .Include(o => o.Mechanic)
                .Include(o => o.OrderServices)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                var term = SearchString.Trim().ToLower();
                bool isNumeric = int.TryParse(term, out int orderId);

                query = query.Where(o =>
                    (isNumeric && o.Id == orderId) ||
                    (o.Car != null && (
                        o.Car.PlateNumber.ToLower().Contains(term) ||
                        o.Car.Brand.ToLower().Contains(term) ||
                        o.Car.Model.ToLower().Contains(term) ||
                        (o.Car.Client != null && o.Car.Client.FullName.ToLower().Contains(term))
                    )));
            }

            if (!string.IsNullOrWhiteSpace(StatusFilter))
            {
                query = query.Where(o => o.Status == StatusFilter);
            }

            if (MechanicFilter is > 0)
            {
                query = query.Where(o => o.MechanicId == MechanicFilter.Value);
            }

            bool asc = SortDir.Equals("asc", StringComparison.OrdinalIgnoreCase);
            query = SortBy switch
            {
                "id" => asc ? query.OrderBy(o => o.Id) : query.OrderByDescending(o => o.Id),
                "car" => asc ? query.OrderBy(o => o.Car!.PlateNumber) : query.OrderByDescending(o => o.Car!.PlateNumber),
                "mileage" => asc ? query.OrderBy(o => o.Mileage) : query.OrderByDescending(o => o.Mileage),
                "status" => asc ? query.OrderBy(o => o.Status) : query.OrderByDescending(o => o.Status),
                _ => asc ? query.OrderBy(o => o.CreatedAt).ThenBy(o => o.Id) : query.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            };

            TotalCount = await query.CountAsync();
            if (PageNumber < 1) PageNumber = 1;
            if (PageNumber > TotalPages) PageNumber = TotalPages;

            Orders = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}