namespace AoC2026.Day08Part2;

public static class Day08Part2
{
    private static string Run(IEnumerable<string> rows)
    {
        var rowParts = rows.Select(r => r.Split(' ')).ToList();
        var seed = rowParts[0].Last();
        var start = int.Parse(rowParts[1].Last());
        var length = int.Parse(rowParts[2].Last());
        var i = 0;
        while (true)
        {
            
        }
        return string.Join(string.Empty, ExtendSeed().Skip(start - 1).Take(length));

        IEnumerable<char> ExtendSeed()
        {
            var i = 0;
            foreach (var character in seed)
            {
                yield return character;
            }
            while (true)
            {
                i++;
                var characters = seed.Skip(i - 1).Take(i).Reverse().ToList();
                foreach (var character in characters)
                {
                    yield return character;
                }

                seed = $"{seed}{string.Join(string.Empty, characters)}";
            }
        }
    }

    private class Day08Part2Tests
    {
        [Ignore("Unsolved")]
        [TestCase("Day08Part2/testdata.txt", "edebcaac")]
        [TestCase("Day08Part2/data.txt", "ckscvtksgnvtkwks")]
        public void Test(string file, string expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}