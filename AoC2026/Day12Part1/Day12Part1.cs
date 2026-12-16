using Utils;

namespace AoC2026.Day12Part1;

public static class Day12Part1
{
    private record Room(char Key, Dictionary<Vector, char> Recursive, Dictionary<Vector, char> Mundane);

    private static long Run(IEnumerable<string> data)
    {
        var rooms = Parse([.. data]);
        var start = rooms['T'];
        var roomSize = start.Mundane.Keys.Max(m => m.X);
        const int depth = 2;
        var bfs = new Bfs<List<Vector>>
        {
            neighbors = state =>
            {
                foreach (var vector in state)
                {
                    rooms['T'].Recursive[vector]
                }
            },
            target = state => state.Count == depth && state.All(v => v.X == roomSize),
            valid = state => rooms[rooms['T'].Recursive[state.First()]].Mundane[state.Last()] == '.'
        };
        var min = int.MaxValue;
        foreach (var firstLevel in start.Recursive.Where(r => r.Key.Y == 0))
        {
            foreach (var secondLevel in rooms[firstLevel.Value].Mundane.Where(r => r.Key.Y == 0))
            {
                if (secondLevel.Value == '.')
                {
                    var value = bfs.Compute([firstLevel.Key, secondLevel.Key]);
                    if (value < min) min = value;
                }
            }
        }

        return min;

        Dictionary<char, Room> Parse(List<string> data)
        {
            var rooms = new Dictionary<char, Room>();
            var y = 0;
            foreach (var row in data)
            {
                if (string.IsNullOrWhiteSpace(row))
                {
                    y = -1;
                    continue;
                }
                y++;

                if (row.StartsWith("Room"))
                {
                    var key = row.Split('"')[1][0];
                    rooms.Add(key, new Room(key, [], []));
                }
                else if(row.StartsWith('#') || row.StartsWith('.'))
                {
                    for (var x = 0; x < row.Length; x++)
                    {
                        rooms.Last().Value.Mundane.Add(new Vector(x, y), row[x]);
                    }
                }
                else
                {
                    for (var x = 0; x < row.Length; x++)
                    {
                        rooms.Last().Value.Recursive.Add(new Vector(x, y), row[x]);
                    }
                }
            }

            return rooms;
        }
    }

    private class Day12Part1Tests
    {
        [TestCase("Day12Part1/testdata.txt", 0)]
        [TestCase("Day12Part1/data.txt", 0)]
        public void Test(string file, long expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}