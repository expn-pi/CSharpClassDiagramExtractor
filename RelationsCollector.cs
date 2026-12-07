using System;

using System.Collections.Generic;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;

public class RelationsCollector
{
    private List<INamedTypeSymbol> _types;

    private HashSet<INamedTypeSymbol> _projectTypes;

    private List<Relation> _relations;

    public RelationsCollector(List<INamedTypeSymbol> types)
    {
        this._types = types;
    }

    public void Collect()
    {
        this._projectTypes =
            new (this._types, SymbolEqualityComparer.Default);

        this._relations = new ();

        foreach (INamedTypeSymbol type in this._types)
        {
            this._collectInheritance(type);

            this._collectAssociations(type);
        }
    }

    public List<Relation> GetRelations()
    {
        List<Relation> relations = new (this._relations);

        return relations;
    }

    private void _collectInheritance(INamedTypeSymbol type)
    {
        INamedTypeSymbol baseType = type.BaseType;

        bool hasBaseType = baseType != null;

        if (hasBaseType)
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

    private RelationTypeEnum _getInterfaceRelationType(
        INamedTypeSymbol type
    )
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
            Relation relation =
                new (source, targetDefinition, relationType);

            this._relations.Add(relation);
        }
    }

    // Associations

    private void _collectAssociations(INamedTypeSymbol type)
    {
        HashSet<INamedTypeSymbol> targets =
            new (SymbolEqualityComparer.Default);

        ImmutableArray<ISymbol> members = type.GetMembers();

        foreach (ISymbol member in members)
        {
            IFieldSymbol field = member as IFieldSymbol;

            bool isDeclaredField =
                field != null && !field.IsImplicitlyDeclared;

            if (isDeclaredField)
            {
                ITypeSymbol fieldType = field.Type;

                this._collectTypeTargets(fieldType, targets);
            }
        }

        List<INamedTypeSymbol> sortedTargets = new (targets);

        Comparison<INamedTypeSymbol> comparison =
            AuxSymbols.CompareTypes;

        sortedTargets.Sort(comparison);

        foreach (INamedTypeSymbol target in sortedTargets)
        {
            Relation relation =
                new (type, target, RelationTypeEnum.Association);

            this._relations.Add(relation);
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
}
