using Utils;

namespace AoC2026.Day01Part1;

public class Day01Part1
{
    private int Run(IEnumerable<string> data)
    {
        return data
            .GroupBy(int.Parse)
            .OrderByDescending(r => r.Count())
            .Take(3)
            .Select(g => g.Key)
            .Multiply();
    }

    private class Day01Part1Tests
    {
        [Test]
        public void TestData()
        {
            var data = File.ReadAllLines("Day01Part1/testdata.txt");
            var sut = new Day01Part1();
            Assert.That(sut.Run(data), Is.EqualTo(186276));
        }

        [Test]
        public void Data()
        {
            var data = File.ReadAllLines("Day01Part1/data.txt");
            var sut = new Day01Part1();
            Assert.That(sut.Run(data), Is.EqualTo(52416072));
        }
    }
}