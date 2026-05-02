using Iciclecreek.OData.Linq.Tests.Models;

namespace Iciclecreek.OData.Linq.Tests;

public class SelectTests
{
    private static readonly List<TestPerson> People =
    [
        new() { Name = "Alice", Age = 30, Salary = 75000m, IsActive = true, Email = "alice@test.com" },
        new() { Name = "Bob", Age = 25, Salary = 50000m, IsActive = false, Email = "bob@test.com" },
    ];

    private IQueryable<TestPerson> Query => People.AsQueryable();

    [Test]
    public void SelectSingleProperty()
    {
        var result = Query.OData().Select("Name").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[0].Age, Is.EqualTo(0)); // default value
        Assert.That(result[0].Email, Is.Null);       // default value
    }

    [Test]
    public void SelectMultipleProperties()
    {
        var result = Query.OData().Select("Name, Age").ToQueryable().ToList();
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[0].Age, Is.EqualTo(30));
        Assert.That(result[0].Salary, Is.EqualTo(0)); // not selected
        Assert.That(result[0].IsActive, Is.False);      // not selected, default
    }

    [Test]
    public void SelectIsCaseInsensitive()
    {
        var result = Query.OData().Select("name, age").ToQueryable().ToList();
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[0].Age, Is.EqualTo(30));
    }

    [Test]
    public void SelectUnknownPropertyThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            Query.OData().Select("NonExistent").ToQueryable().ToList());
    }

    [Test]
    public void SelectPreservesCount()
    {
        var result = Query.OData().Select("Name").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2));
    }
}
