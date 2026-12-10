using Utils;

namespace AoC2026.Day10Part1;

public static class Day10Part1
{
    record Location(char type, int i);

    private static long Run(List<string> rows)
    {
        var temp = 0;
        var regions = BuildRegions();
        long total = 1;
        foreach (var region in regions)
        {
            var regionTotal = 0;
            var grid = new Dictionary<Location, List<Location>>();
            var snowmen = new List<Location>();
            for (var i = 0; i < region.locations.Count; i++)
            {
                var s = region.size;
                // if (i % s == 0) Console.WriteLine();
                // Console.Write(region.locations[i].type);
                var neighbors = new List<Location>();
                if (i - s >= 0) neighbors.Add(region.locations[i - s]);
                if (i - 1 >= 0) neighbors.Add(region.locations[i - 1]);
                if (i + s < region.locations.Count) neighbors.Add(region.locations[i + s]);
                if (i + 1 < region.locations.Count) neighbors.Add(region.locations[i + 1]);

                var location = region.locations[i];
                grid.Add(location, neighbors);
                if (location.type == '@') snowmen.Add(location);
            }

            var dijkstra = new Dijkstra<Location>
            {
                neighbors = location => grid[location],
                target = location => location.type == 'S',
                valid = location => location.type != '#',
                weight = _ => 1
            };
            foreach (var snowman in snowmen)
            {
                var compute = dijkstra.Compute(snowman);
                regionTotal += compute;
            }

            total *= regionTotal;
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

    private class Day10Part1Tests
    {
        [TestCase("Day10Part1/testdata.txt", 48384)]
        [TestCase("Day10Part1/data.txt", -1)]
        public void Test(string file, long expected)
        {
            Assert.That(Run(File.ReadAllLines(file).ToList()), Is.EqualTo(expected));
        }
    }
}