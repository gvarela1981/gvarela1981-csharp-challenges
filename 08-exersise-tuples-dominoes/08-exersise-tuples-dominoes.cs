public static class Dominoes
{
    public static List<(int, int)> Chain(List<(int, int)> input)
    {
        var doms = new List<(int, int)>(input);
        var n = doms.Count;
        var used = new bool[n];
        var chain = new List<(int, int)>(n);

        if (n == 0)
            return chain; // cadena vacía es válida

        // probar cada ficha como inicio
        for (int i = 0; i < n; i++)
        {
            chain.Clear();
            for (int j = 0; j < n; j++) used[j] = false;

            used[i] = true;
            chain.Add(doms[i]);

            if (Backtrack(doms, used, chain, n))
                return chain;
        }

        return new List<(int, int)>(); // no hay solución
    }

    private static bool Backtrack(List<(int, int)> doms, bool[] used, List<(int, int)> chain, int total)
    {
        if (chain.Count == total)
            return chain[^1].Item2 == chain[0].Item1;

        int need = chain[^1].Item2;

        for (int i = 0; i < total; i++)
        {
            if (used[i]) continue;

            var (a, b) = doms[i];

            // encaja normal
            if (a == need)
            {
                used[i] = true;
                chain.Add((a, b));

                if (Backtrack(doms, used, chain, total)) return true;

                chain.RemoveAt(chain.Count - 1);
                used[i] = false;
            }

            // encaja invertido
            if (b == need)
            {
                used[i] = true;
                chain.Add((b, a));

                if (Backtrack(doms, used, chain, total)) return true;

                chain.RemoveAt(chain.Count - 1);
                used[i] = false;
            }
        }

        return false;
    }
}
