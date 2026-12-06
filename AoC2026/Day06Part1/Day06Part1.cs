namespace AoC2026.Day06Part1;

public static class Day06Part1
{
    private static int Run(IEnumerable<string> data)
    {
        var connections = new Dictionary<int, List<int>>();
        foreach (var line in data)
        {
            var split = line.Split("-");
            var first =  int.Parse(split[0]);
            foreach (var value in split[1].Split(','))
            {
                var second = int.Parse(value);
                if (!connections.ContainsKey(first)) connections.Add(first, [second]);
                else connections[first].Add(second);

                if (!connections.ContainsKey(second)) connections.Add(second, [first]);
                else connections[second].Add(first);
            }
        }

        while (connections.Count > 1)
        {
            var keysToRemove = connections.Where(c => c.Value.Count < 4).Select(c => c.Key).ToList();
            foreach (var key in keysToRemove)
            {
                connections.Remove(key);
            }
            foreach (var connection in connections)
            {
                var list = connection.Value.Where(n => !keysToRemove.Contains(n)).ToList();
                connections[connection.Key] = list;
            }
        }

        return connections.Single().Key;
    }

    private class Day06Part1Tests
    {
        [TestCase("Day06Part1/testdata.txt", 6)]
        [TestCase("Day06Part1/data.txt", 499)]
        public void Test(string file, decimal expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}