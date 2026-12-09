using Utils;

namespace AoC2026.Day09Part1;

public static class Day09Part1
{
    private static long Run(List<string> rows)
    {
        var grid = new  Dictionary<Vector, Vector[]>();
        var xSize = rows.First().Length;
        var ySize = rows.Count;

        for (var y = 0; y < ySize; y++)
        {
            for (var x = 0; x < xSize; x++)
            {
                var c = rows[y][x];
                var vector = new Vector(x, y);
                var element = c switch
                {
                    '#' => [],
                    '.' => Vector.CardinalDirections.Select(vector.Add).ToArray(),
                    '|' => new List<Vector> { Vector.Up, Vector.Down }.Select(vector.Add).ToArray(),
                    '-' => new List<Vector> { Vector.Left, Vector.Right }.Select(vector.Add).ToArray(),
                    'F' => new List<Vector> { Vector.Down, Vector.Right }.Select(vector.Add).ToArray(),
                    '7' => new List<Vector> { Vector.Left, Vector.Down }.Select(vector.Add).ToArray(),
                    'L' => new List<Vector> { Vector.Up, Vector.Right }.Select(vector.Add).ToArray(),
                    'J' => new List<Vector> { Vector.Up, Vector.Left }.Select(vector.Add).ToArray(),
                    _ => throw new Exception("Unsupported character")
                };

                grid.Add(vector, element);
            }
        }

        // grid.Select(g => (g.Key, GetSymbol(g.Key, g.Value))).Print();

        var touched = true;
        while (touched)
        {
            touched = false;
            foreach (var element in grid)
            {
                if (element.Value.Length != 4) continue;
                var possibleNeighbors = Vector.CardinalDirections.Select(direction => element.Key.Add(direction)).ToHashSet();
                var forcedNeighbors = new List<Vector>();
                foreach (var neighbor in possibleNeighbors)
                {
                    var tryGetValue = grid.TryGetValue(neighbor, out var neighborConditions);
                    var neighborConnects = neighborConditions.Contains(element.Key);
                    if (!tryGetValue || !neighborConnects)
                    {
                        possibleNeighbors.Remove(neighbor);
                    }
                    if (tryGetValue && neighborConnects && neighborConditions.Length == 2)
                    {
                        forcedNeighbors.Add(neighbor);
                    }
                }

                if (possibleNeighbors.Count == 2)
                {
                    touched = true;
                    grid[element.Key] = possibleNeighbors.ToArray();
                } 
                else if (forcedNeighbors.Count == 2)
                {
                    touched = true;
                    grid[element.Key] = forcedNeighbors.ToArray();
                } 
            }
        }

        // Console.WriteLine();
        // grid.Select(g => (g.Key, GetSymbol(g.Key, g.Value))).Print();
        return grid.Sum(e => GetWeight(e.Key, e.Value) * (1 + e.Key.X * 1000 + e.Key.Y));

        string GetSymbol(Vector position, Vector[] neighbors)
        {
            if (neighbors.Length == 0) return "#";
            if (neighbors.Length != 2) return ".";
            var directions = neighbors.Select(n => n.Subtract(position)).ToList();
            if(directions.Contains(Vector.Up) && directions.Contains(Vector.Down)) return "|";
            if(directions.Contains(Vector.Left) && directions.Contains(Vector.Right)) return "-";
            if(directions.Contains(Vector.Down) && directions.Contains(Vector.Right)) return "F";
            if(directions.Contains(Vector.Left) && directions.Contains(Vector.Down)) return "7";
            if(directions.Contains(Vector.Up) && directions.Contains(Vector.Right)) return "L";
            if(directions.Contains(Vector.Up) && directions.Contains(Vector.Left)) return "J";
            return ".";
        }
        
        long GetWeight(Vector position, Vector[] neighbors)
        {
            if (neighbors.Length == 0) return 0;
            if (neighbors.Length != 2) return 0;
            var directions = neighbors.Select(n => n.Subtract(position)).ToList();
            if(directions.Contains(Vector.Up) && directions.Contains(Vector.Down)) return 2;
            if(directions.Contains(Vector.Left) && directions.Contains(Vector.Right)) return 3;
            if(directions.Contains(Vector.Down) && directions.Contains(Vector.Right)) return 5;
            if(directions.Contains(Vector.Left) && directions.Contains(Vector.Down)) return 7;
            if(directions.Contains(Vector.Up) && directions.Contains(Vector.Right)) return 11;
            if(directions.Contains(Vector.Up) && directions.Contains(Vector.Left)) return 13;
            return 0;
        }
    }

    private class Day09Part1Tests
    {
        [TestCase("Day09Part1/testdata.txt", 1853455)]
        [TestCase("Day09Part1/data.txt", 7966856582)]
        public void Test(string file, long expected)
        {
            Assert.That(Run(File.ReadAllLines(file).ToList()), Is.EqualTo(expected));
        }
    }
}