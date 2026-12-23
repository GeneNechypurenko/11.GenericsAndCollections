namespace Shop;

internal class Product
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        this.Name = name;
        this.Price = price;
    }

    public override string ToString() => $"{this.Name} — {this.Price} грн";
}
