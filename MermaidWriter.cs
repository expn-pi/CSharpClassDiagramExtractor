using System.Text;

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

        List<Relation> sortedRelations = new (this._relations);

        Comparison<Relation> comparison = this._compareRelations;

        sortedRelations.Sort(comparison);

        foreach (Relation relation in sortedRelations)
        {
            string firstName = this._getFirstName(relation);

            string secondName = this._getSecondName(relation);

            RelationTypeEnum relationType = relation.Type;

            string arrow = this._getArrow(relationType);

            string line =
                indent +
                firstName + " " + arrow + " " + secondName;

            builder.AppendLine(line);
        }
    }

    private int _compareRelations(
        Relation relation, Relation otherRelation
    )
    {
        string firstName = this._getFirstName(relation);

        string otherFirstName = this._getFirstName(otherRelation);

        int firstNamesComparison =
            String.CompareOrdinal(firstName, otherFirstName);

        RelationTypeEnum relationType = relation.Type;

        RelationTypeEnum otherRelationType = otherRelation.Type;

        int typeIndex = (int)relationType;

        int otherTypeIndex = (int)otherRelationType;

        int typesComparison = typeIndex.CompareTo(otherTypeIndex);

        string secondName = this._getSecondName(relation);

        string otherSecondName =
            this._getSecondName(otherRelation);

        int secondNamesComparison =
            String.CompareOrdinal(secondName, otherSecondName);

        bool isDifferentFirstName = firstNamesComparison != 0;

        bool isDifferentType = typesComparison != 0;

        if (isDifferentFirstName)
        {
            return firstNamesComparison;
        }
        else if (isDifferentType)
        {
            return typesComparison;
        }
        else
        {
            return secondNamesComparison;
        }
    }

    private string _getFirstName(Relation relation)
    {
        RelationTypeEnum relationType = relation.Type;

        bool isBaseFirst = this._getIsBaseFirst(relationType);

        if (isBaseFirst)
        {
            return relation.Target;
        }
        else
        {
            return relation.Source;
        }
    }

    private string _getSecondName(Relation relation)
    {
        RelationTypeEnum relationType = relation.Type;

        bool isBaseFirst = this._getIsBaseFirst(relationType);

        if (isBaseFirst)
        {
            return relation.Source;
        }
        else
        {
            return relation.Target;
        }
    }

    private bool _getIsBaseFirst(RelationTypeEnum relationType)
    {
        bool isGeneralization =
            relationType == RelationTypeEnum.Generalization;

        bool isRealization =
            relationType == RelationTypeEnum.Realization;

        return isGeneralization || isRealization;
    }

    private string _getArrow(RelationTypeEnum relationType)
    {
        switch (relationType)
        {
            case RelationTypeEnum.Generalization:

                return "<|--";

            case RelationTypeEnum.Realization:

                return "<|..";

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
