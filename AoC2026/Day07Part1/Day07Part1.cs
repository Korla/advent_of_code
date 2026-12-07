using Utils;

namespace AoC2026.Day07Part1;

public static class Day07Part1
{
    record Operation(string Target, string Type, Vector? Vector, string[]? Relative);

    private static string Run(IEnumerable<string> data)
    {
        var knownLocations = new Dictionary<string, Vector>();
        var queue = new Queue<Operation>();
        foreach (var row in data)
        {
            var p1 = row.Split(" ");
            var target = p1[0];
            if (row.Contains("is at"))
            {
                var p2 = p1[3].Split(",").Select(int.Parse).ToArray();
                knownLocations.Add(target, new Vector(p2[0], p2[1]));
            }
            else if (row.Contains("from"))
            {
                var p2 = p1[2].Split(",").Select(int.Parse).ToArray();
                queue.Enqueue(new Operation(target, "from", new Vector(p2[0], p2[1]), [p1[4]]));
            }
            else if (row.Contains(" is between "))
            {
                queue.Enqueue(new Operation(target, "is between", null, [p1[3], p1[5]]));
            }
        }

        while (!knownLocations.ContainsKey("SHOVEL"))
        {
            var current = queue.Dequeue();
            switch (current.Type)
            {
                case "from":
                {
                    if (!knownLocations.TryGetValue(current.Relative[0], out var relative))
                    {
                        queue.Enqueue(current);
                    }
                    else
                    {
                        knownLocations.Add(current.Target, relative.Add(current.Vector));
                    }
                    break;
                }
                case "is between":
                {
                    if (!knownLocations.TryGetValue(current.Relative[0], out var relative1) || !knownLocations.TryGetValue(current.Relative[1], out var relative2))
                    {
                        queue.Enqueue(current);
                    }
                    else
                    {
                        var relative1Vector = (relative1 - relative2) / 2;
                        knownLocations.Add(current.Target, relative2.Add(relative1Vector));
                    }
                    break;
                }
            }
        }

        return knownLocations["SHOVEL"].ToString().Trim("()").ToString();
    }

    private class Day07Part1Tests
    {
        [TestCase("Day07Part1/testdata.txt", "10185,13797")]
        [TestCase("Day07Part1/data.txt", "17123,16607")]
        public void Test(string file, string expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}