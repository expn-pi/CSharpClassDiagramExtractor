using System;
using System.IO;
using System.Reflection;

using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public class SourceReader
{
    private const string COMPILATION_NAME = "SourceCode";

    private string _sourceFolder;

    private CSharpCompilation _compilation;

    public SourceReader(string sourceFolder)
    {
        this._sourceFolder = sourceFolder;
    }

    public void Read()
    {
        List<SyntaxTree> syntaxTrees = this._parseFiles();

        MetadataReference coreReference =
            this._getCoreReference();

        MetadataReference[] references =
            new MetadataReference[] { coreReference };

        CSharpCompilationOptions options =
            new (OutputKind.DynamicallyLinkedLibrary);

        this._compilation =
            CSharpCompilation.
                Create(
                    SourceReader.COMPILATION_NAME,
                    syntaxTrees, references, options
                );
    }

    public CSharpCompilation GetCompilation()
    {
        return this._compilation;
    }

    private List<SyntaxTree> _parseFiles()
    {
        string[] filePaths =
            Directory.
                GetFiles(
                    this._sourceFolder, "*.cs",
                    SearchOption.AllDirectories
                );

        List<SyntaxTree> syntaxTrees = new ();

        int filePathsLength = filePaths.Length;

        for (int i = 0; i < filePathsLength; i++)
        {
            string filePath = filePaths[i];

            string text = File.ReadAllText(filePath);

            SyntaxTree syntaxTree =
                CSharpSyntaxTree.
                    ParseText(text, null, filePath);

            syntaxTrees.Add(syntaxTree);
        }

        return syntaxTrees;
    }

    private MetadataReference _getCoreReference()
    {
        Type objectType = typeof(object);

        Assembly coreAssembly = objectType.Assembly;

        string coreLocation = coreAssembly.Location;

        return MetadataReference.CreateFromFile(coreLocation);
    }
}
