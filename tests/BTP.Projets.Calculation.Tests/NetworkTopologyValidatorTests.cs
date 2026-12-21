using BTP.Projets.Calculation;
using Xunit;

namespace BTP.Projets.Calculation.Tests;

public sealed class NetworkTopologyValidatorTests
{
    private static readonly PipeProperties Pipe = new(100.0, 0.1, 0.00002);

    [Fact]
    public void AcceptsSingleSegmentNetwork()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 100.0), new("B", 95.0)],
            [new("AB", "A", "B", Pipe)]));

        Assert.True(result.IsValid);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void AcceptsBranchedTree()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 100), new("B", 95), new("C", 90), new("D", 92)],
            [
                new("AB", "A", "B", Pipe),
                new("BC", "B", "C", Pipe),
                new("BD", "B", "D", Pipe)
            ]));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void RejectsCycle()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 0), new("B", 0), new("C", 0)],
            [
                new("AB", "A", "B", Pipe),
                new("BC", "B", "C", Pipe),
                new("CA", "C", "A", Pipe)
            ]));

        Assert.Contains(result.Issues, issue => issue.Code == "NET014");
    }

    [Fact]
    public void RejectsIsolatedNode()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 0), new("B", 0), new("C", 0)],
            [new("AB", "A", "B", Pipe)]));

        Assert.Contains(result.Issues, issue => issue.Code == "NET015");
        Assert.Contains(result.Issues, issue => issue.Code == "NET016");
    }

    [Fact]
    public void RejectsUnknownSegmentEndpoint()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 0), new("B", 0)],
            [new("AB", "A", "UNKNOWN", Pipe)]));

        Assert.Contains(result.Issues, issue => issue.Code == "NET010");
    }

    [Fact]
    public void RejectsDuplicateNodeIdentifiers()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 0), new("A", 1)],
            []));

        Assert.Contains(result.Issues, issue => issue.Code == "NET005");
    }

    [Fact]
    public void RejectsDuplicateSegmentIdentifiers()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 0), new("B", 0), new("C", 0)],
            [
                new("S", "A", "B", Pipe),
                new("S", "B", "C", Pipe)
            ]));

        Assert.Contains(result.Issues, issue => issue.Code == "NET008");
    }

    [Fact]
    public void RejectsParallelSegmentsBetweenSameNodes()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 0), new("B", 0)],
            [
                new("AB1", "A", "B", Pipe),
                new("AB2", "B", "A", Pipe)
            ]));

        Assert.Contains(result.Issues, issue => issue.Code == "NET013");
    }

    [Fact]
    public void RejectsEmptyNetwork()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel([], []));

        Assert.False(result.IsValid);
        Assert.Contains(result.Issues, issue => issue.Code == "NET001");
    }

    [Fact]
    public void RejectsSelfLoop()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", 0)],
            [new("AA", "A", "A", Pipe)]));

        Assert.Contains(result.Issues, issue => issue.Code == "NET012");
    }

    [Fact]
    public void RejectsNonFiniteElevation()
    {
        var result = NetworkTopologyValidator.Validate(new NetworkModel(
            [new("A", double.NaN), new("B", 0)],
            [new("AB", "A", "B", Pipe)]));

        Assert.Contains(result.Issues, issue => issue.Code == "NET004");
    }
}
