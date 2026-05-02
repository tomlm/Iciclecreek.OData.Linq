namespace Iciclecreek.OData.Linq;

/// <summary>
/// Extension methods for applying OData queries to <see cref="IQueryable{T}"/>.
/// </summary>
public static class ODataQueryExtensions
{
    /// <summary>
    /// Begins building an OData query against this <see cref="IQueryable{T}"/>.
    /// </summary>
    /// <example>
    /// <code>
    /// var results = items.AsQueryable()
    ///     .OData()
    ///     .Filter("Name eq 'foo' and Age gt 21")
    ///     .OrderBy("Name desc")
    ///     .Top(10)
    ///     .ToQueryable()
    ///     .ToList();
    /// </code>
    /// </example>
    public static ODataQuery<T> OData<T>(this IQueryable<T> source) => new(source);
}
