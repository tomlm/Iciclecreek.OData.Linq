using System.Linq.Expressions;
using System.Reflection;
using Iciclecreek.OData.Linq.Ast;

namespace Iciclecreek.OData.Linq.ExpressionBuilders;

/// <summary>
/// Applies an <see cref="OrderByClauseNode"/> to an <see cref="IQueryable{T}"/>
/// using reflection to call the correct generic Queryable methods.
/// </summary>
internal static class OrderByExpressionBuilder
{
    public static IQueryable<T> Apply<T>(IQueryable<T> query, OrderByClauseNode orderBy)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        bool first = true;

        foreach (var prop in orderBy.Properties)
        {
            var propertyInfo = typeof(T).GetProperty(prop.PropertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (propertyInfo == null)
                throw new ArgumentException(
                    $"Property '{prop.PropertyName}' not found on type '{typeof(T).Name}'.");

            var propertyAccess = Expression.Property(parameter, propertyInfo);
            var lambda = Expression.Lambda(propertyAccess, parameter);

            string methodName;
            if (first)
            {
                methodName = prop.Descending ? "OrderByDescending" : "OrderBy";
                first = false;
            }
            else
            {
                methodName = prop.Descending ? "ThenByDescending" : "ThenBy";
            }

            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), propertyInfo.PropertyType);

            query = (IQueryable<T>)method.Invoke(null, [query, lambda])!;
        }

        return query;
    }
}
