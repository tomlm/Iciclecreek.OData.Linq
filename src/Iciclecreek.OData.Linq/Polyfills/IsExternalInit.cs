// Polyfill for netstandard2.1 — enables record types and init-only properties.
// This type is defined in the runtime for .NET 5+ but must be provided manually
// when targeting older frameworks with LangVersion=latest.

#if !NET5_0_OR_GREATER
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
#endif
