namespace AoC2026.Day11Part1;

public static class Day11Part1
{
    private record Condition(long Value, bool IsGreater);
    private record Expression(long Value, bool IsSubtraction, Condition? Condition);

    private static long Run(List<string> rows)
    {
        var expressions = rows.Select(row =>
        {
            var parts = row.Split(' ');
            var condition = parts.Length == 9 ? new Condition(long.Parse(parts[8]), parts[7] == ">") : null;
            var expression = parts[4] == "acc" ?
                new Expression(long.Parse(parts[2]), true, condition) :
                new Expression(long.Parse(parts[4]), false, condition);

            return expression;
        });
        long accumulated = 2026;
        foreach (var expression in expressions)
        {
            if (expression.Condition != null && 
                (
                    expression.Condition.IsGreater
                        ? accumulated <= expression.Condition.Value
                        : accumulated >= expression.Condition.Value
                )
               ) continue;
            accumulated = expression.IsSubtraction ?
                expression.Value - accumulated :
                expression.Value + accumulated;
        }
        return accumulated;
    }

    private class Day11Part1Tests
    {
        [TestCase("Day11Part1/testdata.txt", 3545)]
        [TestCase("Day11Part1/data.txt", -1)]
        public void Test(string file, long expected)
        {
            Assert.That(Run(File.ReadAllLines(file).ToList()), Is.EqualTo(expected));
        }
    }
}