namespace AoC2026.Day05Part1;

public static class Day05Part1
{
    private record Operation(string Type, int[]? Values);

    private static int Run(IEnumerable<string> data)
    {
        var operations = new List<Operation>();
        foreach (var op in data.First().Split(" "))
        {
            var content = op.Substring(1, op.Length - 2);
            if (content == "bksp") operations.Add(new Operation("bksp", null));
            else if (content == "oct") operations.Add(new Operation("oct", null));
            else if (content.Contains("->")) operations.Add(new Operation("->", [int.Parse(content.First().ToString()), int.Parse(content.Last().ToString())]));
            else if (content.Contains('/')) operations.Add(new Operation("/", [int.Parse(content.Last().ToString())]));
            else if (content.Contains('*')) operations.Add(new Operation("*", [int.Parse(content.Last().ToString())]));
            else
            {
                operations.Add(new Operation("append", [int.Parse(content.Single().ToString())]));
            }
        }
        
        var cache = new Dictionary<(int value, Operation operation), int>();
        
        var results = new HashSet<int>();
        foreach (var operation in operations)
        {
            var firstApply = Apply(0, operation);
            results.Add(firstApply);
            foreach (var operation2 in operations)
            {
                var secondApply = Apply(firstApply, operation2);
                results.Add(secondApply);
                foreach (var operation3 in operations)
                {
                    var thirdApply = Apply(secondApply, operation3);
                    results.Add(thirdApply);
                }
            }
        }

        return results.Sum();

        int Apply(int value, Operation operation)
        {
            if(cache.ContainsKey((value, operation))) return  cache[(value, operation)];
            var applied = operation.Type switch
            {
                "bksp" => value.ToString().Length == 1
                    ? 0
                    : int.Parse(value.ToString().Substring(0, value.ToString().Length - 1)),
                "oct" => int.Parse(Convert.ToString(value, 8)),
                "->" => int.Parse(value.ToString().Replace(operation.Values[0].ToString(), operation.Values[1].ToString())),
                "/" => value / operation.Values[0],
                "*" => value * operation.Values[0],
                "append" => int.Parse($"{value}{operation.Values[0]}"),
                _ => throw new Exception("Unknown operation type: " + operation.Type)
            };
            var result = applied < 1000 ? applied : value;
            cache.Add((value, operation), result);
            return result;
        }
    }

    private class Day05Part1Tests
    {
        [TestCase("Day05Part1/testdata.txt", 4268)]
        [TestCase("Day05Part1/data.txt", 29224)]
        public void Test(string file, decimal expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}