using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace CampusParking;

public sealed class Statement : IEnumerable<IBillable>
{
    private readonly List<IBillable> _items = new();

    public string Customer { get; }
    public int Count => _items.Count;

    public Statement(string customer)
    {
        if (string.IsNullOrWhiteSpace(customer))
        {
            throw new ArgumentException("Customer cannot be empty or whitespace.", nameof(customer));
        }

        Customer = customer.Trim();
    }

    public void Add(IBillable item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        _items.Add(item);
    }

    public decimal Total()
    {
        decimal total = 0m;
        foreach (IBillable item in _items)
        {
            total += item.Amount;
        }

        return total;
    }

    public List<IBillable> SortedBy(IComparer<IBillable> comparer)
    {
        if (comparer is null)
        {
            throw new ArgumentNullException(nameof(comparer));
        }

        return _items
            .OrderBy(item => item, comparer)
            .ToList();
    }

    public IEnumerator<IBillable> GetEnumerator() => _items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
