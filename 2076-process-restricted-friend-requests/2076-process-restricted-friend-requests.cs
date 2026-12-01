public class Solution
{
    private int[] parent;

    private int Find(int x)
    {
        while (parent[x] != x)
        {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests)
    {
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;

        var result = new bool[requests.Length];

        for (int j = 0; j < requests.Length; j++)
        {
            int ru = Find(requests[j][0]);
            int rv = Find(requests[j][1]);

            if (ru == rv)
            {
                result[j] = true;
                continue;
            }

            bool ok = true;
            foreach (var r in restrictions)
            {
                int rx = Find(r[0]);
                int ry = Find(r[1]);
                if ((rx == ru && ry == rv) || (rx == rv && ry == ru))
                {
                    ok = false;
                    break;
                }
            }

            if (ok)
            {
                parent[ru] = rv;
                result[j] = true;
            }
        }

        return result;
    }
}