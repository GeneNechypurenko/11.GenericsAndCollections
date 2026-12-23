namespace Shop;

internal class Cart
{
    // Список приватний: змінити кошик можна лише через Add і Remove
    private List<Product> items = new List<Product>();

    public int Count => this.items.Count;

    public decimal Total
    {
        get
        {
            decimal total = 0;
            foreach (Product item in this.items)
            {
                total += item.Price;
            }
            return total;
        }
    }

    public void Add(Product product) => this.items.Add(product);

    // false — такого товару в кошику немає
    public bool Remove(string name)
    {
        Product? found = this.items.Find(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase));
        if (found is null)
        {
            return false;
        }
        this.items.Remove(found);                     // прибирає один товар, навіть якщо в кошику дві однакові мишки
        return true;
    }
}
