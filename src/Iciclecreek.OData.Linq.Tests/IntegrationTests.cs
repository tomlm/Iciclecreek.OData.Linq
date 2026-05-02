using Iciclecreek.OData.Linq.Tests.Models;

namespace Iciclecreek.OData.Linq.Tests;

public class IntegrationTests
{
    private static readonly List<TestPerson> People =
    [
        new() { Name = "Alice", Age = 30, Salary = 75000m, IsActive = true, Email = "alice@test.com" },
        new() { Name = "Bob", Age = 25, Salary = 50000m, IsActive = false, Email = "bob@test.com" },
        new() { Name = "Charlie", Age = 35, Salary = 90000m, IsActive = true, Email = "charlie@test.com" },
        new() { Name = "Diana", Age = 28, Salary = 60000m, IsActive = true, Email = "diana@test.com" },
        new() { Name = "Eve", Age = 22, Salary = 45000m, IsActive = false, Email = "eve@test.com" },
    ];

    private IQueryable<TestPerson> Query => People.AsQueryable();

    [Test]
    public void FilterAndOrderBy()
    {
        var result = Query.OData()
            .Filter("IsActive eq true")
            .OrderBy("Age desc")
            .ToQueryable()
            .ToList();

        Assert.That(result, Has.Count.EqualTo(3));
        Assert.That(result[0].Name, Is.EqualTo("Charlie")); // 35
        Assert.That(result[1].Name, Is.EqualTo("Alice"));    // 30
        Assert.That(result[2].Name, Is.EqualTo("Diana"));    // 28
    }

    [Test]
    public void FilterOrderByAndTopSkip()
    {
        var result = Query.OData()
            .Filter("IsActive eq true")
            .OrderBy("Age desc")
            .Skip(1)
            .Top(1)
            .ToQueryable()
            .ToList();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice")); // second oldest active
    }

    [Test]
    public void FilterOrderByAndSelect()
    {
        var result = Query.OData()
            .Filter("Salary gt 50000")
            .OrderBy("Name asc")
            .Select("Name, Salary")
            .ToQueryable()
            .ToList();

        Assert.That(result, Has.Count.EqualTo(3)); // Alice, Charlie, Diana
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[0].Salary, Is.EqualTo(75000m));
        Assert.That(result[0].Age, Is.EqualTo(0)); // not selected
    }

    [Test]
    public void FullPipeline()
    {
        var result = Query.OData()
            .Filter("Age ge 25")
            .OrderBy("Salary desc")
            .Skip(1)
            .Top(2)
            .Select("Name, Salary")
            .ToQueryable()
            .ToList();

        // Filtered: Alice(30,75k), Bob(25,50k), Charlie(35,90k), Diana(28,60k) — Eve excluded (22)
        // Ordered by Salary desc: Charlie(90k), Alice(75k), Diana(60k), Bob(50k)
        // Skip 1: Alice(75k), Diana(60k), Bob(50k)
        // Top 2: Alice(75k), Diana(60k)
        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
        Assert.That(result[0].Salary, Is.EqualTo(75000m));
        Assert.That(result[1].Name, Is.EqualTo("Diana"));
        Assert.That(result[1].Salary, Is.EqualTo(60000m));
        Assert.That(result[0].Age, Is.EqualTo(0)); // not selected
    }

    [Test]
    public void NoOperationsReturnsOriginal()
    {
        var result = Query.OData().ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(5));
    }

    [Test]
    public void ComplexFilter()
    {
        var result = Query.OData()
            .Filter("(Name eq 'Alice' or Name eq 'Bob') and Salary gt 40000")
            .ToQueryable()
            .ToList();

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public void FilterWithStringFunction()
    {
        var result = Query.OData()
            .Filter("contains(Email, 'test.com') and Age gt 25")
            .OrderBy("Name")
            .ToQueryable()
            .ToList();

        Assert.That(result, Has.Count.EqualTo(3)); // Alice, Charlie, Diana
    }
}
