using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using Core.Interfaces;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IProductRepository, ProductRepository>(); // scoped to the lifetime of a request, meaning a new instance will be created for each HTTP request and shared within that request.

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); // This line of code registers a generic repository interface and its implementation with the dependency injection container. The AddScoped method is used to specify that the lifetime of the service is scoped to the lifetime of a request. The typeof(IGenericRepository<>) specifies the generic interface type, and typeof(GenericRepository<>) specifies the corresponding implementation type. This allows the application to resolve instances of IGenericRepository<T> for any entity type T, and the GenericRepository<T> implementation will be used to handle data access operations for that entity type.
//builder.Services.AddScoped(typeof(GenericRepository<>), typeof(GenericRepository<>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

// app.UseAuthorization();

app.MapControllers();

try
{
    using var scope = app.Services.CreateScope(); // This line of code creates a new scope for the application's services. A scope is a way to manage the lifetime of services in a dependency injection container. By creating a scope, you can ensure that any services resolved within that scope will be disposed of when the scope is disposed. This is particularly useful for managing resources like database contexts, which should be disposed of after use to free up resources and avoid memory leaks.
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<StoreContext>(); // This line of code retrieves an instance of the StoreContext from the service provider. The GetRequiredService method is used to resolve a service from the dependency injection container. In this case, it is retrieving an instance of the StoreContext, which is the database context for the application. If the StoreContext service is not registered in the container, this method will throw an exception. By retrieving the StoreContext, you can perform database operations such as applying migrations and seeding data.
    await context.Database.MigrateAsync(); // This line of code applies any pending migrations for the context to the database. It ensures that the database schema is up to date with the current model defined in the application. If the database does not exist, it will be created. This is useful for automatically keeping the database schema in sync with the application's data model during development and deployment.
    await StoreContextSeed.SeedAsync(context); // This line of code calls the SeedAsync method to populate the database with initial data. The SeedAsync method is typically used to insert default or sample data into the database after it has been created or migrated. This can be helpful for testing, development, or providing default values for the application. By calling this method during application startup, you can ensure that the database is seeded with the necessary data before the application starts handling requests.
}
catch (Exception ex)
{
    Console.WriteLine(ex);
    throw;
}

app.Run();
