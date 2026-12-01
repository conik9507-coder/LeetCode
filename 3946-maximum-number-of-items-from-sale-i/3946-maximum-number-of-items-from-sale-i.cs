public class Solution
{
    public int MaximumSaleItems(int[][] items, int budget)
    {
        int n = items.Length;
        int[] cost = new int[n];
        int[] val = new int[n];
        int pm = int.MaxValue;

        for (int i = 0; i < n; i++)
        {
            int d = 0;
            for (int j = 0; j < n; j++)
            {
                if (j != i && items[j][0] % items[i][0] == 0) d++;
            }
            cost[i] = items[i][1];
            val[i] = 1 + d;
            if (cost[i] < pm) pm = cost[i];
        }

        int[] dp = new int[budget + 1];
        for (int i = 0; i < n; i++)
        {
            for (int s = budget; s >= cost[i]; s--)
            {
                int cand = dp[s - cost[i]] + val[i];
                if (cand > dp[s]) dp[s] = cand;
            }
        }

        int best = 0;
        for (int s = 0; s <= budget; s++)
        {
            best = System.Math.Max(best, dp[s] + (budget - s) / pm);
        }
        return best;
    }
}