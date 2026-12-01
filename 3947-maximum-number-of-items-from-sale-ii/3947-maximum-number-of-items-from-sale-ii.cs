public class Solution
{
    public int MaximumSaleItems(int[][] items, int budget)
    {
        int n = items.Length;

        int[] cnt = new int[n + 1];
        foreach (var it in items) cnt[it[0]]++;

        // multiples[f] = скільки товарів мають фактор, кратний f
        int[] multiples = new int[n + 1];
        for (int f = 1; f <= n; f++)
            for (int m = f; m <= n; m += f)
                multiples[f] += cnt[m];

        // (ціна, кількість бонусних слотів)
        var arr = new (long price, long d)[n];
        long pm = long.MaxValue;
        for (int i = 0; i < n; i++)
        {
            arr[i] = (items[i][1], multiples[items[i][0]] - 1);
            pm = Math.Min(pm, items[i][1]);
        }

        Array.Sort(arr, (x, y) => x.price.CompareTo(y.price));

        long R = budget;
        long total = 0;

        foreach (var (price, d) in arr)
        {
            if (price > 2 * pm || price > R) break;
            long k = Math.Min(d, R / price);
            total += 2 * k;
            R -= k * price;
        }

        total += R / pm;
        return (int)total;
    }
}