namespace CustomerProductApp.Models;

public class Product {
	public Guid Id { get; } = Guid.NewGuid();
	public string Name { get; set; } = "";
	public string Description { get; set; } = "";
	public DateTime RegisterDate { get; set; } = DateTime.Now;
}
