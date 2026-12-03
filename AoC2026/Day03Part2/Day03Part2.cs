using Utils;

namespace AoC2026.Day03Part2;

public class Day03Part2
{
    private int Run(IEnumerable<string> data)
    {
        var forest = data.ToList();
        var trees = new HashSet<Vector>();
        for (var y = 0; y < forest.Count; y++)
        {
            for (var x = 0; x < forest.First().Length; x++)
            {
                if (forest[y][x] == '#')
                {
                    trees.Add(new Vector(x, y));
                }
            }
        }

        return trees
            .SelectMany(tree => trees
                .Where(otherTree => otherTree.X >= tree.X && otherTree.Y >= tree.Y && otherTree != tree)
                .Select(otherTree => GetSquare(tree, otherTree.Subtract(tree))))
            .Distinct()
            .Count(l => l != null);

        string? GetSquare(Vector first, Vector delta)
        {
            var second = first.Add(delta);
            var rotated = delta.Rotate();
            var third = second.Add(rotated);
            var rotated2 = rotated.Rotate();
            var fourth =  third.Add(rotated2);
            var makesSquare = trees.Contains(second) && trees.Contains(third) && trees.Contains(fourth);
            return makesSquare
                ? string.Join(",", new List<Vector> { first, second, third, fourth }.OrderBy(Vector.Origo.ManhattanDistance))
                : null;
        }
    }

    private class Day03Part2Tests
    {
        [Test]
        public void TestData()
        {
            var data = File.ReadAllLines("Day03Part2/testdata.txt");
            var sut = new Day03Part2();
            Assert.That(sut.Run(data), Is.EqualTo(6));
        }

        [Test]
        public void Data()
        {
            var data = File.ReadAllLines("Day03Part2/data.txt");
            var sut = new Day03Part2();
            Assert.That(sut.Run(data), Is.EqualTo(1916));
        }
    }
}