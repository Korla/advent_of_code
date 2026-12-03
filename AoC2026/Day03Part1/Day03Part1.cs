namespace AoC2026.Day03Part1;

public class Day03Part1
{
    private int Run(IEnumerable<string> data)
    {
        var forest = data.ToList();
        var count = 0;
        for (var y = 0; y < forest.Count; y++)
        {
            for (var x = 0; x < forest.First().Length; x++)
            {
                if (forest[y][x] == '#')
                {
                    CountSquares(x, y);
                }
            }
        }

        return count;

        void CountSquares(int x, int y)
        {
            var delta = 0;
            while (true)
            {
                delta += 1;
                if (x + delta >= forest.First().Length || y + delta >= forest.Count) return;
                if (forest[y + delta][x] == '#' && forest[y][x + delta] == '#' &&
                    forest[y + delta][x + delta] == '#') count++;
            }
        }
    }

    private class Day03Part1Tests
    {
        [Test]
        public void TestData()
        {
            var data = File.ReadAllLines("Day03Part1/testdata.txt");
            var sut = new Day03Part1();
            Assert.That(sut.Run(data), Is.EqualTo(5));
        }

        [Test]
        public void Data()
        {
            var data = File.ReadAllLines("Day03Part1/data.txt");
            var sut = new Day03Part1();
            Assert.That(sut.Run(data), Is.EqualTo(387));
        }
    }
}