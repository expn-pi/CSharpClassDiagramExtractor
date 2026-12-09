using System;
using System.IO;
using System.Text;

using System.Collections.Generic;

using Microsoft.CodeAnalysis;

public class MermaidWriter
{
    private const string INDENT = "    ";

    private const string COMMENT = "%% ";

    private List<string> _headerLines;

    private List<INamedTypeSymbol> _types;

    private List<Relation> _relations;

    private string _outputPath;

    public MermaidWriter(
        List<string> headerLines, List<INamedTypeSymbol> types,
        List<Relation> relations, string outputPath
    )
    {
        this._headerLines = headerLines;

        this._types = types;

        this._relations = relations;

        this._outputPath = outputPath;
    }

    public void Write()
    {
        StringBuilder builder = new ();

        this._appendHeader(builder);

        builder.AppendLine("classDiagram");

        this._appendTypes(builder);

        builder.AppendLine();

        this._appendRelations(builder);

        string text = builder.ToString();

        File.WriteAllText(this._outputPath, text);
    }

    private void _appendHeader(StringBuilder builder)
    {
        foreach (string headerLine in this._headerLines)
        {
            string line = MermaidWriter.COMMENT + headerLine;

            builder.AppendLine(line);
        }
    }

    private void _appendTypes(StringBuilder builder)
    {
        foreach (INamedTypeSymbol type in this._types)
        {
            string typeName = type.Name;

            string line =
                MermaidWriter.INDENT + "class " + typeName;

            builder.AppendLine(line);
        }
    }

    private void _appendRelations(StringBuilder builder)
    {
        foreach (Relation relation in this._relations)
        {
            INamedTypeSymbol source = relation.Source;

            INamedTypeSymbol target = relation.Target;

            RelationTypeEnum relationType = relation.Type;

            string sourceName = source.Name;

            string targetName = target.Name;

            string arrow = this._getArrow(relationType);

            string line =
                MermaidWriter.INDENT +
                sourceName + " " + arrow + " " + targetName;

            builder.AppendLine(line);
        }
    }

    private string _getArrow(RelationTypeEnum relationType)
    {
        switch (relationType)
        {
            case RelationTypeEnum.Generalization:

                return "--|>";

            case RelationTypeEnum.Realization:

                return "..|>";

            case RelationTypeEnum.Association:

                return "-->";

            case RelationTypeEnum.Dependency:

                return "..>";

            default:

                string message = "Relation type not found";

                throw new Exception(message);
        }
    }
}
