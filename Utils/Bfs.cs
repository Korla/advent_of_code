namespace Utils;

public class Bfs<T> where T : notnull
{
    public Func<T, IEnumerable<T>> neighbors;
    public Func<T, bool> target;
    public Func<T, bool> valid;
    public int minValue = int.MaxValue;

    public int Compute(T start)
    {
        var (dist, _) = ComputeWithEnd(start, int.MaxValue);
        return dist;
    }

    public (int, T) ComputeWithEnd(T start, int maxSteps)
    {
        var seen = new HashSet<T> { start };
        var queue = new Queue<(T node, int dist)>();
        queue.Enqueue((start, 0));

        while (queue.Count > 0)
        {
            var (cell, current) = queue.Dequeue();
            if (current >= minValue) break;
            if (target(cell)) return (current, cell);
            if (current >= maxSteps) continue;

            if (current + 1 >= minValue) continue;
            foreach (var neighbor in neighbors(cell))
            {
                if (!valid(neighbor)) continue;
                if (seen.Add(neighbor))
                    queue.Enqueue((neighbor, current + 1));
            }
        }
        return (int.MaxValue, default!);
    }
}