using System;

using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public class TypesCollector
{
    private CSharpCompilation _compilation;

    private HashSet<INamedTypeSymbol> _types;

    private List<INamedTypeSymbol> _sortedTypes;

    public TypesCollector(
        CSharpCompilation compilation
    )
    {
        this._compilation = compilation;
    }

    public void Collect()
    {
        this._types = new (SymbolEqualityComparer.Default);

        IEnumerable<SyntaxTree> syntaxTrees =
            this._compilation.SyntaxTrees;

        foreach (SyntaxTree syntaxTree in syntaxTrees)
        {
            this._collectFromTree(syntaxTree);
        }

        this._sortTypes();
    }

    public List<INamedTypeSymbol> GetTypes()
    {
        List<INamedTypeSymbol> types = new (this._sortedTypes);

        return types;
    }

    private void _collectFromTree(SyntaxTree syntaxTree)
    {
        SemanticModel semanticModel =
            this._compilation.GetSemanticModel(syntaxTree);

        SyntaxNode root = syntaxTree.GetRoot();

        IEnumerable<SyntaxNode> nodes =
            root.DescendantNodes();

        foreach (SyntaxNode node in nodes)
        {
            bool isTypeDeclaration =
                node is BaseTypeDeclarationSyntax;

            if (isTypeDeclaration)
            {
                ISymbol symbol =
                    semanticModel.GetDeclaredSymbol(node);

                INamedTypeSymbol type = (INamedTypeSymbol)symbol;

                bool isDiagramType = this._isDiagramType(type);

                if (isDiagramType)
                {
                    this._types.Add(type);
                }
            }
        }
    }

    private bool _isDiagramType(INamedTypeSymbol type)
    {
        TypeKind typeKind = type.TypeKind;

        bool isClass = typeKind == TypeKind.Class;

        bool isInterface = typeKind == TypeKind.Interface;

        return isClass || isInterface;
    }

    private void _sortTypes()
    {
        this._sortedTypes = new (this._types);

        Comparison<INamedTypeSymbol> comparison =
            AuxSymbols.CompareTypes;

        this._sortedTypes.Sort(comparison);
    }
}
