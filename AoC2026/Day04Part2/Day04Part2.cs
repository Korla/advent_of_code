namespace AoC2026.Day04Part2;

public class Day04Part2
{
    private int Run(IEnumerable<string> data)
    {
        return FindMinRepeating(string.Join("", data));

        int FindMinRepeating(string sequence)
        {
            var length = 0;
            while (true)
            {
                length++;
                if (TryLength(sequence, length))
                {
                    return length;
                }
            }
        }

        bool TryLength(string sequence, int length)
        {
            var hash = new Dictionary<int, char>();
            for (var i = 0; i < sequence.Length; i++)
            {
                var hashPosition = i % length;
                if (sequence[i] == '?') continue;
                if (!hash.TryGetValue(hashPosition, out var value)) hash.Add(hashPosition, sequence[i]);
                else if (value != sequence[i]) return false;
            }

            return true;
        }
    }

    private class Day04Part2Tests
    {
        [Test]
        public void TestData()
        {
            var data = File.ReadAllLines("Day04Part2/testdata.txt");
            var sut = new Day04Part2();
            Assert.That(sut.Run(data), Is.EqualTo(16));
        }

        [Test]
        public void Data()
        {
            var data = File.ReadAllLines("Day04Part2/data.txt");
            var sut = new Day04Part2();
            Assert.That(sut.Run(data), Is.EqualTo(1520));
        }
    }
}