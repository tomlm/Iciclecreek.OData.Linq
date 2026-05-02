using Iciclecreek.OData.Linq.Ast;
using Iciclecreek.OData.Linq.Tokenizer;

namespace Iciclecreek.OData.Linq.Parser;

/// <summary>
/// Recursive descent parser for OData $filter expressions.
/// </summary>
/// <remarks>
/// Grammar (precedence low → high):
/// <code>
/// OrExpr       = AndExpr ('or' AndExpr)*
/// AndExpr      = NotExpr ('and' NotExpr)*
/// NotExpr      = 'not' NotExpr | CompareExpr
/// CompareExpr  = Primary (('eq'|'ne'|'gt'|'ge'|'lt'|'le') Primary)?
///              | Primary 'in' '(' ExprList ')'
/// Primary      = Literal | FunctionCall | Identifier | '(' OrExpr ')'
/// FunctionCall = Identifier '(' ArgList ')'
/// ArgList      = OrExpr (',' OrExpr)*
/// </code>
/// </remarks>
internal sealed class ODataFilterParser
{
    private readonly List<Token> _tokens;
    private int _pos;

    public ODataFilterParser(List<Token> tokens)
    {
        _tokens = tokens;
        _pos = 0;
    }

    public ODataNode Parse()
    {
        var result = ParseOrExpression();

        if (Current.Kind != TokenKind.End)
            throw new ODataParseException(
                $"Unexpected token '{Current.Text}' at position {Current.Position}.",
                Current.Position, Current.Text);

        return result;
    }

    private Token Current => _pos < _tokens.Count ? _tokens[_pos] : _tokens[^1];

    private Token Advance()
    {
        var token = Current;
        if (_pos < _tokens.Count - 1)
            _pos++;
        return token;
    }

    private Token Expect(TokenKind kind)
    {
        var token = Current;
        if (token.Kind != kind)
            throw new ODataParseException(
                $"Expected {kind} but found '{token.Text}' at position {token.Position}.",
                token.Position, token.Text);
        return Advance();
    }

    // OrExpr = AndExpr ('or' AndExpr)*
    private ODataNode ParseOrExpression()
    {
        var left = ParseAndExpression();
        while (Current.Kind == TokenKind.Or)
        {
            Advance();
            var right = ParseAndExpression();
            left = new LogicalNode(left, "or", right);
        }
        return left;
    }

    // AndExpr = NotExpr ('and' NotExpr)*
    private ODataNode ParseAndExpression()
    {
        var left = ParseNotExpression();
        while (Current.Kind == TokenKind.And)
        {
            Advance();
            var right = ParseNotExpression();
            left = new LogicalNode(left, "and", right);
        }
        return left;
    }

    // NotExpr = 'not' NotExpr | CompareExpr
    private ODataNode ParseNotExpression()
    {
        if (Current.Kind == TokenKind.Not)
        {
            Advance();
            var operand = ParseNotExpression();
            return new NotNode(operand);
        }
        return ParseComparisonExpression();
    }

    // CompareExpr = Primary (compOp Primary | 'in' '(' ExprList ')')?
    private ODataNode ParseComparisonExpression()
    {
        var left = ParsePrimary();

        if (IsComparisonOperator(Current.Kind))
        {
            var op = Advance().Text.ToLowerInvariant();
            var right = ParsePrimary();
            return new BinaryOperatorNode(left, op, right);
        }

        if (Current.Kind == TokenKind.In)
        {
            Advance();
            Expect(TokenKind.OpenParen);
            var values = new List<ODataNode> { ParsePrimary() };
            while (Current.Kind == TokenKind.Comma)
            {
                Advance();
                values.Add(ParsePrimary());
            }
            Expect(TokenKind.CloseParen);
            return new InNode(left, values);
        }

        return left;
    }

    // Primary = Literal | FunctionCall | Identifier | '(' OrExpr ')'
    private ODataNode ParsePrimary()
    {
        var token = Current;

        switch (token.Kind)
        {
            case TokenKind.OpenParen:
                Advance();
                var expr = ParseOrExpression();
                Expect(TokenKind.CloseParen);
                return expr;

            case TokenKind.StringLiteral:
                Advance();
                return new ConstantNode(token.Text, typeof(string));

            case TokenKind.IntegerLiteral:
                Advance();
                if (long.TryParse(token.Text, out var longVal))
                {
                    // Use int if it fits, otherwise long
                    if (longVal is >= int.MinValue and <= int.MaxValue)
                        return new ConstantNode((int)longVal, typeof(int));
                    return new ConstantNode(longVal, typeof(long));
                }
                throw new ODataParseException($"Invalid integer literal '{token.Text}'.", token.Position, token.Text);

            case TokenKind.DecimalLiteral:
                Advance();
                if (decimal.TryParse(token.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var decVal))
                    return new ConstantNode(decVal, typeof(decimal));
                throw new ODataParseException($"Invalid decimal literal '{token.Text}'.", token.Position, token.Text);

            case TokenKind.BooleanLiteral:
                Advance();
                return new ConstantNode(token.Text.Equals("true", StringComparison.OrdinalIgnoreCase), typeof(bool));

            case TokenKind.NullLiteral:
                Advance();
                return new ConstantNode(null, typeof(object));

            case TokenKind.DateTimeOffsetLiteral:
                Advance();
                if (DateTimeOffset.TryParse(token.Text, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var dto))
                    return new ConstantNode(dto, typeof(DateTimeOffset));
                throw new ODataParseException($"Invalid DateTimeOffset literal '{token.Text}'.", token.Position, token.Text);

            case TokenKind.GuidLiteral:
                Advance();
                if (Guid.TryParse(token.Text, out var guid))
                    return new ConstantNode(guid, typeof(Guid));
                throw new ODataParseException($"Invalid GUID literal '{token.Text}'.", token.Position, token.Text);

            case TokenKind.Identifier:
                return ParseFunctionCallOrIdentifier();

            default:
                throw new ODataParseException(
                    $"Unexpected token '{token.Text}' at position {token.Position}.",
                    token.Position, token.Text);
        }
    }

    private ODataNode ParseFunctionCallOrIdentifier()
    {
        var nameToken = Advance();

        // Lookahead for function call
        if (Current.Kind == TokenKind.OpenParen)
        {
            Advance(); // skip (
            var args = new List<ODataNode>();
            if (Current.Kind != TokenKind.CloseParen)
            {
                args.Add(ParseOrExpression());
                while (Current.Kind == TokenKind.Comma)
                {
                    Advance();
                    args.Add(ParseOrExpression());
                }
            }
            Expect(TokenKind.CloseParen);
            return new FunctionCallNode(nameToken.Text.ToLowerInvariant(), args);
        }

        return new PropertyNode(nameToken.Text);
    }

    private static bool IsComparisonOperator(TokenKind kind) =>
        kind is TokenKind.Eq or TokenKind.Ne or TokenKind.Gt or TokenKind.Ge or TokenKind.Lt or TokenKind.Le;
}
