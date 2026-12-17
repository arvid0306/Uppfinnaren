using System;

namespace Uppfinnaren.Models;

//En klass för produkterna och dess egenskaper
public class Product
{
    public string ProductId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
}
