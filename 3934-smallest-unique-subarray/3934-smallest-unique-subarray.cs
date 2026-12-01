public class Solution
{
    private const long M1 = 1_000_000_007L;
    private const long M2 = 998_244_353L;
    private const long B1 = 100_003L;
    private const long B2 = 100_019L;

    private long[] h1, h2, p1, p2;

    public int SmallestUniqueSubarray(int[] nums)
    {
        int n = nums.Length;
        h1 = new long[n + 1];
        h2 = new long[n + 1];
        p1 = new long[n + 1];
        p2 = new long[n + 1];
        p1[0] = 1;
        p2[0] = 1;

        for (int i = 0; i < n; i++)
        {
            h1[i + 1] = (h1[i] * B1 + nums[i]) % M1;
            h2[i + 1] = (h2[i] * B2 + nums[i]) % M2;
            p1[i + 1] = p1[i] * B1 % M1;
            p2[i + 1] = p2[i] * B2 % M2;
        }

        int lo = 1, hi = n;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            if (HasUnique(mid, n)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private bool HasUnique(int L, int n)
    {
        var cnt = new Dictionary<long, int>();
        for (int i = 0; i + L <= n; i++)
        {
            long a = ((h1[i + L] - h1[i] * p1[L]) % M1 + M1) % M1;
            long b = ((h2[i + L] - h2[i] * p2[L]) % M2 + M2) % M2;
            long key = a * M2 + b;
            cnt[key] = cnt.TryGetValue(key, out int c) ? c + 1 : 1;
        }
        foreach (var v in cnt.Values)
            if (v == 1) return true;
        return false;
    }
}