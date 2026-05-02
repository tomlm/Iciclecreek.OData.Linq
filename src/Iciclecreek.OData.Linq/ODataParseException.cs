namespace Iciclecreek.OData.Linq;

/// <summary>
/// Exception thrown when an OData query string cannot be parsed.
/// </summary>
public sealed class ODataParseException : FormatException
{
    /// <summary>
    /// The zero-based character position in the input where the error occurred.
    /// </summary>
    public int Position { get; }

    /// <summary>
    /// The text of the token that caused the error, if available.
    /// </summary>
    public string? TokenText { get; }

    public ODataParseException(string message)
        : base(message)
    {
        Position = -1;
    }

    public ODataParseException(string message, int position)
        : base(message)
    {
        Position = position;
    }

    public ODataParseException(string message, int position, string? tokenText)
        : base(message)
    {
        Position = position;
        TokenText = tokenText;
    }
}
