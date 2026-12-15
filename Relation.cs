using Microsoft.CodeAnalysis;

public struct Relation
{
    public string Source;

    public string Target;

    public RelationTypeEnum Type;

    public Relation(
        string source, string target, RelationTypeEnum type
    )
    {
        this.Source = source;

        this.Target = target;

        this.Type = type;
    }
}
