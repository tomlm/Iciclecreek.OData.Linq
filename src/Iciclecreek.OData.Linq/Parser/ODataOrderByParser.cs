using Iciclecreek.OData.Linq.Ast;
using Iciclecreek.OData.Linq.Tokenizer;

namespace Iciclecreek.OData.Linq.Parser;

/// <summary>
/// Parses an OData $orderby clause into an <see cref="OrderByClauseNode"/>.
/// </summary>
/// <remarks>
/// Grammar: Identifier (asc|desc)? (',' Identifier (asc|desc)?)*
/// Default direction is ascending.
/// </remarks>
internal sealed class ODataOrderByParser
{
    public OrderByClauseNode Parse(List<Token> tokens)
    {
        var properties = new List<OrderByPropertyNode>();
        int pos = 0;

        while (pos < tokens.Count && tokens[pos].Kind != TokenKind.End)
        {
            if (tokens[pos].Kind != TokenKind.Identifier)
                throw new ODataParseException(
                    $"Expected property name but found '{tokens[pos].Text}'.",
                    tokens[pos].Position, tokens[pos].Text);

            var name = tokens[pos].Text;
            pos++;

            var descending = false;
            if (pos < tokens.Count && tokens[pos].Kind is TokenKind.Asc or TokenKind.Desc)
            {
                descending = tokens[pos].Kind == TokenKind.Desc;
                pos++;
            }

            properties.Add(new OrderByPropertyNode(name, descending));

            if (pos < tokens.Count && tokens[pos].Kind == TokenKind.Comma)
                pos++;
        }

        if (properties.Count == 0)
            throw new ODataParseException("Empty $orderby clause.");

        return new OrderByClauseNode(properties);
    }
}
