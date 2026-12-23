static class QuietPlace
{
    // Условие: README.md, пункт 2.
    public static string QuietestSeat(char[,] plan)
    {
        int bestRow = -1;
        int bestCol = -1;
        int bestCount = 0;

        for (int r = 0; r < plan.GetLength(0); r++)
        {
            for (int c = 0; c < plan.GetLength(1); c++)
            {
                if (plan[r, c] != '.')
                    continue;

                int count = Neighbors.CountNeighbors(plan, r, c);

                // Строгое «меньше»: при равенстве остаётся первое место по порядку
                if (bestRow == -1 || count < bestCount)
                {
                    bestRow = r;
                    bestCol = c;
                    bestCount = count;
                }
            }
        }

        if (bestRow == -1)
            return "нет";

        return $"ряд {bestRow + 1}, место {bestCol + 1}";
    }
}