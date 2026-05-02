namespace Iciclecreek.OData.Linq.Tokenizer;

/// <summary>
/// The kind of token produced by the OData tokenizer.
/// </summary>
public enum TokenKind
{
    // Literals
    StringLiteral,
    IntegerLiteral,
    DecimalLiteral,
    BooleanLiteral,
    NullLiteral,
    DateTimeOffsetLiteral,
    GuidLiteral,

    // Identifiers (property names, function names)
    Identifier,

    // Comparison operators
    Eq,
    Ne,
    Gt,
    Ge,
    Lt,
    Le,
    In,

    // Logical operators
    And,
    Or,
    Not,

    // Punctuation
    OpenParen,
    CloseParen,
    Comma,

    // Ordering direction
    Asc,
    Desc,

    // End of input
    End,
}
