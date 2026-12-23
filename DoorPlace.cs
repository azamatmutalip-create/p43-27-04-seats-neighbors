static class DoorPlace
{
    // Условие: README.md, пункт 3.
    public static string NearestToDoor(char[,] plan, int doorRow, int doorCol)
    {
        int bestRow = -1;
        int bestCol = -1;
        int bestDistance = 0;

        for (int r = 0; r < plan.GetLength(0); r++)
        {
            for (int c = 0; c < plan.GetLength(1); c++)
            {
                if (plan[r, c] != '.')
                    continue;

                int distance = Math.Abs(r - doorRow) + Math.Abs(c - doorCol);

                // Строгое «меньше»: при равном расстоянии остаётся первое место по порядку
                if (bestRow == -1 || distance < bestDistance)
                {
                    bestRow = r;
                    bestCol = c;
                    bestDistance = distance;
                }
            }
        }

        if (bestRow == -1)
            return "нет";

        return $"ряд {bestRow + 1}, место {bestCol + 1}";
    }
}