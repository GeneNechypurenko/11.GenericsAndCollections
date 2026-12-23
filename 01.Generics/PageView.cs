namespace Shop;

internal static class PageView
{
    // Узагальнений метод: <T> стоїть після назви методу, а сам клас PageView — звичайний
    public static void Show<T>(string title, Page<T> page)
    {
        Console.WriteLine($"{title}, сторінка {page.Number} з {page.TotalPages}:");
        foreach (T item in page.Items)
        {
            Console.WriteLine($"   {item}");          // ToString є в кожного типу, а item.Price тут не скомпілюється
        }
    }
}
