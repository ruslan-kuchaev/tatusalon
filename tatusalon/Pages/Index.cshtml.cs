using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Artist> Artists { get; set; } = new();
    public List<Work> Works { get; set; } = new();
    public bool IsLoggedIn { get; set; }

    public async Task OnGetAsync()
    {
        Artists = await _context.Artists.ToListAsync();
        Works = await _context.Works.Take(6).ToListAsync();
        IsLoggedIn = HttpContext.Session.GetInt32("UserId") != null;
    }

    public async Task<IActionResult> OnPostAsync(string name, string phone, string email, string message)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        
        if (userId == null)
        {
            TempData["Error"] = "Войдите в свой профиль";
            return RedirectToPage();
        }

        var booking = new Booking
        {
            Name = name,
            Phone = phone,
            Email = email,
            Message = message,
            UserId = userId
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Profile");
    }
}
