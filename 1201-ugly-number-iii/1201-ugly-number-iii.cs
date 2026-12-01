public class Solution
{
    public int NthUglyNumber(int n, int a, int b, int c)
    {
        long A = a, B = b, C = c;
        long ab = Lcm(A, B);
        long ac = Lcm(A, C);
        long bc = Lcm(B, C);
        long abc = Lcm(ab, C);

        long lo = 1, hi = 2_000_000_000L;
        while (lo < hi)
        {
            long mid = lo + (hi - lo) / 2;
            long count = mid / A + mid / B + mid / C
                       - mid / ab - mid / ac - mid / bc
                       + mid / abc;
            if (count >= n) hi = mid;
            else lo = mid + 1;
        }
        return (int)lo;
    }

    private static long Gcd(long x, long y)
    {
        while (y != 0)
        {
            long t = x % y;
            x = y;
            y = t;
        }
        return x;
    }

    private static long Lcm(long x, long y) => x / Gcd(x, y) * y;
}