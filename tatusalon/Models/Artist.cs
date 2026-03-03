namespace tatusalon.Models;

public class Artist
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public string FavoriteStyle { get; set; } = string.Empty;
    public ICollection<Work> Works { get; set; } = new List<Work>();
}
