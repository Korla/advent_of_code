namespace AoC2026.Day11Part2;

public static class Day11Part2
{
    private record Condition(long Value, bool IsGreater)
    {
        public override string ToString()
        {
            return $"acc {(IsGreater ? ">" : "<")} {Value} ? ";
        }
    }

    private record Expression(long Value, bool IsSubtraction, Condition? Condition)
    {
        public override string ToString()
        {
            return $"acc = {Condition}{Value} {(IsSubtraction ? "-" : "+")} acc {(Condition != null ? ": acc" : "")}";
        }
    }

    private static long Run(List<string> rows)
    {
        return ComputeIntervals(rows).Sum(interval => interval.Hi - interval.Lo + 1);
    }

    private static List<(long Lo, long Hi)> ComputeIntervals(List<string> rows)
    {
        var expressions = Parse(rows);
        var intervals = new List<(long Lo, long Hi)> { (2026, 2026) };
        for (var i = expressions.Count - 1; i >= 0; i--)
        {
            intervals = StepBackward(intervals, expressions[i]);
        }
        return intervals;
    }

    private static List<Expression> Parse(List<string> rows) =>
        rows.Select(row =>
        {
            var parts = row.Split(' ');
            var condition = parts.Length == 9 ? new Condition(long.Parse(parts[8]), parts[7] == ">") : null;
            return parts[4] == "acc" ?
                new Expression(long.Parse(parts[2]), true, condition) :
                new Expression(long.Parse(parts[4]), false, condition);
        }).ToList();

    private static long Forward(List<Expression> expressions, long acc)
    {
        foreach (var expression in expressions)
        {
            if (expression.Condition != null && (expression.Condition.IsGreater
                    ? acc <= expression.Condition.Value
                    : acc >= expression.Condition.Value))
            {
                continue;
            }
            acc = expression.IsSubtraction ?
                expression.Value - acc :
                acc + expression.Value;
        }
        return acc;
    }

    private static List<(long Lo, long Hi)> StepBackward(List<(long Lo, long Hi)> intervals, Expression expression)
    {
        var pieces = new List<(long Lo, long Hi)>();
        foreach (var interval in intervals)
        {
            if (expression.Condition == null)
            {
                pieces.Add(expression.IsSubtraction
                    ? (expression.Value - interval.Hi, expression.Value - interval.Lo)
                    : (interval.Lo - expression.Value, interval.Hi - expression.Value));
                continue;
            }

            var condition = expression.Condition;

            // Skipped: the guard was false on the post-value, which passes through unchanged.
            var skipRange = condition.IsGreater
                ? Intersect(interval, (long.MinValue, condition.Value))
                : Intersect(interval, (condition.Value, long.MaxValue));
            if (skipRange.HasValue)
            {
                pieces.Add(skipRange.Value);
            }

            // Ran: the guard was true on the reconstructed pre-value.
            if (expression.IsSubtraction)
            {
                // candidate = Value - q ; candidate > Y  <=>  q < Value - Y ; candidate < Y  <=>  q > Value - Y
                var sourceRange = condition.IsGreater
                    ? Intersect(interval, (long.MinValue, expression.Value - condition.Value - 1))
                    : Intersect(interval, (expression.Value - condition.Value + 1, long.MaxValue));
                if (sourceRange.HasValue)
                {
                    pieces.Add((expression.Value - sourceRange.Value.Hi, expression.Value - sourceRange.Value.Lo));
                }
            }
            else
            {
                // candidate = q - Value ; candidate > Y  <=>  q > Y + Value ; candidate < Y  <=>  q < Y + Value
                var sourceRange = condition.IsGreater
                    ? Intersect(interval, (condition.Value + expression.Value + 1, long.MaxValue))
                    : Intersect(interval, (long.MinValue, condition.Value + expression.Value - 1));
                if (sourceRange.HasValue)
                {
                    pieces.Add((sourceRange.Value.Lo - expression.Value, sourceRange.Value.Hi - expression.Value));
                }
            }
        }

        return Merge(pieces);
    }

    private static (long Lo, long Hi)? Intersect((long Lo, long Hi) interval, (long Lo, long Hi) bounds)
    {
        var lo = Math.Max(interval.Lo, bounds.Lo);
        var hi = Math.Min(interval.Hi, bounds.Hi);
        return lo > hi ? null : (lo, hi);
    }

    private static List<(long Lo, long Hi)> Merge(List<(long Lo, long Hi)> pieces)
    {
        pieces.Sort((a, b) => a.Lo != b.Lo ? a.Lo.CompareTo(b.Lo) : a.Hi.CompareTo(b.Hi));
        var merged = new List<(long Lo, long Hi)>();
        foreach (var piece in pieces)
        {
            if (merged.Count > 0 && piece.Lo <= merged[^1].Hi + 1)
            {
                merged[^1] = (merged[^1].Lo, Math.Max(merged[^1].Hi, piece.Hi));
            }
            else
            {
                merged.Add(piece);
            }
        }
        return merged;
    }

    private class Day11Part2Tests
    {
        [TestCase("Day11Part2/testdata.txt", 40)]
        [TestCase("Day11Part2/data.txt", 169467959830040)]
        public void Test(string file, long expected)
        {
            Assert.That(Run(File.ReadAllLines(file).ToList()), Is.EqualTo(expected));
        }

        [TestCase("Day11Part2/testdata.txt")]
        [TestCase("Day11Part2/data.txt")]
        public void AllCandidateLocationIdsRoundTripToItem2026(string file)
        {
            var rows = File.ReadAllLines(file).ToList();
            var expressions = Parse(rows);
            var intervals = ComputeIntervals(rows);

            foreach (var (lo, hi) in intervals)
            {
                Assert.That(Forward(expressions, lo), Is.EqualTo(2026), $"interval start {lo}");
                Assert.That(Forward(expressions, hi), Is.EqualTo(2026), $"interval end {hi}");
                var samples = Math.Min(hi - lo + 1, 8);
                for (var sample = 1; sample <= samples; sample++)
                {
                    var value = lo + (hi - lo) * sample / (samples + 1);
                    Assert.That(Forward(expressions, value), Is.EqualTo(2026), $"sample {value} in {lo}..{hi}");
                }
            }
        }
    }
}
