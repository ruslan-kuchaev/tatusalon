using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages.Admin.Artists;

public class EditArtistModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public EditArtistModel(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public Artist Artist { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var artist = await _context.Artists.FindAsync(id);
        if (artist == null)
            return NotFound();

        Artist = artist;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, string name, string description, string experience, string favoriteStyle, IFormFile? imageFile)
    {
        var artist = await _context.Artists.FindAsync(id);
        if (artist == null)
            return NotFound();

        artist.Name = name;
        artist.Description = description;
        artist.Experience = experience;
        artist.FavoriteStyle = favoriteStyle;

        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "artists");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            artist.ImageUrl = "/uploads/artists/" + uniqueFileName;
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Index");
    }
}
