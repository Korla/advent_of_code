namespace AoC2026.Day05Part2;

public static class Day05Part2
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
        
        var results = new HashSet<int>();
        foreach (var operation in operations)
        {
            Branch(0, operation);
        }

        return results.Sum();

        void Branch(int result, Operation operation)
        {
            var applied = Apply(result, operation);
            if(!results.Add(applied)) return;
            foreach (var otherOperation in operations)
            {
                Branch(applied, otherOperation);
            }
        }

        int Apply(int value, Operation operation)
        {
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
            var result = applied < 10000 ? applied : value;
            return result;
        }
    }

    private class Day05Part2Tests
    {
        [TestCase("Day05Part2/testdata.txt", 35332647)]
        [TestCase("Day05Part2/data.txt", 38184659)]
        public void Test(string file, int expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}