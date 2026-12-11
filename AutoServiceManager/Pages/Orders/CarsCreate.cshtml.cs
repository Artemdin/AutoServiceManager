using System.Text.RegularExpressions;
using AutoServiceManager.Data;
using AutoServiceManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AutoServiceManager.Pages;

public class CarsCreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CarsCreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Car Car { get; set; } = new() { Year = DateTime.Now.Year };

    [BindProperty]
    public int? SelectedClientId { get; set; }

    [BindProperty]
    public string? NewClientName { get; set; }

    [BindProperty]
    public string? NewClientPhone { get; set; }

    public SelectList ClientOptions { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadClientsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Car.Brand = (Car.Brand ?? string.Empty).Trim();
        Car.Model = (Car.Model ?? string.Empty).Trim();
        Car.PlateNumber = (Car.PlateNumber ?? string.Empty).Trim().ToUpperInvariant();
        Car.VinCode = (Car.VinCode ?? string.Empty).Trim().ToUpperInvariant();
        NewClientName = NewClientName?.Trim();
        NewClientPhone = NewClientPhone?.Trim();

        bool creatingNewClient = !string.IsNullOrWhiteSpace(NewClientName) || !string.IsNullOrWhiteSpace(NewClientPhone);

        if (SelectedClientId is > 0)
        {
            Car.ClientId = SelectedClientId.Value;
        }
        else if (creatingNewClient) // Якщо заповнюємо дані нового клієнта
        {
            if (string.IsNullOrWhiteSpace(NewClientName)) // Якщо ПІБ порожнє
            {
                ModelState.AddModelError(nameof(NewClientName), "Вкажіть ПІБ нового клієнта."); // Помилка порожнього ПІБ
            }
            else 
            {
                var nameParts = NewClientName.Split(' ', StringSplitOptions.RemoveEmptyEntries); // Ділимо ПІБ на слова
                if (nameParts.Length != 3) // Якщо слів не 3
                {
                    ModelState.AddModelError(nameof(NewClientName), "ПІБ має складатися з трьох слів."); // Помилка кількості слів
                }
            }

            if (string.IsNullOrWhiteSpace(NewClientPhone)) // Якщо телефон порожній
            {
                ModelState.AddModelError(nameof(NewClientPhone), "Вкажіть телефон нового клієнта."); // Помилка порожнього телефону
            }
            else // Якщо телефон є — чистимо і перевіряємо формат
            {
                var cleanedPhone = new string(NewClientPhone.Where(ch => char.IsDigit(ch) || ch == '+').ToArray()); // Лишаємо цифри і '+'
                if (!Regex.IsMatch(cleanedPhone, @"^(?:\+380|0)\d{9}$")) // Перевіряємо формат +380XXXXXXXXX або 0XXXXXXXXX
                {
                    ModelState.AddModelError(nameof(NewClientPhone), "Невірний формат номера телефону."); // Помилка формату
                }
                else if (await _context.Clients.AnyAsync(c => c.Phone == cleanedPhone)) // Перевіряємо дублікат по очищеному номеру
                {
                    ModelState.AddModelError(nameof(NewClientPhone), "Клієнт із таким номером телефону вже існує. Оберіть його зі списку."); // Помилка дубліката
                }
                else // Якщо все ок
                {
                    NewClientPhone = cleanedPhone; // Зберігаємо чистий номер далі в модель
                }
            }
        }
        else
        {
            ModelState.AddModelError(nameof(SelectedClientId), "Оберіть клієнта зі списку або введіть дані нового.");
        }

        if (!string.IsNullOrWhiteSpace(Car.VinCode) && await _context.Cars.AnyAsync(c => c.VinCode == Car.VinCode))
        {
            ModelState.AddModelError($"{nameof(Car)}.{nameof(Car.VinCode)}", "Автомобіль із таким VIN-кодом вже зареєстровано.");
        }

        if (!string.IsNullOrWhiteSpace(Car.PlateNumber) && await _context.Cars.AnyAsync(c => c.PlateNumber == Car.PlateNumber))
        {
            ModelState.AddModelError($"{nameof(Car)}.{nameof(Car.PlateNumber)}", "Автомобіль із таким держномером вже зареєстровано.");
        }

        if (!ModelState.IsValid)
        {
            await LoadClientsAsync();
            return Page();
        }

        try
        {
            if (!(SelectedClientId is > 0) && creatingNewClient)
            {
                var newClient = new Client
                {
                    FullName = NewClientName!,
                    Phone = NewClientPhone!
                };
                _context.Clients.Add(newClient);
                Car.Client = newClient;
            }

            _context.Cars.Add(Car);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Авто {Car.Brand} {Car.Model} ({Car.PlateNumber}) успішно додано.";
            return RedirectToPage("/Orders/Create");
        }
        catch (DbUpdateException ex)
        {
            var msg = ex.InnerException is PostgresException pg ? pg.MessageText : "Помилка збереження авто в базі даних.";
            ModelState.AddModelError(string.Empty, msg);
            await LoadClientsAsync();
            return Page();
        }
    }

    private async Task LoadClientsAsync()
    {
        var clients = await _context.Clients
            .OrderBy(c => c.FullName)
            .Select(c => new
            {
                c.Id,
                Display = $"{c.FullName} ({c.Phone})"
            })
            .ToListAsync();

        ClientOptions = new SelectList(clients, "Id", "Display", SelectedClientId);
    }
}