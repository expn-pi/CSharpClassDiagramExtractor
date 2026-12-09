using System;

using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public class Program
{
    public static void Main(string[] args)
    {
        string sourceFolder = args[0];

        string outputPath = args[1];

        SourceReader sourceReader = new (sourceFolder);

        sourceReader.Read();

        CSharpCompilation compilation =
            sourceReader.GetCompilation();

        TypesCollector typesCollector = new (compilation);

        typesCollector.Collect();

        List<INamedTypeSymbol> types = typesCollector.GetTypes();

        RelationsCollector relationsCollector =
            new (compilation, types);

        relationsCollector.Collect();

        List<Relation> relations =
            relationsCollector.GetRelations();

        DiagramHeader diagramHeader = new (sourceFolder);

        diagramHeader.Build();

        List<string> headerLines = diagramHeader.GetLines();

        MermaidWriter mermaidWriter =
            new (headerLines, types, relations, outputPath);

        mermaidWriter.Write();

        int typesCount = types.Count;

        int relationsCount = relations.Count;

        string message =
            "Types: " + typesCount +
            ", relations: " + relationsCount;

        Console.WriteLine(message);
    }
}
