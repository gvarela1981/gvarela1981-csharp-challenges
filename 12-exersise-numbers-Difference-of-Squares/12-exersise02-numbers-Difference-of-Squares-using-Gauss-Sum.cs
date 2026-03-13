public static class DifferenceOfSquares
{
    public static int CalculateSquareOfSum(int max)
    {
        /// Square of the sum: (1 + 2 + ... + max)^2 = (max*(max+1)/2)^2
        /// Implementación O(1) usando la suma de Gauss. Cálculo en long para evitar overflow intermedio.
    
        if (max <= 0) return 0;

        long nn1 = (long)max * (max + 1); // n(n+1)
        long square = (nn1 * nn1) / 4;    // (n(n+1)/2)^2 = (n(n+1))^2 / 4
        return checked((int)square);
    }

    public static int CalculateSumOfSquares(int max)
    {
        /// Sum of the squares: 1^2 + 2^2 + ... + max^2 = max*(max+1)*(2*max+1)/6
        if (max <= 0) return 0;

        long res = (long)max * (max + 1) * (2L * max + 1) / 6;
        return checked((int)res);
    }

    public static int CalculateDifferenceOfSquares(int max)
    {
        /// Diferencia: SquareOfSum(max) - SumOfSquares(max), ambas por fórmula.
        return checked(CalculateSquareOfSum(max) - CalculateSumOfSquares(max));
    }
}