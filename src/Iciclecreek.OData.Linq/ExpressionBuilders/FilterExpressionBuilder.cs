using System.Linq.Expressions;
using System.Reflection;
using Iciclecreek.OData.Linq.Ast;

namespace Iciclecreek.OData.Linq.ExpressionBuilders;

/// <summary>
/// Walks an OData filter AST and produces an <see cref="Expression{TDelegate}"/>
/// of type <c>Func&lt;T, bool&gt;</c> suitable for use with <see cref="Queryable.Where{TSource}(IQueryable{TSource}, Expression{Func{TSource, bool}})"/>.
/// </summary>
internal sealed class FilterExpressionBuilder<T>
{
    private readonly ParameterExpression _parameter = Expression.Parameter(typeof(T), "x");

    public Expression<Func<T, bool>> Build(ODataNode ast)
    {
        var body = Visit(ast);
        return Expression.Lambda<Func<T, bool>>(body, _parameter);
    }

    private Expression Visit(ODataNode node) => node switch
    {
        BinaryOperatorNode bin => VisitBinaryOperator(bin),
        LogicalNode log => VisitLogical(log),
        NotNode not => Expression.Not(Visit(not.Operand)),
        PropertyNode prop => VisitProperty(prop),
        ConstantNode constant => VisitConstant(constant),
        FunctionCallNode func => VisitFunctionCall(func),
        InNode inNode => VisitIn(inNode),
        _ => throw new ODataParseException($"Unexpected AST node type: {node.GetType().Name}"),
    };

    private Expression VisitBinaryOperator(BinaryOperatorNode node)
    {
        var left = Visit(node.Left);
        var right = Visit(node.Right);
        (left, right) = CoerceTypes(left, right);

        return node.Operator switch
        {
            "eq" => Expression.Equal(left, right),
            "ne" => Expression.NotEqual(left, right),
            "gt" => Expression.GreaterThan(left, right),
            "ge" => Expression.GreaterThanOrEqual(left, right),
            "lt" => Expression.LessThan(left, right),
            "le" => Expression.LessThanOrEqual(left, right),
            _ => throw new ODataParseException($"Unknown comparison operator '{node.Operator}'."),
        };
    }

    private Expression VisitLogical(LogicalNode node)
    {
        var left = Visit(node.Left);
        var right = Visit(node.Right);
        return node.Operator switch
        {
            "and" => Expression.AndAlso(left, right),
            "or" => Expression.OrElse(left, right),
            _ => throw new ODataParseException($"Unknown logical operator '{node.Operator}'."),
        };
    }

