using System;

namespace W05.Library;

public class Member
{
    public string Id { get; }
    public string Name { get; }

    public Member(string id, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Id = id;
        Name = name;
    }
}
