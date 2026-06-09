using eCommerceClient.Model;

public class CartService
{
    public List<Product> Items { get; set; } = new();

    public void Add(Product product)
    {
        Items.Add(product);
    }

    public decimal Total()
    {
        return Items.Sum(x => x.Price);
    }

    public void Clear()
    {
        Items.Clear();
    }
}