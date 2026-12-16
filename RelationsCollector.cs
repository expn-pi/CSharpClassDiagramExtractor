using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public class RelationsCollector
{
    #region Attributes

    private CSharpCompilation _compilation;

    private List<INamedTypeSymbol> _types;

    private HashSet<INamedTypeSymbol> _projectTypes;

    private Dictionary<string, INamedTypeSymbol>
        _projectTypesByName;

    private List<Relation> _relations;

    private HashSet<INamedTypeSymbol> _typeTargets;

    private SyntaxNode _declaration;

    #endregion

    #region PublicMethods

    public RelationsCollector(
        CSharpCompilation compilation, List<INamedTypeSymbol> types
    )
    {
        this._compilation = compilation;

        this._types = types;
    }

    public void Collect()
    {
        this._projectTypes =
            new (this._types, SymbolEqualityComparer.Default);

        this._mapTypesByName();

        this._relations = new ();

        foreach (INamedTypeSymbol type in this._types)
        {
            this._typeTargets =
                new (SymbolEqualityComparer.Default);

            this._collectInheritance(type);

            this._collectAssociations(type);

            this._collectDependencies(type);
        }
    }

    public List<Relation> GetRelations()
    {
        List<Relation> relations = new (this._relations);

        return relations;
    }

    #endregion

    #region PrivateMethods

    // Project types

    private void _mapTypesByName()
    {
        this._projectTypesByName = new ();

        foreach (INamedTypeSymbol type in this._types)
        {
            string typeName = type.Name;

            this._projectTypesByName[typeName] = type;
        }
    }

    // Inheritance

    private void _collectInheritance(INamedTypeSymbol type)
    {
        INamedTypeSymbol baseType = type.BaseType;

        bool isNotNull = baseType != null;

        if (isNotNull)
        {
            this._addRelation(
                type, baseType, RelationTypeEnum.Generalization
            );
        }

        RelationTypeEnum interfaceRelationType =
            this._getInterfaceRelationType(type);

        ImmutableArray<INamedTypeSymbol> interfaces =
            type.Interfaces;

        foreach (INamedTypeSymbol interfaceType in interfaces)
        {
            this._addRelation(
                type, interfaceType, interfaceRelationType
            );
        }
    }

    private RelationTypeEnum
        _getInterfaceRelationType(INamedTypeSymbol type)
    {
        bool isInterface = type.TypeKind == TypeKind.Interface;

        if (isInterface)
        {
            return RelationTypeEnum.Generalization;
        }
        else
        {
            return RelationTypeEnum.Realization;
        }
    }

    private void _addRelation(
        INamedTypeSymbol source, INamedTypeSymbol target,
        RelationTypeEnum relationType
    )
    {
        INamedTypeSymbol targetDefinition =
            target.OriginalDefinition;

        bool isProjectType =
            this._projectTypes.Contains(targetDefinition);

        if (isProjectType)
        {
            string sourceName = AuxSymbols.GetDiagramName(source);

            string targetName =
                AuxSymbols.GetDiagramName(targetDefinition);
            
            Relation relation =
                new (sourceName, targetName, relationType);

            this._relations.Add(relation);

            this._typeTargets.Add(targetDefinition);
        }
    }

    // Associations

    private void _collectAssociations(INamedTypeSymbol type)
    {
        HashSet<INamedTypeSymbol> targets =
            this._getFieldTargets(type);

        List<INamedTypeSymbol> sortedTargets = new (targets);

        Comparison<INamedTypeSymbol> comparison =
            AuxSymbols.CompareTypes;

        sortedTargets.Sort(comparison);

        this._addAssociations(type, sortedTargets);
    }

    private HashSet<INamedTypeSymbol>
        _getFieldTargets(INamedTypeSymbol type)
    {
        HashSet<INamedTypeSymbol> targets =
            new (SymbolEqualityComparer.Default);

        ImmutableArray<ISymbol> members = type.GetMembers();

        foreach (ISymbol member in members)
        {
            IFieldSymbol field = member as IFieldSymbol;

            bool isField = field != null;

            if (isField)
            {
                this._collectFieldTargets(field, targets);
            }
        }

        return targets;
    }
    
    private void _collectFieldTargets(
        IFieldSymbol field, HashSet<INamedTypeSymbol> targets
    )
    {
        bool isImplicitlyDeclared = field.IsImplicitlyDeclared;

        ISymbol associatedSymbol = field.AssociatedSymbol;

        bool isAutoPropertyField =
            associatedSymbol is IPropertySymbol;

        bool isAssociationField =
            !isImplicitlyDeclared || isAutoPropertyField;

        if (isAssociationField)
        {
            ITypeSymbol fieldType = field.Type;

            this._collectTypeTargets(fieldType, targets);
        }
    }

    private void _collectTypeTargets(
        ITypeSymbol typeSymbol, HashSet<INamedTypeSymbol> targets
    )
    {
        IArrayTypeSymbol arrayType =
            typeSymbol as IArrayTypeSymbol;

        bool isArray = arrayType != null;

        if (isArray)
        {
            ITypeSymbol elementType = arrayType.ElementType;

            this._collectTypeTargets(elementType, targets);
        }
        else
        {
            INamedTypeSymbol namedType =
                typeSymbol as INamedTypeSymbol;

            bool isNamedType = namedType != null;

            if (isNamedType)
            {
                this._collectNamedTypeTargets(namedType, targets);
            }
        }
    }

    private void _collectNamedTypeTargets(
        INamedTypeSymbol namedType,
        HashSet<INamedTypeSymbol> targets
    )
    {
        INamedTypeSymbol definition = namedType.OriginalDefinition;

        bool isProjectType =
            this._projectTypes.Contains(definition);

        if (isProjectType)
        {
            targets.Add(definition);
        }

        ImmutableArray<ITypeSymbol> typeArguments =
            namedType.TypeArguments;

        foreach (ITypeSymbol typeArgument in typeArguments)
        {
            this._collectTypeTargets(typeArgument, targets);
        }
    }

    private void _addAssociations(
        INamedTypeSymbol type, List<INamedTypeSymbol> sortedTargets
    )
    {
        foreach (INamedTypeSymbol target in sortedTargets)
        {
            this._addRelation(
                type, target, RelationTypeEnum.Association
            );
        }
    }
    
    // Dependencies

    private void _collectDependencies(INamedTypeSymbol type)
    {
        HashSet<INamedTypeSymbol> targets =
            new (SymbolEqualityComparer.Default);

        ImmutableArray<SyntaxReference> references =
            type.DeclaringSyntaxReferences;

        foreach (SyntaxReference reference in references)
        {
            SyntaxNode declaration = reference.GetSyntax();

            this._collectDeclarationTargets(declaration, targets);
        }

        targets.Remove(type);

        targets.ExceptWith(this._typeTargets);

        List<INamedTypeSymbol> sortedTargets = new (targets);

        Comparison<INamedTypeSymbol> comparison =
            AuxSymbols.CompareTypes;

        sortedTargets.Sort(comparison);

        string sourceName = AuxSymbols.GetDiagramName(type);

        RelationTypeEnum relationType =
            RelationTypeEnum.Dependency;

        foreach (INamedTypeSymbol target in sortedTargets)
        {
            string targetName = AuxSymbols.GetDiagramName(target);

            Relation relation =
                new (sourceName, targetName, relationType);

            this._relations.Add(relation);
        }
    }

    private void _collectDeclarationTargets(
        SyntaxNode declaration, HashSet<INamedTypeSymbol> targets
    )
    {
        SyntaxTree syntaxTree = declaration.SyntaxTree;

        SemanticModel semanticModel =
            this._compilation.GetSemanticModel(syntaxTree);

        this._declaration = declaration;

        Func<SyntaxNode, bool> descendIntoChildren =
            this._isOwnNode;

        IEnumerable<SyntaxNode> nodes =
            declaration.DescendantNodes(descendIntoChildren);

        foreach (SyntaxNode node in nodes)
        {
            bool isName = node is SimpleNameSyntax;

            if (isName)
            {
                this._collectNameTarget(
                    node, semanticModel, targets
                );
            }
        }

        TextSpan declarationSpan = declaration.Span;

        IEnumerable<SyntaxTrivia> triviaList =
            declaration.
                DescendantTrivia(
                    declarationSpan, descendIntoChildren
                );

        foreach (SyntaxTrivia trivia in triviaList)
        {
            this._collectTriviaTargets(trivia, targets);
        }

        this._collectNestedTypesTriviaTargets(
            declaration, targets
        );
    }

    private bool _isOwnNode(SyntaxNode node)
    {
        bool isDeclaration = node == this._declaration;

        bool isTypeDeclaration =
            node is BaseTypeDeclarationSyntax;

        return isDeclaration || !isTypeDeclaration;
    }

    private void _collectNameTarget(
        SyntaxNode node, SemanticModel semanticModel,
        HashSet<INamedTypeSymbol> targets
    )
    {
        SymbolInfo symbolInfo = semanticModel.GetSymbolInfo(node);

        ISymbol symbol = symbolInfo.Symbol;

        INamedTypeSymbol namedType = symbol as INamedTypeSymbol;

        bool isNamedType = namedType != null;

        if (isNamedType)
        {
            this._collectNamedTypeTargets(namedType, targets);
        }
    }

    // Inactive preprocessor branches

    private void _collectNestedTypesTriviaTargets(
        SyntaxNode declaration, HashSet<INamedTypeSymbol> targets
    )
    {
        IEnumerable<SyntaxNode> childNodes =
            declaration.ChildNodes();

        foreach (SyntaxNode childNode in childNodes)
        {
            bool isNestedType =
                childNode is BaseTypeDeclarationSyntax;

            if (isNestedType)
            {
                SyntaxTriviaList leadingTrivia =
                    childNode.GetLeadingTrivia();

                foreach (SyntaxTrivia trivia in leadingTrivia)
                {
                    this._collectTriviaTargets(trivia, targets);
                }
            }
        }
    }

    private void _collectTriviaTargets(
        SyntaxTrivia trivia, HashSet<INamedTypeSymbol> targets
    )
    {
        SyntaxKind triviaKind = trivia.Kind();

        bool isDisabledText =
            triviaKind == SyntaxKind.DisabledTextTrivia;

        if (isDisabledText)
        {
            string text = trivia.ToString();

            IEnumerable<SyntaxToken> tokens =
                SyntaxFactory.ParseTokens(text);

            foreach (SyntaxToken token in tokens)
            {
                this._collectTokenTarget(token, targets);
            }
        }
    }

    private void _collectTokenTarget(
        SyntaxToken token, HashSet<INamedTypeSymbol> targets
    )
    {
        SyntaxKind tokenKind = token.Kind();

        bool isIdentifier =
            tokenKind == SyntaxKind.IdentifierToken;

        string name = token.ValueText;

        bool isProjectTypeName =
            isIdentifier &&
            this._projectTypesByName.ContainsKey(name);

        if (isProjectTypeName)
        {
            INamedTypeSymbol type = this._projectTypesByName[name];

            targets.Add(type);
        }
    }

    #endregion
}
