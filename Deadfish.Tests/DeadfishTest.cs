namespace Deadfish.Tests;

using Deadfish.Logic;

public class DeadfishTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void OnlyOutput_Returns0()
    {
        var actual = Deadfish.Parse("o");
        Assert.That(actual, Is.EqualTo([ 0 ]));
    }

    [Test]
    public void IncrementOnce_BeforeOutput_Returns1()
    {
        var actual = Deadfish.Parse("io");
        Assert.That(actual, Is.EqualTo([ 1 ]));
    }

    [Test]
    public void IncrementTwice_BeforeOutput_Returns2()
    {
        var actual = Deadfish.Parse("iio");
        Assert.That(actual, Is.EqualTo([ 2 ]));
    }
}
