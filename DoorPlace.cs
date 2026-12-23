
static class DoorPlace
{
    // Условие: README.md, пункт 3.
    public static string NearestToDoor(char[,] plan, int doorRow, int doorCol)
    {
        string best = "нет";
        int bestDistance = int.MaxValue;
        for (int r = 0; r < plan.GetLength(0); r++)
        {
            for (int c = 0; c < plan.GetLength(1); c++)
            {
                if (plan[r, c] != '.')
                    continue;
                int distance = Math.Abs(r - doorRow) + Math.Abs(c - doorCol);
                // Строгое "<": при равенстве остаётся первое найденное место.
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = $"ряд {r + 1}, место {c + 1}";
                }
            }
        }
        return best;
    }
}
 