using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public class Program
{
    public static void Main(string[] args)
    {
        string sourceFolder = args[0];

        string outputPath = args[1];

        CSharpCompilation compilation =
            Program._getCompilation(sourceFolder);

        List<INamedTypeSymbol> types =
            Program._getTypes(compilation);

        List<Relation> relations =
            Program._getRelations(compilation, types);

        List<string> headerLines =
            Program._getHeaderLines(sourceFolder);

        Program.
            _writeDiagram(
                outputPath, headerLines, types, relations
            );
    }

    private static CSharpCompilation
        _getCompilation(string sourceFolder)
    {
        SourceReader sourceReader = new (sourceFolder);

        sourceReader.Read();

        return sourceReader.GetCompilation();
    }
    
    private static List<INamedTypeSymbol>
        _getTypes(CSharpCompilation compilation)
    {
        TypesCollector typesCollector = new (compilation);

        typesCollector.Collect();

        return typesCollector.GetTypes();
    }
    
    private static List<Relation>
        _getRelations(
            CSharpCompilation compilation,
            List<INamedTypeSymbol> types
        )
    {
        RelationsCollector relationsCollector =
            new (compilation, types);

        relationsCollector.Collect();

        return relationsCollector.GetRelations();
    }
    
    private static List<string>
        _getHeaderLines(string sourceFolder)
    {
        DiagramHeader diagramHeader = new (sourceFolder);

        diagramHeader.Build();

        return diagramHeader.GetLines();
    }

    private static void _writeDiagram(
        string outputPath, List<string> headerLines,
        List<INamedTypeSymbol> types, List<Relation> relations 
    )
    {
        bool isDebug = true;
        
        List<string> typesNames =
            AuxSymbols.GetDiagramNames(types);
        
        MermaidWriter mermaidWriter =
            new (headerLines, typesNames, relations, outputPath);

        mermaidWriter.Write();

        if (isDebug)
        {
            int typesCount = types.Count;

            int relationsCount = relations.Count;

            string message =
                "Program:\tTypes:\t" + typesCount +
                "\t,\trelations: " + relationsCount;

            Console.WriteLine(message);    
        }
    }
}
