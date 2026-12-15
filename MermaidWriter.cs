using System.Text;

using Microsoft.CodeAnalysis;

public class MermaidWriter
{
    private const string INDENT = "    ";

    private const string COMMENT = "%% ";

    private List<string> _headerLines;

    private List<string> _typesNames;

    private List<Relation> _relations;

    private string _outputPath;

    public MermaidWriter(
        List<string> headerLines, List<string> typesNames,
        List<Relation> relations, string outputPath
    )
    {
        this._headerLines = headerLines;

        this._typesNames = typesNames;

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
        string comment = MermaidWriter.COMMENT;
        
        foreach (string headerLine in this._headerLines)
        {
            string line = comment + headerLine;

            builder.AppendLine(line);
        }
    }

    private void _appendTypes(StringBuilder builder)
    {
        string indent = MermaidWriter.INDENT;
        
        foreach (string typeName in this._typesNames)
        {
            string line = indent + "class " + typeName;

            builder.AppendLine(line);
        }
    }

    private void _appendRelations(StringBuilder builder)
    {
        string indent = MermaidWriter.INDENT;

        foreach (Relation relation in this._relations)
        {
            string sourceName = relation.Source;

            string targetName = relation.Target;

            RelationTypeEnum relationType = relation.Type;

            string arrow = this._getArrow(relationType);

            string line =
                indent +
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
