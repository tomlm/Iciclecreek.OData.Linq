using Iciclecreek.OData.Linq.Tests.Models;

namespace Iciclecreek.OData.Linq.Tests;

public class FilterTests
{
    private static readonly List<TestPerson> People =
    [
        new() { Name = "Alice", Age = 30, Salary = 75000m, IsActive = true, Email = "alice@test.com",
                BirthDate = new DateTimeOffset(1994, 3, 15, 0, 0, 0, TimeSpan.Zero),
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111") },
        new() { Name = "Bob", Age = 25, Salary = 50000m, IsActive = false, Email = null,
                BirthDate = new DateTimeOffset(1999, 7, 20, 0, 0, 0, TimeSpan.Zero),
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222") },
        new() { Name = "Charlie", Age = 35, Salary = 90000m, IsActive = true, Email = "charlie@test.com",
                BirthDate = new DateTimeOffset(1989, 12, 1, 0, 0, 0, TimeSpan.Zero),
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333") },
        new() { Name = "Diana", Age = 28, Salary = 60000m, IsActive = true, Email = "diana@test.com",
                BirthDate = null,
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444") },
    ];

    private IQueryable<TestPerson> Query => People.AsQueryable();

    [Test]
    public void StringEquality()
    {
        var result = Query.OData().Filter("Name eq 'Alice'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void StringNotEqual()
    {
        var result = Query.OData().Filter("Name ne 'Alice'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(3));
        Assert.That(result.All(p => p.Name != "Alice"), Is.True);
    }

    [Test]
    public void IntegerGreaterThan()
    {
        var result = Query.OData().Filter("Age gt 28").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Alice(30), Charlie(35)
    }

    [Test]
    public void IntegerGreaterThanOrEqual()
    {
        var result = Query.OData().Filter("Age ge 30").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Alice(30), Charlie(35)
    }

    [Test]
    public void IntegerLessThan()
    {
        var result = Query.OData().Filter("Age lt 28").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1)); // Bob(25)
    }

    [Test]
    public void IntegerLessThanOrEqual()
    {
        var result = Query.OData().Filter("Age le 28").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Bob(25), Diana(28)
    }

    [Test]
    public void DecimalComparison()
    {
        var result = Query.OData().Filter("Salary gt 60000").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Alice(75000), Charlie(90000)
    }

    [Test]
    public void BooleanEquality()
    {
        var result = Query.OData().Filter("IsActive eq true").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(3)); // Alice, Charlie, Diana
    }

    [Test]
    public void BooleanFalse()
    {
        var result = Query.OData().Filter("IsActive eq false").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1)); // Bob
    }

    [Test]
    public void NullEquality()
    {
        var result = Query.OData().Filter("Email eq null").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1)); // Bob
    }

    [Test]
    public void NullNotEqual()
    {
        var result = Query.OData().Filter("Email ne null").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(3));
    }

    [Test]
    public void DateTimeOffsetComparison()
    {
        var result = Query.OData().Filter("BirthDate gt 1995-01-01T00:00:00Z").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1)); // Bob(1999)
    }

    [Test]
    public void GuidEquality()
    {
        var result = Query.OData().Filter("Id eq guid'11111111-1111-1111-1111-111111111111'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Alice"));
    }

    [Test]
    public void LogicalAnd()
    {
        var result = Query.OData().Filter("Age gt 25 and IsActive eq true").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(3)); // Alice(30), Charlie(35), Diana(28)
    }

    [Test]
    public void LogicalOr()
    {
        var result = Query.OData().Filter("Name eq 'Alice' or Name eq 'Bob'").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public void PrecedenceAndBindsTighter()
    {
        // "Alice or (Age > 30 and Active)" = Alice + Charlie
        var result = Query.OData().Filter("Name eq 'Alice' or Age gt 30 and IsActive eq true").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Alice, Charlie
    }

    [Test]
    public void ParenthesesOverridePrecedence()
    {
        // "(Alice or Age > 30) and Active" = Alice + Charlie (both active)
        var result = Query.OData().Filter("(Name eq 'Alice' or Age gt 30) and IsActive eq true").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Alice, Charlie
    }

    [Test]
    public void NotOperator()
    {
        var result = Query.OData().Filter("not (Age gt 28)").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Bob(25), Diana(28)
    }

    [Test]
    public void InOperator()
    {
        var result = Query.OData().Filter("Name in ('Alice', 'Charlie')").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result.Select(p => p.Name), Is.EquivalentTo(new[] { "Alice", "Charlie" }));
    }

    [Test]
    public void InOperatorWithIntegers()
    {
        var result = Query.OData().Filter("Age in (25, 35)").ToQueryable().ToList();
        Assert.That(result, Has.Count.EqualTo(2)); // Bob(25), Charlie(35)
    }
}
