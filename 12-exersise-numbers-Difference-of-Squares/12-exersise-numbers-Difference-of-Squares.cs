public static class DifferenceOfSquares
{
    /// Devuelve (1 + 2 + ... + max)^2 usando un loop.
    /// Usa 'long' para evitar overflow intermedio y 'checked' al castear.

    public static int CalculateSquareOfSum(int max)
    {
        if (max <= 0) return 0;

        long sum = 0;
        for (int i = 1; i <= max; i++)
            sum += i;

        long square = sum * sum;
        return checked((int)square);
    }

    public static int CalculateSumOfSquares(int max)
    {
        /// Devuelve 1^2 + 2^2 + ... + max^2 usando un loop.
        /// Usa 'long' para evitar overflow intermedio y 'checked' al castear.

        if (max <= 0) return 0;

        long acc = 0;
        for (int i = 1; i <= max; i++)
            acc += (long)i * i;

        return checked((int)acc);
    }

    public static int CalculateDifferenceOfSquares(int max)
    {
        /// Devuelve CalculateSquareOfSum(max) - CalculateSumOfSquares(max).
        return checked(CalculateSquareOfSum(max) - CalculateSumOfSquares(max));

    }
}

