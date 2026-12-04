namespace AoC2026.Day04Part1;

public class Day04Part1
{
    private int Run(IEnumerable<string> data)
    {
        return data
            .Sum(FindMinRepeating);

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

    private class Day04Part1Tests
    {
        [Test]
        public void TestData()
        {
            var data = File.ReadAllLines("Day04Part1/testdata.txt");
            var sut = new Day04Part1();
            Assert.That(sut.Run(data), Is.EqualTo(16));
        }

        [Test]
        public void Data()
        {
            var data = File.ReadAllLines("Day04Part1/data.txt");
            var sut = new Day04Part1();
            Assert.That(sut.Run(data), Is.EqualTo(8076));
        }
    }
}