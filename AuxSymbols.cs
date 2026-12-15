using Microsoft.CodeAnalysis;

public static class AuxSymbols
{
    public static int CompareTypes(
        INamedTypeSymbol type, INamedTypeSymbol otherType
    )
    {
        string typeName = type.ToDisplayString();

        string otherTypeName = otherType.ToDisplayString();

        return String.CompareOrdinal(typeName, otherTypeName);
    }

    public static string GetDiagramName(INamedTypeSymbol type)
    {
        return type.Name;
    }

    public static List<string>
        GetDiagramNames(List<INamedTypeSymbol> types)
    {
        List<string> typesNames = new ();

        foreach (INamedTypeSymbol type in types)
        {
            string typeName = AuxSymbols.GetDiagramName(type);

            typesNames.Add(typeName);
        }

        return typesNames;
    }
}
