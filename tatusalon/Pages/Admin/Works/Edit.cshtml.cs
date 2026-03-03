using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tatusalon.Data;
using tatusalon.Models;

namespace tatusalon.Pages.Admin.Works;

public class EditWorkModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public EditWorkModel(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public Work Work { get; set; } = new();
    public List<Artist> Artists { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var work = await _context.Works.FindAsync(id);
        if (work == null)
            return NotFound();

        Work = work;
        Artists = await _context.Artists.ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, string title, int artistId, IFormFile? imageFile)
    {
        var work = await _context.Works.FindAsync(id);
        if (work == null)
            return NotFound();

        work.Title = title;
        work.ArtistId = artistId;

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

            work.ImageUrl = "/uploads/works/" + uniqueFileName;
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Index");
    }
}
