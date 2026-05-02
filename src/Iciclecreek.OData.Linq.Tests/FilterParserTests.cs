using Iciclecreek.OData.Linq.Ast;
using Iciclecreek.OData.Linq.Parser;
using Iciclecreek.OData.Linq.Tokenizer;

namespace Iciclecreek.OData.Linq.Tests;

public class FilterParserTests
{
    private static ODataNode Parse(string filter)
    {
        var tokens = new ODataTokenizer(filter).Tokenize();
        return new ODataFilterParser(tokens).Parse();
    }

    [Test]
    public void SimpleEquality()
    {
        var node = Parse("Name eq 'foo'");
        Assert.That(node, Is.InstanceOf<BinaryOperatorNode>());
        var bin = (BinaryOperatorNode)node;
        Assert.That(bin.Operator, Is.EqualTo("eq"));
        Assert.That(bin.Left, Is.InstanceOf<PropertyNode>());
        Assert.That(((PropertyNode)bin.Left).Name, Is.EqualTo("Name"));
        Assert.That(bin.Right, Is.InstanceOf<ConstantNode>());
        Assert.That(((ConstantNode)bin.Right).Value, Is.EqualTo("foo"));
    }

    [Test]
    public void AndExpression()
    {
        var node = Parse("Name eq 'foo' and Age gt 21");
        Assert.That(node, Is.InstanceOf<LogicalNode>());
        var log = (LogicalNode)node;
        Assert.That(log.Operator, Is.EqualTo("and"));
        Assert.That(log.Left, Is.InstanceOf<BinaryOperatorNode>());
        Assert.That(log.Right, Is.InstanceOf<BinaryOperatorNode>());
    }

    [Test]
    public void OrExpression()
    {
        var node = Parse("Name eq 'a' or Name eq 'b'");
        Assert.That(node, Is.InstanceOf<LogicalNode>());
        Assert.That(((LogicalNode)node).Operator, Is.EqualTo("or"));
    }

    [Test]
    public void AndBindsTighterThanOr()
    {
        // "A or B and C" should parse as "A or (B and C)"
        var node = Parse("Name eq 'a' or Age gt 21 and IsActive eq true");
        Assert.That(node, Is.InstanceOf<LogicalNode>());
        var or = (LogicalNode)node;
        Assert.That(or.Operator, Is.EqualTo("or"));
        Assert.That(or.Left, Is.InstanceOf<BinaryOperatorNode>()); // Name eq 'a'
        Assert.That(or.Right, Is.InstanceOf<LogicalNode>());       // Age gt 21 and IsActive eq true
        Assert.That(((LogicalNode)or.Right).Operator, Is.EqualTo("and"));
    }

    [Test]
    public void ParenthesesOverridePrecedence()
    {
        // "(A or B) and C"
        var node = Parse("(Name eq 'a' or Name eq 'b') and IsActive eq true");
        Assert.That(node, Is.InstanceOf<LogicalNode>());
        var and = (LogicalNode)node;
        Assert.That(and.Operator, Is.EqualTo("and"));
        Assert.That(and.Left, Is.InstanceOf<LogicalNode>());       // (Name eq 'a' or Name eq 'b')
        Assert.That(and.Right, Is.InstanceOf<BinaryOperatorNode>()); // IsActive eq true
    }

    [Test]
    public void NotExpression()
    {
        var node = Parse("not Name eq 'foo'");
        Assert.That(node, Is.InstanceOf<NotNode>());
        Assert.That(((NotNode)node).Operand, Is.InstanceOf<BinaryOperatorNode>());
    }

    [Test]
    public void NotWithParentheses()
    {
        var node = Parse("not (Age gt 21)");
        Assert.That(node, Is.InstanceOf<NotNode>());
    }

    [Test]
    public void FunctionCall()
    {
        var node = Parse("contains(Name, 'foo')");
        Assert.That(node, Is.InstanceOf<FunctionCallNode>());
        var func = (FunctionCallNode)node;
        Assert.That(func.FunctionName, Is.EqualTo("contains"));
        Assert.That(func.Arguments.Count, Is.EqualTo(2));
    }

    [Test]
    public void FunctionCallInComparison()
    {
        var node = Parse("tolower(Name) eq 'foo'");
        Assert.That(node, Is.InstanceOf<BinaryOperatorNode>());
        var bin = (BinaryOperatorNode)node;
        Assert.That(bin.Left, Is.InstanceOf<FunctionCallNode>());
    }

    [Test]
    public void InOperator()
    {
        var node = Parse("Name in ('a', 'b', 'c')");
        Assert.That(node, Is.InstanceOf<InNode>());
        var inNode = (InNode)node;
        Assert.That(inNode.Left, Is.InstanceOf<PropertyNode>());
        Assert.That(inNode.Values.Count, Is.EqualTo(3));
    }

    [Test]
    public void NullComparison()
    {
        var node = Parse("Email eq null");
        Assert.That(node, Is.InstanceOf<BinaryOperatorNode>());
        var bin = (BinaryOperatorNode)node;
        Assert.That(bin.Right, Is.InstanceOf<ConstantNode>());
        Assert.That(((ConstantNode)bin.Right).Value, Is.Null);
    }

    [Test]
    public void BooleanLiteral()
    {
        var node = Parse("IsActive eq true");
        var bin = (BinaryOperatorNode)node;
        var constant = (ConstantNode)bin.Right;
        Assert.That(constant.Value, Is.EqualTo(true));
        Assert.That(constant.ClrType, Is.EqualTo(typeof(bool)));
    }

    [Test]
    public void UnexpectedTokenThrows()
    {
        Assert.Throws<ODataParseException>(() => Parse("Name eq 'foo' blah"));
    }
}
