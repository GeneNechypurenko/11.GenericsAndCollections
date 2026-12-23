namespace Shop;

// Одна сторінка довгого списку. T — «якийсь тип»: який саме, вирішує той, хто створює об'єкт (Page<Product>, Page<Order>).
// Усередині класу T пишуть там, де зазвичай стоїть назва типу
internal class Page<T>
{
    public T[] Items { get; }
    public int Number { get; }
    public int TotalPages { get; }

    public Page(T[] allItems, int number, int size)
    {
        if (size < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "На сторінці має бути хоча б один елемент");
        }
        // Ділення з округленням угору: 7 товарів по 3 — це 3 сторінки. Порожній список — одна порожня сторінка
        this.TotalPages = Math.Max(1, (allItems.Length + size - 1) / size);
        if (number < 1 || number > this.TotalPages)
        {
            throw new ArgumentOutOfRangeException(nameof(number), $"Сторінки {number} немає, усього сторінок: {this.TotalPages}");
        }
        this.Number = number;
        int start = (number - 1) * size;
        int end = Math.Min(start + size, allItems.Length);   // остання сторінка може бути неповною
        this.Items = allItems[start..end];
    }
}
