using Utils;

namespace AoC2026.Day12Part1;

public static class Day12Part1
{
    private record Room(char Key, Dictionary<Vector, char> Recursive, Dictionary<Vector, char> Mundane);

    private record State(List<Vector> Vectors)
    {
        public override string ToString()
        {
            return string.Join(" - ", Vectors.Select(v => v.ToString()));
        }
        
        public virtual bool Equals(State? other) =>
            other is not null && Vectors.SequenceEqual(other.Vectors);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            foreach (var v in Vectors)
                hash.Add(v);
            return hash.ToHashCode();
        }

    }

    private static long Run(IEnumerable<string> data)
    {
        var rooms = Parse([.. data]);
        var start = rooms['T'];
        var maxPos = start.Mundane.Keys.Max(m => m.X);
        var vectors = Enumerable.Range(0, maxPos).Select(y => new Vector(0, y)).ToList();
        var starts = (from first in vectors
            from second in vectors
            from third in vectors
            from fourth in vectors
            from fifth in vectors
            from sixth in vectors
            from seventh in vectors
            from eight in vectors
            from ninth in vectors
            from tenth in vectors
            // select new State([first, second])
            select new State([first, second, third, fourth, fifth, sixth, seventh, eight, ninth, tenth])
            into state
            where IsStateValid(state)
            select state).ToList();

        // var cache = new ConcurrentDictionary<State, List<State>>();
        
        var min = int.MaxValue;
        Parallel.ForEach(starts, state =>
        {
            var value = CreateBfs()
                .Compute(state);
            if (value < min) min = value;
        });

        return min;

        Dictionary<char, Room> Parse(List<string> data)
        {
            var parsedRooms = new Dictionary<char, Room>();
            var y = 0;
            foreach (var row in data)
            {
                if (string.IsNullOrWhiteSpace(row))
                {
                    y = -1;
                    continue;
                }
                y++;

                if (row.StartsWith("Room"))
                {
                    var key = row.Split('"')[1][0];
                    parsedRooms.Add(key, new Room(key, [], []));
                }
                else if(row.StartsWith('#') || row.StartsWith('.'))
                {
                    for (var x = 0; x < row.Length; x++)
                    {
                        parsedRooms.Last().Value.Mundane.Add(new Vector(x, y), row[x]);
                    }
                }
                else
                {
                    for (var x = 0; x < row.Length; x++)
                    {
                        parsedRooms.Last().Value.Recursive.Add(new Vector(x, y), row[x]);
                    }
                }
            }

            return parsedRooms;
        }

        Bfs<State> CreateBfs()
        {
            return new Bfs<State>
            {
                minValue = min,
                neighbors = Neighbors,
                target = state => state.Vectors.All(v => v.X == maxPos),
                valid = IsStateValid
            };
        }

        IEnumerable<State> Neighbors(State state)
        {
            // if (cache.TryGetValue(state, out var cached)) return cached;
            var nextStates = new List<State>();

            var nextState = new State([]);
            var done = false;
            foreach (var vector in state.Vectors)
            {
                if (done)
                {
                    nextState.Vectors.Add(vector);
                }
                else
                {
                    var step = vector.Add(Vector.Up);
                    if (step.Y != -1)
                    {
                        nextState.Vectors.Add(step);
                        done = true;
                    }
                    else
                    {
                        nextState.Vectors.Add(vector with { Y = maxPos });
                    }
                }
            }

            nextStates.Add(nextState);

            nextState = new State([]);
            done = false;
            foreach (var vector in state.Vectors)
            {
                if (done)
                {
                    nextState.Vectors.Add(vector);
                }
                else
                {
                    var step = vector.Add(Vector.Right);
                    if (step.X != maxPos + 1)
                    {
                        nextState.Vectors.Add(step);
                        done = true;
                    }
                    else
                    {
                        nextState.Vectors.Add(vector with { X = 0 });
                    }
                }
            }

            nextStates.Add(nextState);

            nextState = new State([]);
            done = false;
            foreach (var vector in state.Vectors)
            {
                if (done)
                {
                    nextState.Vectors.Add(vector);
                }
                else
                {
                    var step = vector.Add(Vector.Down);
                    if (step.Y != maxPos + 1)
                    {
                        nextState.Vectors.Add(step);
                        done = true;
                    }
                    else
                    {
                        nextState.Vectors.Add(vector with { Y = 0 });
                    }
                }
            }

            nextStates.Add(nextState);

            nextState = new State([]);
            done = false;
            foreach (var vector in state.Vectors)
            {
                if (done)
                {
                    nextState.Vectors.Add(vector);
                }
                else
                {
                    var step = vector.Add(Vector.Left);
                    if (step.X != -1)
                    {
                        nextState.Vectors.Add(step);
                        done = true;
                    }
                    else
                    {
                        nextState.Vectors.Add(vector with { Y = maxPos });
                    }
                }
            }

            nextStates.Add(nextState);

            // cache.TryAdd(state, nextStates);
            return nextStates;
        }

        bool IsStateValid(State state)
        {
            var current = rooms['T'];
            for (var i = state.Vectors.Count - 1; i > 0; i--)
            {
                current = rooms[current.Recursive[state.Vectors[i]]];
            }
            var position = current.Mundane[state.Vectors[0]];
            return position == '.';
        }
    }

    private class Day12Part1Tests
    {
        [TestCase("Day12Part1/testdata.txt", 19472200)]
        [TestCase("Day12Part1/data.txt", 0)]
        public void Test(string file, long expected)
        {
            Assert.That(Run(File.ReadAllLines(file)), Is.EqualTo(expected));
        }
    }
}