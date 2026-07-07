using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Data;

public class SpecificationEvaluator<T> where T : BaseEntity
{
    public static IQueryable<T>GetQuery(IQueryable<T> query, ISpecification<T> spec)
    {
        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria); // This line applies the filtering criteria defined in the specification to the query. The Criteria property of the ISpecification<T> interface is an expression that represents a condition to filter the entities of type T. The Where method is used to filter the query based on this condition, effectively narrowing down the results to only those that meet the specified criteria.
        }

        if (spec.OrderBy != null)
        {
            query = query.OrderBy(spec.OrderBy); // This line applies the ordering criteria defined in the specification to the query. The OrderBy property of the ISpecification<T> interface is an expression that represents a condition to order the entities of type T. The OrderBy method is used to sort the query based on this condition, arranging the results in ascending order according to the specified property.
        }

        if (spec.OrderByDescending != null)
        {
            query = query.OrderByDescending(spec.OrderByDescending); // This line applies the descending ordering criteria defined in the specification to the query. The OrderByDescending property of the ISpecification<T> interface is an expression that represents a condition to order the entities of type T in descending order. The OrderByDescending method is used to sort the query based on this condition, arranging the results in descending order according to the specified property.
        }

        return query;
    }

      public static IQueryable<TResult>GetQuery<TSpec, TResult>(IQueryable<T> query, 
      ISpecification<T, TResult> spec)
    {
        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria); // This line applies the filtering criteria defined in the specification to the query. The Criteria property of the ISpecification<T> interface is an expression that represents a condition to filter the entities of type T. The Where method is used to filter the query based on this condition, effectively narrowing down the results to only those that meet the specified criteria.
        }

        if (spec.OrderBy != null)
        {
            query = query.OrderBy(spec.OrderBy); // This line applies the ordering criteria defined in the specification to the query. The OrderBy property of the ISpecification<T> interface is an expression that represents a condition to order the entities of type T. The OrderBy method is used to sort the query based on this condition, arranging the results in ascending order according to the specified property.
        }

        if (spec.OrderByDescending != null)
        {
            query = query.OrderByDescending(spec.OrderByDescending); // This line applies the descending ordering criteria defined in the specification to the query. The OrderByDescending property of the ISpecification<T> interface is an expression that represents a condition to order the entities of type T in descending order. The OrderByDescending method is used to sort the query based on this condition, arranging the results in descending order according to the specified property.
        }

        if (spec.IsDistinct)
        {
            query = query.Distinct(); // This line applies the distinct criteria defined in the specification to the query. The IsDistinct property of the ISpecification<T> interface is a boolean that indicates whether the results should be distinct. The Distinct method is used to ensure that the query returns only unique results, eliminating any duplicate entries based on the entity's properties.
        }

        var selectQuery = query as IQueryable<TResult>;
        if (spec.Select != null)
        {
            selectQuery = query.Select(spec.Select); // This line applies the selection criteria defined in the specification to the query. The Select property of the ISpecification<T, TResult> interface is an expression that represents a transformation from entities of type T to a different type TResult. The Select method is used to project the query results into the specified TResult type based on this transformation.
        }

        if(spec.IsDistinct)
        {
            selectQuery = selectQuery?.Distinct(); // This line applies the distinct criteria to the projected query results. If the IsDistinct property of the specification is true, it ensures that the results of the selectQuery are unique by eliminating any duplicate entries based on the properties of TResult. The Distinct method is used to achieve this, ensuring that the final results returned from the query are distinct.
        }

        return selectQuery ?? query.Cast<TResult>(); // This line ensures that the query is returned as an IQueryable<TResult>. If the selectQuery is not null (meaning a selection was applied), it returns that. Otherwise, it casts the original query to IQueryable<TResult> to ensure type compatibility. This allows the method to return a queryable collection of TResult, which may be different from the original entity type T, depending on the selection criteria defined in the specification.
    }
}