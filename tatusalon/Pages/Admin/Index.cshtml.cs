using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages.Admin;

public class AdminIndexModel : PageModel
{
    private readonly AppDbContext _context;

    public AdminIndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Artist> Artists { get; set; } = new();
    public List<Work> Works { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var isAdmin = HttpContext.Session.GetString("IsAdmin");
        if (isAdmin != "True")
        {
            return RedirectToPage("/Login");
        }

        Artists = await _context.Artists.ToListAsync();
        Works = await _context.Works.Include(w => w.Artist).ToListAsync();
        Bookings = await _context.Bookings.Include(b => b.User).OrderByDescending(b => b.CreatedAt).ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostApproveBookingAsync(int id, DateTime appointmentDate)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            booking.IsApproved = true;
            booking.AppointmentDate = appointmentDate;
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteArtistAsync(int id)
    {
        var artist = await _context.Artists.FindAsync(id);
        if (artist != null)
        {
            _context.Artists.Remove(artist);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteWorkAsync(int id)
    {
        var work = await _context.Works.FindAsync(id);
        if (work != null)
        {
            _context.Works.Remove(work);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteBookingAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}

