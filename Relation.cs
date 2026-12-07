using Microsoft.CodeAnalysis;

public struct Relation
{
    public INamedTypeSymbol Source;

    public INamedTypeSymbol Target;

    public RelationTypeEnum Type;

    public Relation(
        INamedTypeSymbol source, INamedTypeSymbol target,
        RelationTypeEnum type
    )
    {
        this.Source = source;

        this.Target = target;

        this.Type = type;
    }
}
