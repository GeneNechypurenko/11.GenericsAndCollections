namespace Shop;

internal class Order
{
    public int Number { get; }
    public string Customer { get; }

    public Order(int number, string customer)
    {
        this.Number = number;
        this.Customer = customer;
    }

    public override string ToString() => $"№{this.Number}, {this.Customer}";
}
