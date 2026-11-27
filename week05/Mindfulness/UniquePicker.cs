using System;
using System.Collections.Generic;

// Hands out items in random order and doesn't repeat one until every item has been used
public class UniquePicker
{
    private List<string> _allItems;
    private List<string> _unusedItems;
    private Random _random = new Random();

    public UniquePicker(List<string> items)
    {
        _allItems = items;
        _unusedItems = new List<string>(items);
    }

    public string Next()
    {
        if (_unusedItems.Count == 0)
        {
            _unusedItems = new List<string>(_allItems);
        }

        int index = _random.Next(_unusedItems.Count);
        string item = _unusedItems[index];
        _unusedItems.RemoveAt(index);
        return item;
    }
}