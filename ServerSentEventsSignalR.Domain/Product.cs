using System.ComponentModel.DataAnnotations.Schema;

namespace ServerSentEventsSignalR.Domain;

[Table("Products")]
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
