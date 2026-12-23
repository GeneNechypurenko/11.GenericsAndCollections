namespace Shop;

internal class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; }

    public Product(string name, decimal price, int stock)
    {
        this.Name = name;
        this.Price = price;
        this.Stock = stock;
    }

    public override string ToString() => $"{this.Name} — {this.Price} грн, на складі {this.Stock}";
}
