using System.Text;

namespace Iciclecreek.OData.Linq.Tokenizer;

/// <summary>
/// Scans an OData query string into a list of <see cref="Token"/>s.
/// </summary>
internal sealed class ODataTokenizer
{
    private readonly string _input;
    private int _pos;

    public ODataTokenizer(string input)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
    }

    public List<Token> Tokenize()
    {
        _pos = 0;
        var tokens = new List<Token>();

        while (true)
        {
            SkipWhitespace();
            if (_pos >= _input.Length)
            {
                tokens.Add(new Token(TokenKind.End, string.Empty, _pos));
                break;
            }

            tokens.Add(ReadNext());
        }

        return tokens;
    }

    private Token ReadNext()
    {
        var ch = _input[_pos];

        return ch switch
        {
            '(' => new Token(TokenKind.OpenParen, "(", _pos++),
            ')' => new Token(TokenKind.CloseParen, ")", _pos++),
            ',' => new Token(TokenKind.Comma, ",", _pos++),
            '\'' => ReadStringLiteral(),
            '-' when _pos + 1 < _input.Length && char.IsDigit(_input[_pos + 1]) => ReadNumberOrDateTime(),
            _ when char.IsDigit(ch) => ReadNumberOrDateTime(),
            _ when char.IsLetter(ch) || ch == '_' => ReadIdentifierOrKeyword(),
            _ => throw new ODataParseException($"Unexpected character '{ch}'.", _pos, ch.ToString()),
        };
    }

    private Token ReadStringLiteral()
    {
        var start = _pos;
        _pos++; // skip opening '

        var sb = new StringBuilder();
        while (_pos < _input.Length)
        {
            var ch = _input[_pos];
            if (ch == '\'')
            {
                // Check for escaped quote ''
                if (_pos + 1 < _input.Length && _input[_pos + 1] == '\'')
                {
                    sb.Append('\'');
                    _pos += 2;
                }
                else
                {
                    _pos++; // skip closing '
                    return new Token(TokenKind.StringLiteral, sb.ToString(), start);
                }
            }
            else
            {
                sb.Append(ch);
                _pos++;
            }
        }

        throw new ODataParseException("Unterminated string literal.", start);
    }

    private Token ReadNumberOrDateTime()
    {
        var start = _pos;
        var sb = new StringBuilder();

        // Optional negative sign
        if (_pos < _input.Length && _input[_pos] == '-')
        {
            sb.Append('-');
            _pos++;
        }

        // Read digits
        while (_pos < _input.Length && char.IsDigit(_input[_pos]))
        {
            sb.Append(_input[_pos]);
            _pos++;
        }

        // Check for datetime pattern: 4 digits followed by '-'
        if (_pos < _input.Length && _input[_pos] == '-' && sb.Length >= 4 && sb[0] != '-')
        {
            return ReadDateTimeLiteral(start, sb);
        }

        // Check for decimal point
        bool isDecimal = false;
        if (_pos < _input.Length && _input[_pos] == '.')
        {
            isDecimal = true;
            sb.Append('.');
            _pos++;
            while (_pos < _input.Length && char.IsDigit(_input[_pos]))
            {
                sb.Append(_input[_pos]);
                _pos++;
            }
        }

        // Check for exponent
        if (_pos < _input.Length && (_input[_pos] == 'e' || _input[_pos] == 'E'))
        {
            isDecimal = true;
            sb.Append(_input[_pos]);
            _pos++;
            if (_pos < _input.Length && (_input[_pos] == '+' || _input[_pos] == '-'))
            {
                sb.Append(_input[_pos]);
                _pos++;
            }
            while (_pos < _input.Length && char.IsDigit(_input[_pos]))
            {
                sb.Append(_input[_pos]);
                _pos++;
            }
        }

        // Check for M/m decimal suffix
        if (_pos < _input.Length && (_input[_pos] == 'm' || _input[_pos] == 'M'))
        {
            isDecimal = true;
            _pos++; // consume but don't include in text
        }

        return new Token(
            isDecimal ? TokenKind.DecimalLiteral : TokenKind.IntegerLiteral,
            sb.ToString(),
            start);
    }

    private Token ReadDateTimeLiteral(int start, StringBuilder sb)
    {
        // We have YYYY so far, continue reading the full ISO 8601 pattern
        // Consume all valid datetime characters: digits, -, T, :, ., Z, +
        while (_pos < _input.Length)
        {
            var ch = _input[_pos];
            if (char.IsDigit(ch) || ch == '-' || ch == 'T' || ch == ':' || ch == '.' || ch == 'Z' || ch == '+')
            {
                sb.Append(ch);
                _pos++;
            }
            else
            {
                break;
            }
        }

        var text = sb.ToString();

        // If it looks like just a date (YYYY-MM-DD) without time, still valid
        return new Token(TokenKind.DateTimeOffsetLiteral, text, start);
    }

    private Token ReadIdentifierOrKeyword()
    {
        var start = _pos;
        var sb = new StringBuilder();

        while (_pos < _input.Length && (char.IsLetterOrDigit(_input[_pos]) || _input[_pos] == '_'))
        {
            sb.Append(_input[_pos]);
            _pos++;
        }

        var text = sb.ToString();
        var lower = text.ToLowerInvariant();

        // Check for guid literal: guid'...'
        if (lower == "guid" && _pos < _input.Length && _input[_pos] == '\'')
        {
            return ReadGuidLiteral(start);
        }

        var kind = lower switch
        {
            "eq" => TokenKind.Eq,
            "ne" => TokenKind.Ne,
            "gt" => TokenKind.Gt,
            "ge" => TokenKind.Ge,
            "lt" => TokenKind.Lt,
            "le" => TokenKind.Le,
            "in" => TokenKind.In,
            "and" => TokenKind.And,
            "or" => TokenKind.Or,
            "not" => TokenKind.Not,
            "asc" => TokenKind.Asc,
            "desc" => TokenKind.Desc,
            "true" => TokenKind.BooleanLiteral,
            "false" => TokenKind.BooleanLiteral,
            "null" => TokenKind.NullLiteral,
            _ => TokenKind.Identifier,
        };

        return new Token(kind, text, start);
    }

    private Token ReadGuidLiteral(int start)
    {
        _pos++; // skip opening '
        var sb = new StringBuilder();
        while (_pos < _input.Length && _input[_pos] != '\'')
        {
            sb.Append(_input[_pos]);
            _pos++;
        }

        if (_pos >= _input.Length)
            throw new ODataParseException("Unterminated GUID literal.", start);

        _pos++; // skip closing '
        return new Token(TokenKind.GuidLiteral, sb.ToString(), start);
    }

    private void SkipWhitespace()
    {
        while (_pos < _input.Length && char.IsWhiteSpace(_input[_pos]))
            _pos++;
    }
}
