using Iciclecreek.OData.Linq.Tests.Models;

namespace Iciclecreek.OData.Linq.Tests;

public class StringFunctionTests
{
    private static readonly List<TestPerson> People =
    [
        new() { Name = "Alice", Email = "alice@test.com" },
        new() { Name = "Bob", Email = "bob@example.org" },
        new() { Name = "Charlie", Email = null },
        new() { Name = "  Diana  ", Email = "diana@test.com" },
    ];

    private IQueryable<TestPerson> Query => People.AsQueryable();

    [Test]
    public void Contains()
    {
        var result = Query.OData().Filter("contains(Name, 'li')").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Alice, Charlie
    }

    [Test]
    public void StartsWith()
    {
        var result = Query.OData().Filter("startswith(Name, 'Al')").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void EndsWith()
    {
        var result = Query.OData().Filter("endswith(Name, 'ob')").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Bob"));
    }

    [Test]
    public void ToLower()
    {
        var result = Query.OData().Filter("tolower(Name) eq 'alice'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void ToUpper()
    {
        var result = Query.OData().Filter("toupper(Name) eq 'BOB'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Bob"));
    }

    [Test]
    public void Trim()
    {
        var result = Query.OData().Filter("trim(Name) eq 'Diana'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
    }

    [Test]
    public void Length()
    {
        var result = Query.OData().Filter("length(Name) eq 3").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Bob"));
    }

    [Test]
    public void IndexOf()
    {
        var result = Query.OData().Filter("indexof(Name, 'li') eq 1").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void SubstringTwoArgs()
    {
        var result = Query.OData().Filter("substring(Name, 0, 3) eq 'Ali'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void SubstringOneArg()
    {
        var result = Query.OData().Filter("substring(Name, 1) eq 'lice'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void Concat()
    {
        var result = Query.OData().Filter("concat(Name, '!') eq 'Bob!'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Bob"));
    }

    [Test]
    public void ContainsInComparison()
    {
        var result = Query.OData().Filter("contains(Name, 'ob') eq true").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Bob"));
    }

    [Test]
    public void FunctionWithLogicalOperators()
    {
        var result = Query.OData().Filter("startswith(Name, 'A') or startswith(Name, 'B')").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2));
    }
}
