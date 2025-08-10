using NUnit.Framework;
using TimeParseTimeSave;

namespace TimeParseTimeSave.Test;
public class Tests
{
    [TestCase(0, 0, 0, "0:0:0")]
    [TestCase(1, 1, 1, "1:1:1")]
    [TestCase(2, 2, 2, "2:2:2")]
    public void TimeParseCorrect(int h, int m, int s, string expected)
    {
        var actual = new Time(h, m, s);
        Assert.IsTrue(actual.ToString() == expected, $"Method does not work properly. Returned {actual} (Expected: {expected})");
    }
    [TestCase(1, 0, 0, 1, 0, 0, "2:0:0")]
    [TestCase(0, 30, 0, 0, 45, 0, "1:15:0")]
    [TestCase(0, 0, 30, 0, 0, 30, "0:1:0")]
    public void TimeAddTimeCorrect(int h1, int m1, int s1, int h2, int m2, int s2, string expected)
    {
        var t1 = new Time(h1, m1, s1);
        var t2 = new Time(h2, m2, s2);
        var actual = t1.AddTime(t2);
        Assert.IsTrue(actual.ToString() == expected, $"Method does not work properly. Returned {actual} (Expected: {expected})");
    }
    [TestCase(1, 0, 0, 2, 0, 0, "3:0:0")]
    [TestCase(3, 0, 0, 4, 0, 0, "7:0:0")]
    [TestCase(2, 0, 0, 2, 0, 0, "4:0:0")]
    public void TimeAddHoursCorrect(int h1, int m1, int s1, int h2, int m2, int s2, string expected)
    {
        var t1 = new Time(h1, m1, s1);
        var t2 = new Time(h2, m2, s2);
        var actual = t1.AddHours(t2);
        Assert.IsTrue(actual.ToString() == expected, $"Method does not work properly. Returned {actual} (Expected: {expected})");
    }
}