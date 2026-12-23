static class Neighbors
{
    // Условие: README.md, пункт 1.
    public static int CountNeighbors(char[,] plan, int row, int col)
    {
        int count = 0;

        // Смотрим все клетки в квадрате 3 на 3 вокруг (row, col)
        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                // Сама клетка не считается
                if (r == row && c == col)
                    continue;

                // За край массива выходить нельзя
                if (r < 0 || r >= plan.GetLength(0) || c < 0 || c >= plan.GetLength(1))
                    continue;

                if (plan[r, c] == 'X')
                    count++;
            }
        }

        return count;
    }
}