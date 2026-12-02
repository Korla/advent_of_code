namespace AoC2026.Day02Part2;

public class Day02Part2
{
    private record Aggregate(char pos, int distance);

    private int Run(IEnumerable<string> data)
    {
        const string repeating = "roygbv";
        const string orderBy = "oygbvr";
        var map = new Dictionary<(char start, char end), int>();
        for (var start = 0; start < 6; start++)
        {
            for (var end = 0; end < 6; end++)
            {
                map[(repeating[start], repeating[end])] = end == start ? 6 : (end - start + 6) % 6;
            }
        }

        return data
            .First()
            .OrderByDescending(orderBy.IndexOf)
            .Aggregate(new Aggregate('r', 0), (prev, curr) => new Aggregate(curr, prev.distance + map[(prev.pos, curr)]))
            .distance;
    }

    private class Day02Part2Tests
    {
        [TestCase("vrvbvg", 33)]
        [TestCase("groovyyoyo", 55)]
        [TestCase("roygbvroygbvroygbv", 103)]
        public void TestData(string data, int expected)
        {
            var sut = new Day02Part2();
            Assert.That(sut.Run([data]), Is.EqualTo(expected));
        }

        [Test]
        public void Data()
        {
            var data = File.ReadAllLines("Day02Part2/data.txt");
            var sut = new Day02Part2();
            Assert.That(sut.Run(data), Is.EqualTo(6031));
        }
    }
}