static class QuietPlace
{
    // Условие: README.md, пункт 2.
    public static string QuietestSeat(char[,] plan)
    {
        string best = "нет";
        int bestCount = int.MaxValue;
        for (int r = 0; r < plan.GetLength(0); r++)
        {
            for (int c = 0; c < plan.GetLength(1); c++)
            {
                if (plan[r, c] != '.')
                    continue;
                int count = Neighbors.CountNeighbors(plan, r, c);
                // Строгое "<": при равенстве остаётся первое найденное место.
                if (count < bestCount)
                {
                    bestCount = count;
                    best = $"ряд {r + 1}, место {c + 1}";
                }
            }
        }
        return best;
    }
}
