using Iciclecreek.OData.Linq.Tests.Models;

namespace Iciclecreek.OData.Linq.Tests;

public class OrderByTests
{
    private static readonly List<TestPerson> People =
    [
        new() { Name = "Charlie", Age = 35 },
        new() { Name = "Alice", Age = 30 },
        new() { Name = "Bob", Age = 25 },
        new() { Name = "Alice", Age = 28 },
    ];

    private IQueryable<TestPerson> Query => People.AsQueryable();

    [Test]
    public void OrderByAscending()
    {
        var result = Query.OData().OrderBy("Name asc").ToQueryable().ToList();
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[^1].Name, Is.EqualTo("Charlie"));
    }

    [Test]
    public void OrderByDescending()
    {
        var result = Query.OData().OrderBy("Age desc").ToQueryable().ToList();
        Assert.That(result[0].Age, Is.EqualTo(35));
        Assert.That(result[^1].Age, Is.EqualTo(25));
    }

    [Test]
    public void OrderByDefaultAscending()
    {
        var result = Query.OData().OrderBy("Name").ToQueryable().ToList();
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void OrderByMultipleProperties()
    {
        var result = Query.OData().OrderBy("Name asc, Age desc").ToQueryable().ToList();
        // Two Alices: Age 30 then 28 (desc within same name)
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[0].Age, Is.EqualTo(30));
        Assert.That(result[1].Name, Is.EqualTo("Alice"));
        Assert.That(result[1].Age, Is.EqualTo(28));
        Assert.That(result[2].Name, Is.EqualTo("Bob"));
        Assert.That(result[3].Name, Is.EqualTo("Charlie"));
    }

    [Test]
    public void OrderByUnknownPropertyThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            Query.OData().OrderBy("NonExistent").ToQueryable().ToList());
    }
}
