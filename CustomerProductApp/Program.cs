using CustomerProductApp.Interfaces;
using CustomerProductApp.Repository;
using CustomerProductApp.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddSingleton<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
// if (!app.Environment.IsDevelopment()) {
// 	app.UseExceptionHandler("/Home/Error");
// 	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
// 	app.UseHsts();
// }

// app.UseHttpsRedirection();

// app.UseAuthorization();

app.MapControllers();

app.Run();
