using CustomerProductApp.Models;
using CustomerProductApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerProductApp.Controllers;

[ApiController]
[Route("/[controller]")]
public class ProductController(ProductService productService) : Controller {

	[HttpGet("{id:guid}")]
	public ActionResult<Product> GetProduct(Guid id) {
		Product? product = productService.GetProduct(id);
		return product == null ? this.NotFound() : this.Ok(product);
	}

	[HttpGet]
	public ActionResult<IEnumerable<Product>> GetAllProducts() {
		return this.Ok(productService.GetAllProducts());
	}

	[HttpPost]
	public ActionResult<Product> AddProduct(Product product) {
		Product newProduct = productService.AddProduct(product);
		return this.CreatedAtAction(nameof(this.GetProduct), new  { id = newProduct.Id }, newProduct);
	}

	[HttpPut("{id:guid}")]
	public IActionResult UpdateProduct(Guid id, Product product) {
		if (id != product.Id) {
			return this.BadRequest();
		}
		productService.UpdateProduct(product);
		return this.NoContent();
	}

	[HttpDelete("{id:guid}")]
	public IActionResult DeleteProduct(Guid id) {
		productService.DeleteProduct(id);
		return this.NoContent();
	}
}
