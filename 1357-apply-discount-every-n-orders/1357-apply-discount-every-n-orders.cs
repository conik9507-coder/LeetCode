using System.Collections.Generic;

public class Cashier
{
    private readonly int n;
    private readonly int discount;
    private readonly Dictionary<int, int> priceById;
    private int count;

    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        this.n = n;
        this.discount = discount;
        priceById = new Dictionary<int, int>();
        for (int i = 0; i < products.Length; i++)
        {
            priceById[products[i]] = prices[i];
        }
        count = 0;
    }

    public double GetBill(int[] product, int[] amount)
    {
        count++;

        long subtotal = 0;
        for (int j = 0; j < product.Length; j++)
        {
            subtotal += (long)amount[j] * priceById[product[j]];
        }

        if (count % n == 0)
        {
            return subtotal * (100 - discount) / 100.0;
        }

        return subtotal;
    }
}