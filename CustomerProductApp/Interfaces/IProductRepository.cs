using CustomerProductApp.Models;

namespace CustomerProductApp.Interfaces;

public interface IProductRepository {
	IEnumerable<Product> GetAllProducts();
	Product? GetProduct(Guid id);
	Product CreateProduct(Product product);
	void UpdateProduct(Product product);
	void DeleteProduct(Guid id);
}
