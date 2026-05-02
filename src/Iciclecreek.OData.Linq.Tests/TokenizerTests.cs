using Iciclecreek.OData.Linq.Tokenizer;

namespace Iciclecreek.OData.Linq.Tests;

public class TokenizerTests
{
    private static List<Token> Tokenize(string input) => new ODataTokenizer(input).Tokenize();

    [Test]
    public void StringLiteral()
    {
        var tokens = Tokenize("'hello'");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.StringLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("hello"));
    }

    [Test]
    public void StringLiteralWithEscapedQuote()
    {
        var tokens = Tokenize("'O''Brien'");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.StringLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("O'Brien"));
    }

    [Test]
    public void IntegerLiteral()
    {
        var tokens = Tokenize("42");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.IntegerLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("42"));
    }

    [Test]
    public void NegativeIntegerLiteral()
    {
        var tokens = Tokenize("-17");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.IntegerLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("-17"));
    }

    [Test]
    public void DecimalLiteral()
    {
        var tokens = Tokenize("3.14");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.DecimalLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("3.14"));
    }

    [Test]
    public void DecimalWithMSuffix()
    {
        var tokens = Tokenize("50000.00M");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.DecimalLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("50000.00"));
    }

    [Test]
    public void BooleanLiterals()
    {
        var tokens = Tokenize("true false");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.BooleanLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("true"));
        Assert.That(tokens[1].Kind, Is.EqualTo(TokenKind.BooleanLiteral));
        Assert.That(tokens[1].Text, Is.EqualTo("false"));
    }

    [Test]
    public void NullLiteral()
    {
        var tokens = Tokenize("null");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.NullLiteral));
    }

    [Test]
    public void DateTimeOffsetLiteral()
    {
        var tokens = Tokenize("2023-01-15T10:30:00Z");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.DateTimeOffsetLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("2023-01-15T10:30:00Z"));
    }

    [Test]
    public void GuidLiteral()
    {
        var tokens = Tokenize("guid'12345678-1234-1234-1234-123456789012'");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.GuidLiteral));
        Assert.That(tokens[0].Text, Is.EqualTo("12345678-1234-1234-1234-123456789012"));
    }

    [Test]
    public void ComparisonOperators()
    {
        var tokens = Tokenize("eq ne gt ge lt le");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.Eq));
        Assert.That(tokens[1].Kind, Is.EqualTo(TokenKind.Ne));
        Assert.That(tokens[2].Kind, Is.EqualTo(TokenKind.Gt));
        Assert.That(tokens[3].Kind, Is.EqualTo(TokenKind.Ge));
        Assert.That(tokens[4].Kind, Is.EqualTo(TokenKind.Lt));
        Assert.That(tokens[5].Kind, Is.EqualTo(TokenKind.Le));
    }

    [Test]
    public void LogicalOperators()
    {
        var tokens = Tokenize("and or not");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.And));
        Assert.That(tokens[1].Kind, Is.EqualTo(TokenKind.Or));
        Assert.That(tokens[2].Kind, Is.EqualTo(TokenKind.Not));
    }

    [Test]
    public void InOperator()
    {
        var tokens = Tokenize("in");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.In));
    }

    [Test]
    public void Punctuation()
    {
        var tokens = Tokenize("(,)");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.OpenParen));
        Assert.That(tokens[1].Kind, Is.EqualTo(TokenKind.Comma));
        Assert.That(tokens[2].Kind, Is.EqualTo(TokenKind.CloseParen));
    }

    [Test]
    public void DirectionKeywords()
    {
        var tokens = Tokenize("asc desc");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.Asc));
        Assert.That(tokens[1].Kind, Is.EqualTo(TokenKind.Desc));
    }

    [Test]
    public void Identifier()
    {
        var tokens = Tokenize("MyProperty");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.Identifier));
        Assert.That(tokens[0].Text, Is.EqualTo("MyProperty"));
    }

    [Test]
    public void KeywordsAreCaseInsensitive()
    {
        var tokens = Tokenize("EQ AND True NULL");
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.Eq));
        Assert.That(tokens[1].Kind, Is.EqualTo(TokenKind.And));
        Assert.That(tokens[2].Kind, Is.EqualTo(TokenKind.BooleanLiteral));
        Assert.That(tokens[3].Kind, Is.EqualTo(TokenKind.NullLiteral));
    }

    [Test]
    public void ComplexFilterExpression()
    {
        var tokens = Tokenize("Name eq 'foo' and Age gt 21");
        Assert.That(tokens.Count, Is.EqualTo(8)); // 7 tokens + End
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.Identifier));
        Assert.That(tokens[1].Kind, Is.EqualTo(TokenKind.Eq));
        Assert.That(tokens[2].Kind, Is.EqualTo(TokenKind.StringLiteral));
        Assert.That(tokens[3].Kind, Is.EqualTo(TokenKind.And));
        Assert.That(tokens[4].Kind, Is.EqualTo(TokenKind.Identifier));
        Assert.That(tokens[5].Kind, Is.EqualTo(TokenKind.Gt));
        Assert.That(tokens[6].Kind, Is.EqualTo(TokenKind.IntegerLiteral));
        Assert.That(tokens[7].Kind, Is.EqualTo(TokenKind.End));
    }

    [Test]
    public void UnterminatedStringThrows()
    {
        Assert.Throws<ODataParseException>(() => Tokenize("'unterminated"));
    }

    [Test]
    public void UnexpectedCharacterThrows()
    {
        Assert.Throws<ODataParseException>(() => Tokenize("@invalid"));
    }

    [Test]
    public void EmptyInputProducesEndToken()
    {
        var tokens = Tokenize("");
        Assert.That(tokens.Count, Is.EqualTo(1));
        Assert.That(tokens[0].Kind, Is.EqualTo(TokenKind.End));
    }

    [Test]
    public void PositionTracking()
    {
        var tokens = Tokenize("Name eq 'foo'");
        Assert.That(tokens[0].Position, Is.EqualTo(0));  // Name
        Assert.That(tokens[1].Position, Is.EqualTo(5));  // eq
        Assert.That(tokens[2].Position, Is.EqualTo(8));  // 'foo'
    }
}
