using Iciclecreek.OData.Linq.Ast;
using Iciclecreek.OData.Linq.Tokenizer;

namespace Iciclecreek.OData.Linq.Parser;

/// <summary>
/// Parses an OData $select clause into a <see cref="SelectClauseNode"/>.
/// </summary>
/// <remarks>
/// Grammar: Identifier (',' Identifier)*
/// </remarks>
internal sealed class ODataSelectParser
{
    public SelectClauseNode Parse(List<Token> tokens)
    {
        var properties = new List<string>();
        int pos = 0;

        while (pos < tokens.Count && tokens[pos].Kind != TokenKind.End)
        {
            if (tokens[pos].Kind != TokenKind.Identifier)
                throw new ODataParseException(
                    $"Expected property name but found '{tokens[pos].Text}'.",
                    tokens[pos].Position, tokens[pos].Text);

            properties.Add(tokens[pos].Text);
            pos++;

            if (pos < tokens.Count && tokens[pos].Kind == TokenKind.Comma)
                pos++;
        }

        if (properties.Count == 0)
            throw new ODataParseException("Empty $select clause.");

        return new SelectClauseNode(properties);
    }
}
