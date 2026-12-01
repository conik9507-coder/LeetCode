public class ProductOfNumbers
{
    private List<int> prefix;

    public ProductOfNumbers()
    {
        prefix = new List<int> { 1 };
    }

    public void Add(int num)
    {
        if (num == 0)
        {
            prefix.Clear();
            prefix.Add(1);
        }
        else
        {
            prefix.Add(prefix[prefix.Count - 1] * num);
        }
    }

    public int GetProduct(int k)
    {
        int size = prefix.Count;
        if (k >= size) return 0;
        return prefix[size - 1] / prefix[size - 1 - k];
    }
}