using Microsoft.Z3;

namespace AoC2026.Day07Part2;

public static class Day07Part2
{
    private static string Run(IEnumerable<string> data)
    {
        using var ctx = new Context();
        var solver = ctx.MkSolver();

        foreach (var row in data)
        {
            var p1 = row.Split(" ");
            var target = p1[0];
            if (row.Contains("is at"))
            {
                var p2 = p1[3].Split(",").Select(int.Parse).ToArray();
                solver.Assert(ctx.MkEq(ctx.MkRealConst($"{target}x"), ctx.MkReal(p2[0])));
                solver.Assert(ctx.MkEq(ctx.MkRealConst($"{target}y"), ctx.MkReal(p2[1])));
            }
            else if (row.Contains("from"))
            {
                var p2 = p1[2].Split(",").Select(int.Parse).ToArray();
                solver.Assert(ctx.MkEq(
                    ctx.MkAdd(ctx.MkRealConst($"{p1[4]}x"), ctx.MkReal(p2[0])),
                    ctx.MkRealConst($"{target}x")
                ));
                solver.Assert(ctx.MkEq(
                    ctx.MkAdd(ctx.MkRealConst($"{p1[4]}y"), ctx.MkReal(p2[1])),
                    ctx.MkRealConst($"{target}y")
                ));
            }
            else if (row.Contains(" is between "))
            {
                solver.Assert(ctx.MkEq(
                    ctx.MkRealConst($"{target}x"),
                    ctx.MkAdd(
                        ctx.MkRealConst($"{p1[5]}x"),
                        ctx.MkDiv(
                            ctx.MkSub(ctx.MkRealConst($"{p1[3]}x"), ctx.MkRealConst($"{p1[5]}x")),
                            ctx.MkReal(2)
                        )
                    )
                ));
                solver.Assert(ctx.MkEq(
                    ctx.MkRealConst($"{target}y"),
                    ctx.MkAdd(
                        ctx.MkRealConst($"{p1[5]}y"),
                        ctx.MkDiv(
                            ctx.MkSub(ctx.MkRealConst($"{p1[3]}y"), ctx.MkRealConst($"{p1[5]}y")),
                            ctx.MkReal(2)
                        )
                    )
                ));
            }
        }

        if (solver.Check() == Status.SATISFIABLE)
        {
            var model = solver.Model;
            return $"{model.Evaluate(ctx.MkRealConst("Xx"))},{model.Evaluate(ctx.MkRealConst("Xy"))}";
        }
        throw new Exception("No solution");
    }

    private class Day07Part2Tests
    {
        [TestCase("Day07Part2/data.txt", "15118,10591")]
        public void Test(string file, string expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}