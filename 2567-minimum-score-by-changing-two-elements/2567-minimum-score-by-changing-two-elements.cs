public class Solution
{
    public int MinimizeSum(int[] nums)
    {
        int n = nums.Length;
        int[] a = (int[])nums.Clone();
        Array.Sort(a);

        int r1 = a[n - 1] - a[2];   // викинули два найменші
        int r2 = a[n - 3] - a[0];   // викинули два найбільші
        int r3 = a[n - 2] - a[1];   // викинули найменший і найбільший

        return Math.Min(r1, Math.Min(r2, r3));
    }
}