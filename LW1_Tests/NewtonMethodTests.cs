using MathMethods;
using System.Transactions;

namespace LW1_Tests;

[TestClass]
public class NewtonMethodTests
{
    [TestMethod]
    public void TwoRootsInInterval()
    {
        QuardaticEquation qe = new QuardaticEquation(1, 2.5, 1.5);

        (double?, double?) rootsByNewtonMethod = NewtonMethod.FindRoots(qe, -5, 5);
        (double?, double?) roots = qe.FindRoots();

        Assert.AreEqual(roots, rootsByNewtonMethod);
    }

    [TestMethod]
    public void MultipleRootInInterval()
    {
        QuardaticEquation qe = new QuardaticEquation(2.5, 3, 0.9);

        (double?, double?) rootsByNewtonMethod = NewtonMethod.FindRoots(qe, -5, 5);
        (double?, double?) roots = qe.FindRoots();

        Assert.AreEqual(roots, rootsByNewtonMethod);
    }

    [TestMethod]
    public void OneRootInInterval()
    {
        QuardaticEquation qe = new QuardaticEquation(1, 2.5, 1.5);

        (double?, double?) rootsByNewtonMethod = NewtonMethod.FindRoots(qe, -2, -1.3);

        Assert.AreEqual(rootsByNewtonMethod, (-1.5, null));
    }

    [TestMethod]
    public void NoRootsInInterval()
    {
        QuardaticEquation qe = new QuardaticEquation(1, 2.5, 1.5);

        (double?, double?) rootsByNewtonMethod = NewtonMethod.FindRoots(qe, -10, -5);

        Assert.AreEqual((null, null), rootsByNewtonMethod);
    }

    [TestMethod]
    public void NoRoots()
    {
        QuardaticEquation qe = new QuardaticEquation(1.234, 2.345, 3.456);

        (double?, double?) rootsByNewtonMethod = NewtonMethod.FindRoots(qe, -5, 5);

        Assert.AreEqual((null, null), rootsByNewtonMethod);
    }
}
