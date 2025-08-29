using CustomerProductApp.Interfaces;
using CustomerProductApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CustomerProductApp.Services;

public class ProductService(IProductRepository productRepository) {

	public Product? GetProduct(Guid id) {
		return productRepository.GetProduct(id);
	}

	public IEnumerable<Product> GetAllProducts() {
		return productRepository.GetAllProducts();
	}

	public Product AddProduct(Product product) {
		return productRepository.CreateProduct(product);
	}

	public void UpdateProduct(Product product) {
		productRepository.UpdateProduct(product);
	}

	public void DeleteProduct(Guid id) {
		productRepository.DeleteProduct(id);
	}
}
