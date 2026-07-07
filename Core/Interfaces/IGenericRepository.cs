namespace Core.Interfaces;
using Core.Entities;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> ListAllAsync();

    Task<T?> GetEntityWithSpec(ISpecification<T> spec); // This method retrieves a single entity of type T that matches the criteria defined in the provided specification. It takes an ISpecification<T> object as a parameter, which encapsulates the filtering logic. The method returns a Task<T?>, indicating that it is asynchronous and may return null if no matching entity is found. ex. of which is used in the ProductsController.cs file, where it retrieves a product based on the specified criteria defined in the specification.   
    Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec); // This method retrieves a list of entities of type T that match the criteria defined in the provided specification. It takes an ISpecification<T> object as a parameter, which encapsulates the filtering logic. The method returns a Task<IReadOnlyList<T>>, indicating that it is asynchronous and returns a read-only list of matching entities. ex. of which is used in the ProductsController.cs file, where it retrieves a list of products based on the specified criteria defined in the specification.

    Task<TResult?> GetEntityWithSpec<TResult>(ISpecification<T, TResult> spec); 
    Task<IReadOnlyList<TResult>> ListAsync<TResult>(ISpecification<T, TResult> spec); 

    void Add(T entity);
    
    void Update(T entity);

    void Remove(T entity);

    Task<bool>SaveAllAsync();

    bool Exists(int id);
}