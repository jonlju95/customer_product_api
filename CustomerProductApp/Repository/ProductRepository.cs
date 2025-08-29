using CustomerProductApp.Interfaces;
using CustomerProductApp.Models;

namespace CustomerProductApp.Repository;

public class ProductRepository : IProductRepository {
	private readonly List<Product> products = [];

	public IEnumerable<Product> GetAllProducts() {
		return products;
	}

	public Product? GetProduct(Guid id) {
		return products.FirstOrDefault(x => x.Id == id);
	}

	public Product CreateProduct(Product product) {
		products.Add(product);
		return product;
	}

	public void UpdateProduct(Product product) {
		Product? productToUpdate = products.FirstOrDefault(x => x.Id == product.Id);
		if (productToUpdate == null) {
			return;
		}
		productToUpdate.Name = product.Name;
		productToUpdate.Description = product.Description;
		productToUpdate.RegisterDate = product.RegisterDate;
	}

	public void DeleteProduct(Guid id) {
		Product? productToUpdate = products.FirstOrDefault(x => x.Id == id);
		if (productToUpdate != null) {
			products.Remove(productToUpdate);
		}
	}
}
