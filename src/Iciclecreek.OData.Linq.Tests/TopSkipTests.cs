using Iciclecreek.OData.Linq.Tests.Models;

namespace Iciclecreek.OData.Linq.Tests;

public class TopSkipTests
{
    private static readonly List<TestPerson> People =
    [
        new() { Name = "Alice", Age = 30 },
        new() { Name = "Bob", Age = 25 },
        new() { Name = "Charlie", Age = 35 },
        new() { Name = "Diana", Age = 28 },
        new() { Name = "Eve", Age = 22 },
    ];

    private IQueryable<TestPerson> Query => People.AsQueryable();

    [Test]
    public void TopLimitsResults()
    {
        var result = Query.OData().Top(3).ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(3));
    }

    [Test]
    public void SkipSkipsResults()
    {
        var result = Query.OData().Skip(2).ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(3));
        Assert.That(result[0].Name, Is.EqualTo("Charlie"));
    }

    [Test]
    public void TopAndSkipCombined()
    {
        var result = Query.OData().Skip(1).Top(2).ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[0].Name, Is.EqualTo("Bob"));
        Assert.That(result[1].Name, Is.EqualTo("Charlie"));
    }

    [Test]
    public void TopZeroReturnsEmpty()
    {
        var result = Query.OData().Top(0).ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(0));
    }

    [Test]
    public void SkipAllReturnsEmpty()
    {
        var result = Query.OData().Skip(10).ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(0));
    }
}
