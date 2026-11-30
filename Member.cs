namespace SOLID_SRP;

public sealed class Member
{
    public Member(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public string Name { get; }
}
