using System;
using System.Collections.Generic;

namespace CampusParking;

public sealed class Statement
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
}
