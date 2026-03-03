using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages;

public class ProfileModel : PageModel
{
    private readonly AppDbContext _context;

    public ProfileModel(AppDbContext context)
    {
        _context = context;
    }

    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<Booking> Bookings { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Login");
        }

        var user = await _context.Users.Include(u => u.Bookings).FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            return RedirectToPage("/Login");
        }

        Username = user.Username;
        Email = user.Email;
        Bookings = user.Bookings.OrderByDescending(b => b.CreatedAt).ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string name, string phone, string email, string message)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Login");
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

        return RedirectToPage();
    }
}
