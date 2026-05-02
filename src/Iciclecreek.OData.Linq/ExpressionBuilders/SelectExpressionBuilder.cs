using System.Linq.Expressions;
using System.Reflection;
using Iciclecreek.OData.Linq.Ast;

namespace Iciclecreek.OData.Linq.ExpressionBuilders;

/// <summary>
/// Applies a <see cref="SelectClauseNode"/> to an <see cref="IQueryable{T}"/>
/// by building a <c>MemberInitExpression</c> that projects only the selected properties.
/// </summary>
/// <remarks>
/// Produces: <c>x =&gt; new T { Prop1 = x.Prop1, Prop2 = x.Prop2 }</c>.
/// Requires <typeparamref name="T"/> to have a parameterless constructor.
/// </remarks>
internal static class SelectExpressionBuilder
{
    public static IQueryable<T> Apply<T>(IQueryable<T> query, SelectClauseNode select)
    {
        var parameter = Expression.Parameter(typeof(T), "x");

        var bindings = new List<MemberBinding>();
        foreach (var propertyName in select.Properties)
        {
            var prop = typeof(T).GetProperty(propertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (prop == null)
                throw new ArgumentException(
                    $"Property '{propertyName}' not found on type '{typeof(T).Name}'.");

            bindings.Add(Expression.Bind(prop, Expression.Property(parameter, prop)));
        }

        var body = Expression.MemberInit(Expression.New(typeof(T)), bindings);
        var lambda = Expression.Lambda<Func<T, T>>(body, parameter);
        return query.Select(lambda);
    }
}