    private Expression VisitProperty(PropertyNode node)
    {
        var prop = typeof(T).GetProperty(node.Name,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (prop == null)
            throw new ArgumentException($"Property '{node.Name}' not found on type '{typeof(T).Name}'.");

        return Expression.Property(_parameter, prop);
    }

    private static Expression VisitConstant(ConstantNode node)
    {
        if (node.Value is null)
            return Expression.Constant(null, typeof(object));

        return Expression.Constant(node.Value, node.ClrType);
    }

    private Expression VisitFunctionCall(FunctionCallNode node)
    {
        return node.FunctionName switch
        {
            "contains" => BuildStringMethod("Contains", node.Arguments, 2),
            "startswith" => BuildStringMethod("StartsWith", node.Arguments, 2),
            "endswith" => BuildStringMethod("EndsWith", node.Arguments, 2),
            "tolower" => BuildStringMethod("ToLower", node.Arguments, 1),
            "toupper" => BuildStringMethod("ToUpper", node.Arguments, 1),
            "trim" => BuildStringMethod("Trim", node.Arguments, 1),
            "length" => BuildLength(node.Arguments),
            "indexof" => BuildStringMethod("IndexOf", node.Arguments, 2),
            "substring" => BuildSubstring(node.Arguments),
            "concat" => BuildConcat(node.Arguments),
            _ => throw new ODataParseException($"Unknown function '{node.FunctionName}'."),
        };
    }

    private Expression BuildStringMethod(string methodName, IReadOnlyList<ODataNode> args, int expectedArgs)
    {
        if (args.Count != expectedArgs)
            throw new ODataParseException($"Function '{methodName.ToLowerInvariant()}' expects {expectedArgs} argument(s) but got {args.Count}.");

        var instance = Visit(args[0]);

        if (expectedArgs == 1)
        {
            var method = typeof(string).GetMethod(methodName, Type.EmptyTypes)!;
            return Expression.Call(instance, method);
        }

        var arg = Visit(args[1]);
        var method2 = typeof(string).GetMethod(methodName, [typeof(string)])!;
        return Expression.Call(instance, method2, arg);
    }

    private Expression BuildLength(IReadOnlyList<ODataNode> args)
    {
        if (args.Count != 1)
            throw new ODataParseException($"Function 'length' expects 1 argument but got {args.Count}.");

        var instance = Visit(args[0]);
        return Expression.Property(instance, "Length");
    }

    private Expression BuildSubstring(IReadOnlyList<ODataNode> args)
    {
        if (args.Count is < 2 or > 3)
            throw new ODataParseException($"Function 'substring' expects 2 or 3 arguments but got {args.Count}.");

        var instance = Visit(args[0]);
        var startIndex = Visit(args[1]);
        startIndex = EnsureType(startIndex, typeof(int));

        if (args.Count == 2)
        {
            var method = typeof(string).GetMethod("Substring", [typeof(int)])!;
            return Expression.Call(instance, method, startIndex);
        }
        else
        {
            var length = Visit(args[2]);
            length = EnsureType(length, typeof(int));
            var method = typeof(string).GetMethod("Substring", [typeof(int), typeof(int)])!;
            return Expression.Call(instance, method, startIndex, length);
        }
    }

    private Expression BuildConcat(IReadOnlyList<ODataNode> args)
    {
        if (args.Count < 2)
            throw new ODataParseException($"Function 'concat' expects at least 2 arguments but got {args.Count}.");

        var method = typeof(string).GetMethod("Concat", [typeof(string), typeof(string)])!;
        var result = Visit(args[0]);
        for (int i = 1; i < args.Count; i++)
        {
            result = Expression.Call(null, method, result, Visit(args[i]));
        }
        return result;
    }

    private Expression VisitIn(InNode node)
    {
        var left = Visit(node.Left);
        var elementType = left.Type;

        // Build a List<TElement> containing the values
        var values = node.Values.Select(v =>
        {
            var expr = Visit(v);
            return EnsureType(expr, elementType);
        }).ToList();

        var listType = typeof(List<>).MakeGenericType(elementType);
        var list = Activator.CreateInstance(listType)!;
        var addMethod = listType.GetMethod("Add")!;

        foreach (var val in values)
        {
            if (val is ConstantExpression ce)
            {
                addMethod.Invoke(list, [ce.Value]);
            }
            else
            {
                throw new ODataParseException("'in' operator values must be constants.");
            }
        }

        var listConstant = Expression.Constant(list, listType);
        var containsMethod = listType.GetMethod("Contains", [elementType])!;
        return Expression.Call(listConstant, containsMethod, left);
    }

    private static (Expression left, Expression right) CoerceTypes(Expression left, Expression right)
    {
        if (left.Type == right.Type)
            return (left, right);

        // Handle null constants
        if (left is ConstantExpression { Value: null })
            return (Expression.Constant(null, right.Type), right);
        if (right is ConstantExpression { Value: null })
            return (left, Expression.Constant(null, left.Type));

        // Handle nullable types: if one side is nullable and the other is not
        var leftUnderlying = Nullable.GetUnderlyingType(left.Type);
        var rightUnderlying = Nullable.GetUnderlyingType(right.Type);

        if (leftUnderlying != null && rightUnderlying == null)
        {
            // Left is nullable, right is not — convert right to nullable
            right = EnsureType(right, leftUnderlying);
            right = Expression.Convert(right, left.Type);
            return (left, right);
        }

        if (rightUnderlying != null && leftUnderlying == null)
        {
            // Right is nullable, left is not — convert left to nullable
            left = EnsureType(left, rightUnderlying);
            left = Expression.Convert(left, right.Type);
            return (left, right);
        }

        // Both nullable — coerce underlying types
        if (leftUnderlying != null && rightUnderlying != null)
        {
            if (leftUnderlying != rightUnderlying)
            {
                right = Expression.Convert(right, left.Type);
            }
            return (left, right);
        }

        // Non-nullable numeric conversions
        if (IsNumericType(left.Type) && IsNumericType(right.Type))
        {
            var wider = GetWiderNumericType(left.Type, right.Type);
            if (left.Type != wider)
                left = Expression.Convert(left, wider);
            if (right.Type != wider)
                right = Expression.Convert(right, wider);
            return (left, right);
        }

        // Last resort: try to convert right to left's type
        try
        {
            right = Expression.Convert(right, left.Type);
        }
        catch
        {
            // If that fails, try converting left to right's type
            left = Expression.Convert(left, right.Type);
        }

        return (left, right);
    }

    private static Expression EnsureType(Expression expr, Type target)
    {
        if (expr.Type == target)
            return expr;
        return Expression.Convert(expr, target);
    }

    private static bool IsNumericType(Type type) =>
        type == typeof(byte) || type == typeof(sbyte) ||
        type == typeof(short) || type == typeof(ushort) ||
        type == typeof(int) || type == typeof(uint) ||
        type == typeof(long) || type == typeof(ulong) ||
        type == typeof(float) || type == typeof(double) ||
        type == typeof(decimal);

    private static Type GetWiderNumericType(Type a, Type b)
    {
        // Precedence: decimal > double > float > long > int > short > byte
        var precedence = new Dictionary<Type, int>
        {
            [typeof(byte)] = 1, [typeof(sbyte)] = 1,
            [typeof(short)] = 2, [typeof(ushort)] = 2,
            [typeof(int)] = 3, [typeof(uint)] = 3,
            [typeof(long)] = 4, [typeof(ulong)] = 4,
            [typeof(float)] = 5,
            [typeof(double)] = 6,
            [typeof(decimal)] = 7,
        };

        var pa = precedence.GetValueOrDefault(a, 0);
        var pb = precedence.GetValueOrDefault(b, 0);
        return pa >= pb ? a : b;
    }
}
