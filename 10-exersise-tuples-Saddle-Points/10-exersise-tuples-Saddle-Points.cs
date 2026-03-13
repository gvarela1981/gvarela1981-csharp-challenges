public static class SaddlePoints
{
    public static IEnumerable<(int, int)> Calculate(int[,] matrix)
    {
        throw new NotImplementedException("You need to implement this method.");
    }
}

---

public static class SaddlePoints
{
    public static System.Collections.Generic.IEnumerable<(int, int)> Calculate(int[,] matrix)
    {
        int rowCount = matrix.GetLength(0);
        int columnCount = matrix.GetLength(1);

        if (rowCount == 0 || columnCount == 0)
            yield break;

        // 1) Máximo por fila
        var rowMax = new int[rowCount];
        for (int r = 0; r < rowCount; r++)
        {
            int max = matrix[r, 0];
            for (int c = 1; c < columnCount; c++)
            {
                if (matrix[r, c] > max) max = matrix[r, c];
            }
            rowMax[r] = max;
        }

        // 2) Mínimo por columna
        var columnMin = new int[columnCount];
        for (int c = 0; c < columnCount; c++)
        {
            int min = matrix[0, c];
            for (int r = 1; r < rowCount; r++)
            {
                if (matrix[r, c] < min) min = matrix[r, c];
            }
            columnMin[c] = min;
        }

        // 3) Emitir saddle points (coordenadas 1-based)
        for (int r = 0; r < rowCount; r++)
        {
            for (int c = 0; c < columnCount; c++)
            {
                int value = matrix[r, c];
                if (value == rowMax[r] && value == columnMin[c])
                {
                    yield return (r + 1, c + 1);
                }
            }
        }
    }
}
