namespace AoC2026.Day08Part1;

public static class Day08Part1
{
    private static string Run(IEnumerable<string> rows)
    {
        var rowParts = rows.Select(r => r.Split(' ')).ToList();
        var seed = rowParts[0].Last();
        var start = int.Parse(rowParts[1].Last());
        var length = int.Parse(rowParts[2].Last());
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

    private class Day08Part1Tests
    {
        [TestCase("Day08Part1/testdata.txt", "dceacbed")]
        [TestCase("Day08Part1/data.txt", "ckscvtksgnvtkwks")]
        public void Test(string file, string expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}