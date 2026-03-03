using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages.Admin.Artists;

public class CreateArtistModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CreateArtistModel(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> OnPostAsync(string name, string description, string experience, string favoriteStyle, IFormFile imageFile)
    {
        string imageUrl = "/img/placeholder.svg";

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

            imageUrl = "/uploads/artists/" + uniqueFileName;
        }

        var artist = new Artist
        {
            Name = name,
            Description = description,
            Experience = experience,
            FavoriteStyle = favoriteStyle,
            ImageUrl = imageUrl
        };

        _context.Artists.Add(artist);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Index");
    }
}
