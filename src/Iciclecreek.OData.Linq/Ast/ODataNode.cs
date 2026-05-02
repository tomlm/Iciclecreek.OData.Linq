namespace Iciclecreek.OData.Linq.Ast;

/// <summary>
/// Base type for all OData expression AST nodes.
/// </summary>
public abstract record ODataNode;

/// <summary>
/// A constant value (string, int, decimal, bool, null, DateTimeOffset, Guid).
/// </summary>
public sealed record ConstantNode(object? Value, Type ClrType) : ODataNode;

/// <summary>
/// A property access on the queried type.
/// </summary>
public sealed record PropertyNode(string Name) : ODataNode;

/// <summary>
/// A binary comparison: eq, ne, gt, ge, lt, le.
/// </summary>
public sealed record BinaryOperatorNode(ODataNode Left, string Operator, ODataNode Right) : ODataNode;

/// <summary>
/// A logical connective: and, or.
/// </summary>
public sealed record LogicalNode(ODataNode Left, string Operator, ODataNode Right) : ODataNode;

/// <summary>
/// Logical not (unary).
/// </summary>
public sealed record NotNode(ODataNode Operand) : ODataNode;

/// <summary>
/// A function call such as contains(Name, 'foo').
/// </summary>
public sealed record FunctionCallNode(string FunctionName, IReadOnlyList<ODataNode> Arguments) : ODataNode;

/// <summary>
/// The 'in' operator: Property in ('a', 'b', 'c').
/// </summary>
public sealed record InNode(ODataNode Left, IReadOnlyList<ODataNode> Values) : ODataNode;

/// <summary>
/// Parsed $orderby clause containing one or more property orderings.
/// </summary>
public sealed record OrderByClauseNode(IReadOnlyList<OrderByPropertyNode> Properties) : ODataNode;

/// <summary>
/// A single property in an $orderby clause.
/// </summary>
public sealed record OrderByPropertyNode(string PropertyName, bool Descending) : ODataNode;

/// <summary>
/// Parsed $select clause containing property names to project.
/// </summary>
public sealed record SelectClauseNode(IReadOnlyList<string> Properties) : ODataNode;
