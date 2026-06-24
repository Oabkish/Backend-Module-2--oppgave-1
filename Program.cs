// Del 2 first, where we create an interface

using System.Runtime.CompilerServices;

public interface IStorable<T>
{
    void Store (T item);
    T GetItem();
}

// Del 1 second, where we use the generic class withthe generic type <T>

public class Container<T> : IStorable<T>
{
private List<T> items = new List<T>();
public void Store (T item)
{
    items.Add(item);
}
public T GetItem()
    {
        return items[items.Count - 1];
    }
}

//Testing

class Program
{
    static void Main()
    {
        Container<string> box = new Container<string>();
        box.Store("Hello");
        box.Store("World");
        Console.WriteLine(box.GetItem()); 

        Container<int> numberBox = new Container<int>();
        numberBox.Store(42);
        Console.WriteLine(numberBox.GetItem()); 
    }
}
