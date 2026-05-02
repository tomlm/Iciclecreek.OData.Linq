using Iciclecreek.OData.Linq.ExpressionBuilders;
using Iciclecreek.OData.Linq.Parser;
using Iciclecreek.OData.Linq.Tokenizer;

namespace Iciclecreek.OData.Linq;

/// <summary>
/// Fluent builder for applying OData query operations to an <see cref="IQueryable{T}"/>.
/// </summary>
/// <remarks>
/// Obtain an instance via the <see cref="ODataQueryExtensions.OData{T}"/> extension method.
/// Operations are applied lazily when <see cref="ToQueryable"/> is called.
/// Application order: Filter → OrderBy → Skip → Top → Select.
/// </remarks>
public sealed class ODataQuery<T>
{
    private readonly IQueryable<T> _source;
    private string? _filter;
    private string? _orderBy;
    private string? _select;
    private int? _top;
    private int? _skip;

    internal ODataQuery(IQueryable<T> source)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
    }

    /// <summary>
    /// Applies an OData $filter expression.
    /// </summary>
    /// <param name="filter">An OData filter string, e.g. <c>"Name eq 'foo' and Age gt 21"</c>.</param>
    public ODataQuery<T> Filter(string filter)
    {
        _filter = filter;
        return this;
    }

    /// <summary>
    /// Applies an OData $orderby expression.
    /// </summary>
    /// <param name="orderBy">An OData orderby string, e.g. <c>"Name desc, Age asc"</c>.</param>
    public ODataQuery<T> OrderBy(string orderBy)
    {
        _orderBy = orderBy;
        return this;
    }

    /// <summary>
    /// Applies an OData $select projection.
    /// </summary>
    /// <param name="select">Comma-separated property names, e.g. <c>"Name, Age"</c>.</param>
    public ODataQuery<T> Select(string select)
    {
        _select = select;
        return this;
    }

    /// <summary>
    /// Applies an OData $top limit.
    /// </summary>
    public ODataQuery<T> Top(int count)
    {
        _top = count;
        return this;
    }

    /// <summary>
    /// Applies an OData $skip offset.
    /// </summary>
    public ODataQuery<T> Skip(int count)
    {
        _skip = count;
        return this;
    }

    /// <summary>
    /// Applies all configured OData operations and returns the resulting <see cref="IQueryable{T}"/>.
    /// </summary>
    public IQueryable<T> ToQueryable()
    {
        var query = _source;

        // 1. Filter
        if (!string.IsNullOrWhiteSpace(_filter))
        {
            var tokens = new ODataTokenizer(_filter).Tokenize();
            var ast = new ODataFilterParser(tokens).Parse();
            var predicate = new FilterExpressionBuilder<T>().Build(ast);
            query = query.Where(predicate);
        }

        // 2. OrderBy
        if (!string.IsNullOrWhiteSpace(_orderBy))
        {
            var tokens = new ODataTokenizer(_orderBy).Tokenize();
            var orderByNode = new ODataOrderByParser().Parse(tokens);
            query = OrderByExpressionBuilder.Apply(query, orderByNode);
        }

        // 3. Skip
        if (_skip.HasValue)
            query = query.Skip(_skip.Value);

        // 4. Top
        if (_top.HasValue)
            query = query.Take(_top.Value);

        // 5. Select
        if (!string.IsNullOrWhiteSpace(_select))
        {
            var tokens = new ODataTokenizer(_select).Tokenize();
            var selectNode = new ODataSelectParser().Parse(tokens);
            query = SelectExpressionBuilder.Apply(query, selectNode);
        }

        return query;
    }
}
