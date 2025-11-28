using System;
using System.Collections.Generic;

public class MyPriorityQueue<T> where T : IComparable<T>
{
    private T[] heap;
    private int size;
    private Comparer<T> comparer;

 
    public MyPriorityQueue()
    {
        heap = new T[11];
        size = 0;
        comparer = Comparer<T>.Default;
    }

    public MyPriorityQueue(T[] a)
    {
        heap = new T[a.Length];
        size = a.Length;
        comparer = Comparer<T>.Default;
        Array.Copy(a, heap, a.Length);
        BuildHeap();
    }

    public MyPriorityQueue(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Емкость не может быть отрицательной");

        heap = new T[initialCapacity];
        size = 0;
        comparer = Comparer<T>.Default;
    }

    public MyPriorityQueue(int initialCapacity, Comparer<T> comparator)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Емкость не может быть отрицательной");

        if (comparator == null)
            throw new ArgumentNullException(nameof(comparator), "Компаратор не может быть null");

        heap = new T[initialCapacity];
        size = 0;
        comparer = comparator;
    }

    public MyPriorityQueue(MyPriorityQueue<T> other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other), "Исходная очередь не может быть null");

        heap = new T[other.heap.Length];
        size = other.size;
        comparer = other.comparer;
        Array.Copy(other.heap, heap, size);
    }


    public void Add(T e)
    {
        if (size == heap.Length)
        {
            int newCapacity = heap.Length < 64 ? heap.Length * 2 : (int)(heap.Length * 1.5);
            Array.Resize(ref heap, newCapacity);
        }

        heap[size] = e;
        ShiftUp(size);
        size++;
    }

    public void AddAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (T item in a)
        {
            Add(item);
        }
    }

    public void Clear()
    {
        size = 0;
        Array.Clear(heap, 0, heap.Length);
    }

    public bool Contains(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < size; i++)
            {
                if (heap[i] == null)
                    return true;
            }
        }
        else
        {
            for (int i = 0; i < size; i++)
            {
                if (o.Equals(heap[i]))
                    return true;
            }
        }
        return false;
    }

    public bool ContainsAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (T item in a)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }

    public bool IsEmpty()
    {
        return size == 0;
    }

    public bool Remove(object o)
    {
        int index = -1;

        if (o == null)
        {
            for (int i = 0; i < size; i++)
            {
                if (heap[i] == null)
                {
                    index = i;
                    break;
                }
            }
        }
        else
        {
            for (int i = 0; i < size; i++)
            {
                if (o.Equals(heap[i]))
                {
                    index = i;
                    break;
                }
            }
        }

        if (index == -1)
            return false;

        RemoveAt(index);
        return true;
    }

    public bool RemoveAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        bool modified = false;
        foreach (T item in a)
        {
            while (Remove(item))
            {
                modified = true;
            }
        }
        return modified;
    }

    public bool RetainAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        var retainSet = new HashSet<T>(a);
        bool modified = false;

        for (int i = size - 1; i >= 0; i--)
        {
            if (!retainSet.Contains(heap[i]))
            {
                RemoveAt(i);
                modified = true;
            }
        }

        return modified;
    }

    public int Size()
    {
        return size;
    }

    public T[] ToArray()
    {
        T[] result = new T[size];
        Array.Copy(heap, result, size);
        return result;
    }

    public T[] ToArray(T[] a)
    {
        if (a == null)
            return ToArray();

        if (a.Length < size)
        {
            return ToArray();
        }

        Array.Copy(heap, a, size);

        if (a.Length > size)
        {
            Array.Clear(a, size, a.Length - size);
        }

        return a;
    }

    public T Element()
    {
        if (size == 0)
            throw new InvalidOperationException("Очередь пуста");
        return heap[0];
    }

    public bool Offer(T obj)
    {
        try
        {
            Add(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public T Peek()
    {
        if (size == 0)
            return default(T);
        return heap[0];
    }

    public T Poll()
    {
        if (size == 0)
            return default(T);

        T result = heap[0];
        RemoveAt(0);
        return result;
    }

    private void BuildHeap()
    {
        for (int i = (size / 2) - 1; i >= 0; i--)
            Heapify(i);
    }

    private void Heapify(int i)
    {
        int smallest = i;
        int left = 2 * i + 1;
        int right = 2 * i + 2;

        if (left < size && comparer.Compare(heap[left], heap[smallest]) < 0)
            smallest = left;

        if (right < size && comparer.Compare(heap[right], heap[smallest]) < 0)
            smallest = right;

        if (smallest != i)
        {
            Swap(i, smallest);
            Heapify(smallest);
        }
    }

    private void ShiftUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (comparer.Compare(heap[index], heap[parent]) >= 0)
                break;

            Swap(index, parent);
            index = parent;
        }
    }

    private void RemoveAt(int index)
    {
        heap[index] = heap[size - 1];
        size--;

        if (index < size)
        {
            Heapify(index);
            if (index > 0 && comparer.Compare(heap[index], heap[(index - 1) / 2]) < 0)
            {
                ShiftUp(index);
            }
        }
    }

    private void Swap(int i, int j)
    {
        T temp = heap[i];
        heap[i] = heap[j];
        heap[j] = temp;
    }

    public int Count => size;
    public int Capacity => heap.Length;
}
class Program
{
    static void Main()
    {
        MyPriorityQueue<int> queue = new MyPriorityQueue<int>();


        queue.Add(5);
        queue.Add(3);
        queue.Add(8);
        queue.Offer(1);

        Console.WriteLine($"Размер: {queue.Size()}");
        Console.WriteLine($"Просмотр: {queue.Peek()}");
        Console.WriteLine($"Элемент: {queue.Element()}");


        int[] array = queue.ToArray();
        Console.WriteLine($"Массив: {string.Join(", ", array)}");


        Console.WriteLine($"Извлечение: {queue.Poll()}");
        Console.WriteLine($"Содержит 3: {queue.Contains(3)}");


        int[] toRemove = { 3, 5 };
        queue.RemoveAll(toRemove);
        Console.WriteLine($"Размер после удаления: {queue.Size()}");
    }
}