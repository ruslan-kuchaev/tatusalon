using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages;

public class ArtistsModel : PageModel
{
    private readonly AppDbContext _context;

    public ArtistsModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Artist> Artists { get; set; } = new();

    public async Task OnGetAsync()
    {
        Artists = await _context.Artists.ToListAsync();
    }
}
