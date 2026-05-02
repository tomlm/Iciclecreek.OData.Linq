using Iciclecreek.OData.Linq.Tests.Models;

namespace Iciclecreek.OData.Linq.Tests;

public class ErrorTests
{
    private IQueryable<TestPerson> Query => new List<TestPerson>().AsQueryable();

    [Test]
    public void EmptyFilterIsNoOp()
    {
        // Empty/whitespace filter should not throw — just returns unfiltered
        var result = Query.OData().Filter("").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(0));
    }

    [Test]
    public void WhitespaceFilterIsNoOp()
    {
        var result = Query.OData().Filter("   ").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(0));
    }

    [Test]
    public void UnknownPropertyInFilterThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            Query.OData().Filter("NonExistent eq 'foo'").ToQueryable().ToList());
    }

    [Test]
    public void UnclosedParenthesisThrows()
    {
        Assert.Throws<ODataParseException>(() =>
            Query.OData().Filter("(Name eq 'foo'").ToQueryable().ToList());
    }

    [Test]
    public void MalformedExpressionThrows()
    {
        Assert.Throws<ODataParseException>(() =>
            Query.OData().Filter("eq eq eq").ToQueryable().ToList());
    }

    [Test]
    public void EmptyOrderByIsNoOp()
    {
        // Empty orderby is treated as no-op, same as empty filter
        var result = Query.OData().OrderBy("").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(0));
    }

    [Test]
    public void EmptySelectIsNoOp()
    {
        // Empty select is treated as no-op, same as empty filter
        var result = Query.OData().Select("").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(0));
    }

    [Test]
    public void UnknownFunctionThrows()
    {
        Assert.Throws<ODataParseException>(() =>
            Query.OData().Filter("unknownfunc(Name)").ToQueryable().ToList());
    }

    [Test]
    public void WrongArgumentCountThrows()
    {
        Assert.Throws<ODataParseException>(() =>
            Query.OData().Filter("contains(Name)").ToQueryable().ToList());
    }

    [Test]
    public void UnterminatedStringLiteralThrows()
    {
        Assert.Throws<ODataParseException>(() =>
            Query.OData().Filter("Name eq 'unterminated").ToQueryable().ToList());
    }

    [Test]
    public void InvalidGuidThrows()
    {
        Assert.Throws<ODataParseException>(() =>
            Query.OData().Filter("Id eq guid'not-a-guid'").ToQueryable().ToList());
    }
}
