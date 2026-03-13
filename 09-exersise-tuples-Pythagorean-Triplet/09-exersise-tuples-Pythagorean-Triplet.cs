public static class PythagoreanTriplet
{

    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {

        // No hay tripletas posibles si sum es demasiado chico
        if (sum < 3)
            yield break;

        // a < b < c y a + b + c = sum
        // a es menor a sum/3 por ser el menor
        for (int a = 1; a < sum / 3; a++)
        {
            // b > a y b < c  <=>  2*b < sum - a
            for (int b = a + 1; 2 * b < sum - a; b++)
            {
                int c = sum - a - b;

                // Verificación pitagórica; usamos long para evitar overflow
                long aa = (long)a * a;
                long bb = (long)b * b;
                long cc = (long)c * c;

                if (aa + bb == cc)
                    yield return (a, b, c);
            }
        }
    }
}