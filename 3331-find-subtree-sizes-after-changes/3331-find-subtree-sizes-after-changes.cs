public class Solution
{
    public int[] FindSubtreeSizes(int[] parent, string s)
    {
        int n = parent.Length;

        // Початкове дерево: списки дітей через head/nxt
        int[] head = new int[n];
        int[] nxt = new int[n];
        Array.Fill(head, -1);
        for (int i = 1; i < n; i++)
        {
            nxt[i] = head[parent[i]];
            head[parent[i]] = i;
        }

        int[] last = new int[26];
        Array.Fill(last, -1);

        int[] np = new int[n];     // нові батьки
        int[] prev = new int[n];   // збережене значення last[c] для відновлення
        int[] it = new int[n];     // вказівник на наступну дитину
        int[] stack = new int[n];
        int sp = 0;

        np[0] = -1;
        int c0 = s[0] - 'a';
        prev[0] = last[c0];
        last[c0] = 0;
        it[0] = head[0];
        stack[sp++] = 0;

        while (sp > 0)
        {
            int x = stack[sp - 1];
            if (it[x] != -1)
            {
                int ch = it[x];
                it[x] = nxt[ch];

                int c = s[ch] - 'a';
                prev[ch] = last[c];
                np[ch] = prev[ch] != -1 ? prev[ch] : parent[ch];
                last[c] = ch;
                it[ch] = head[ch];
                stack[sp++] = ch;
            }
            else
            {
                last[s[x] - 'a'] = prev[x];
                sp--;
            }
        }

        // Нове дерево
        int[] head2 = new int[n];
        int[] nxt2 = new int[n];
        Array.Fill(head2, -1);
        for (int i = 1; i < n; i++)
        {
            nxt2[i] = head2[np[i]];
            head2[np[i]] = i;
        }

        // BFS-порядок
        int[] order = new int[n];
        int qh = 0, qt = 0;
        order[qt++] = 0;
        while (qh < qt)
        {
            int x = order[qh++];
            for (int ch = head2[x]; ch != -1; ch = nxt2[ch])
                order[qt++] = ch;
        }

        // Розміри піддерев
        int[] size = new int[n];
        Array.Fill(size, 1);
        for (int i = n - 1; i > 0; i--)
        {
            int x = order[i];
            size[np[x]] += size[x];
        }

        return size;
    }
}