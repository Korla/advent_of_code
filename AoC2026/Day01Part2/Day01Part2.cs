using Utils;

namespace AoC2026.Day01Part2;

public class Day01Part2
{
    private int Run(IEnumerable<string> data)
    {
        return data
            .GroupBy(int.Parse)
            .OrderBy(r => r.Count())
            .Take(3)
            .Select(g => g.Key)
            .Multiply();
    }

    private class Day01Part2Tests
    {
        [Test]
        public void TestData()
        {
            var data = File.ReadAllLines("Day01Part2/testdata.txt");
            var sut = new Day01Part2();
            Assert.That(sut.Run(data), Is.EqualTo(193050));
        }

        [Test]
        public void Data()
        {
            var data = File.ReadAllLines("Day01Part2/data.txt");
            var sut = new Day01Part2();
            Assert.That(sut.Run(data), Is.EqualTo(21901376));
        }
    }
}