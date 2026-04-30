public class MyList
{
    private int[] _items;
    public  int   Count;

    public MyList()
    {
        _items = new int[4];
        Count  = 0;
    }

    public void Add(int item)
    {
        if (Count == _items.Length)
            Grow();

        _items[Count] = item;
        Count++;
    }

    public void AddRange(int[] items)
    {
        if (items == null)
            return;

        foreach (int item in items)
            Add(item);
    }

    public bool Remove(int item)
    {
        for (int i = 0; i < Count; i++)
        {
            if (_items[i] == item)
            {
                for (int j = i; j < Count - 1; j++)
                    _items[j] = _items[j + 1];

                Count--;
                return true;
            }
        }

        return false;
    }

    public bool TryGet(int index, out int value)
    {
        if (index < 0 || index >= Count)
        {
            value = 0;
            return false;
        }

        value = _items[index];
        return true;
    }

    private void Grow()
    {
        int[] newItems = new int[_items.Length * 2];

        for (int i = 0; i < _items.Length; i++)
            newItems[i] = _items[i];

        _items = newItems;
    }
}
