using Utils;

namespace AoC2026.Day10Part2;

public static class Day10Part2
{
    private record Location(char type, int i);

    private record State(Location[] snowmen)
    {
        public virtual bool Equals(State? other) =>
            other is not null && snowmen.SequenceEqual(other.snowmen);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            foreach (var snowman in snowmen)
                hash.Add(snowman);
            return hash.ToHashCode();
        }
    }

    private static long Run(List<string> rows)
    {
        var regions = BuildRegions();
        long total = 1;
        foreach (var region in regions)
        {
            var grid = new Dictionary<Location, Dictionary<Vector, Location>>();
            var snowmen = new List<Location>();
            for (var i = 0; i < region.locations.Count; i++)
            {
                var s = region.size;
                // if (i % s == 0) Console.WriteLine();
                // Console.Write(region.locations[i].type);
                var location = region.locations[i];
                var neighbors = new Dictionary<Vector, Location>
                {
                    { Vector.Up, i - s >= 0 && region.locations[i - s].type != '#' ? region.locations[i - s] : location },
                    { Vector.Left, i - 1 >= 0 && region.locations[i - 1].type != '#' ? region.locations[i - 1] : location },
                    { Vector.Down, i + s < region.locations.Count && region.locations[i + s].type != '#' ? region.locations[i + s] : location },
                    { Vector.Right, i + 1 < region.locations.Count && region.locations[i + 1].type != '#' ? region.locations[i + 1] : location }
                };

                grid.Add(location, neighbors);
                if (location.type == '@') snowmen.Add(location);
            }
            var state = new State(snowmen.ToArray());

            var bfs = new Bfs<State>
            {
                neighbors = state =>
                    Vector.CardinalDirections
                        .Select(direction => new State(state.snowmen.Select(snowman => grid[snowman][direction]).ToArray())),
                target = location => location.snowmen.All(s => s.type == 'S'),
                valid = _ => true
            };

            total *= bfs.Compute(state);
        }

        return total;

        List<(List<Location> locations, int size)> BuildRegions()
        {
            var i = 0;
            var grids = new List<(List<Location> locations, int size)>();
            (List<Location> locations, int Length)? current = ([], rows.First().Length);
            foreach (var row in rows)
            {
                if (row.Length == 0)
                {
                    grids.Add(current ?? throw new InvalidOperationException());
                    current = null;
                    continue;
                }

                current ??= ([], row.Length);

                foreach (var c in row)
                {
                    current.Value.locations.Add(new Location(c, i++));
                }
            }
            grids.Add(current ?? throw new InvalidOperationException());
            return grids;
        }
    }

    private class Day10Part2Tests
    {
        [Explicit]
        [TestCase("Day10Part2/data.txt", 594958000)]
        public void Test(string file, long expected)
        {
            Assert.That(Run(File.ReadAllLines(file).ToList()), Is.EqualTo(expected));
        }
    }
}