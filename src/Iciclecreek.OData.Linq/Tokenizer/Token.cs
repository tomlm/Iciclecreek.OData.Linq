namespace Iciclecreek.OData.Linq.Tokenizer;

/// <summary>
/// A single token produced by the OData tokenizer.
/// </summary>
public readonly record struct Token(TokenKind Kind, string Text, int Position);
