namespace VinylApi.Models;

public class VinylRecord
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Genre { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
