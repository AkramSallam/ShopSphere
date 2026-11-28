namespace ShopSphere.Domain.Entities;

public class Product
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string? Description { get; set; }
	public string SKU { get; set; } = string.Empty; 
	public decimal Price { get; set; }
	public int StockQuantity { get; set; }
	public bool isActive { get; set; } = true;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}