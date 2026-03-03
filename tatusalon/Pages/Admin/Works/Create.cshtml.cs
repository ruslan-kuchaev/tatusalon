using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages.Admin.Works;

public class CreateWorkModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CreateWorkModel(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public List<Artist> Artists { get; set; } = new();

    public async Task OnGetAsync()
    {
        Artists = await _context.Artists.ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync(string title, int artistId, IFormFile imageFile)
    {
        string imageUrl = "/img/placeholder.svg";

        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "works");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            imageUrl = "/uploads/works/" + uniqueFileName;
        }

        var work = new Work
        {
            Title = title,
            ImageUrl = imageUrl,
            ArtistId = artistId
        };

        _context.Works.Add(work);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Index");
    }
}
