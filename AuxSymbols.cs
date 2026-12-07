using System;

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
}
