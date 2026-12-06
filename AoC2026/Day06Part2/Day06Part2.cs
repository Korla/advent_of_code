using System.Collections.ObjectModel;
using Utils;

namespace AoC2026.Day06Part2;

public static class Day06Part2
{
    private static string Run(IEnumerable<string> data)
    {
        var connections = BuildConnections();

        var positions = FindPositions(2026);
        foreach (var knownPosition in GetKnownPositions())
        {
            var knownDistance = Pathfinding.Dijkstra(knownPosition.value, 2026, connections);
            var knownPerimeter = CreatePerimeter(knownDistance, knownPosition.x, knownPosition.y);
            positions = positions.Intersect(knownPerimeter);
            if (positions.Count() == 1)
            {
                var position = positions.Single();
                return $"{position.x},{position.y}";
            }
        }

        throw new Exception("No position found");

        IEnumerable<(int x, int y)> FindPositions(int i)
        {
            var d1 = Pathfinding.Dijkstra(1, i, connections);
            var d2 = Pathfinding.Dijkstra(2, i, connections);
            var d3 = Pathfinding.Dijkstra(3, i, connections);

            var p1 = CreatePerimeter(d1, 47, 30);
            var p2 = CreatePerimeter(d2, 29, 59);
            var p3 = CreatePerimeter(d3, 56, 35);
            var enumerable = p1.Intersect(p2).Intersect(p3);
            return enumerable;
        }

        List<(int x, int y)> CreatePerimeter(int diameter, int x, int y)
        {
            var perimeter = new List<(int x, int y)>();
            for (var i1 = 0; i1 < diameter; i1++)
            {
                perimeter.Add((x + diameter - i1, y + i1));
                perimeter.Add((x - i1, y + diameter - i1));
                perimeter.Add((x - diameter + i1, y - i1));
                perimeter.Add((x + i1, y - diameter + i1));
            }

            return perimeter;
        }

        ReadOnlyDictionary<int, (List<int> neighbors, int distance)> BuildConnections()
        {
            var valueTuples = new Dictionary<int, (List<int> neighbors, int distance)>();
            foreach (var line in data)
            {
                var split = line.Split("-");
                var first =  int.Parse(split[0]);
                foreach (var value in split[1].Split(','))
                {
                    var second = int.Parse(value);
                    if (!valueTuples.ContainsKey(first)) valueTuples.Add(first, ([second], 1));
                    else valueTuples[first].neighbors.Add(second);

                    if (!valueTuples.ContainsKey(second)) valueTuples.Add(second, ([first], 1));
                    else valueTuples[second].neighbors.Add(first);
                }
            }

            return valueTuples.AsReadOnly();
        }

        IEnumerable<(int value, int x, int y)> GetKnownPositions()
        {
            (int value, int x, int y)? valueTuple = null;
            foreach (var c in connections)
            {
                var p = FindPositions(c.Key);
                if (p.Count() == 1)
                {
                    var known = p.Single();
                    yield return (c.Key, known.x, known.y);
                }
            }
        }
    }

    private class Day06Part2Tests
    {
        [Test]
        public void Test()
        {
            Assert.That(Run(File.ReadAllLines("Day06Part2/data.txt")), Is.EqualTo("45,55"));
        }
    }
}