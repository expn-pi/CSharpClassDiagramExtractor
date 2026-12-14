# CSharpClassDiagramExtractor

A console tool that reads the C# code of a folder and writes a Mermaid class diagram with its classes, its interfaces and the relations between them.

## Requirements

- The .NET 10 SDK.
- git: the tool calls it to write, in the diagram's header, the commit of the code read.

## How to run

Clone the repository and, from its folder, run the tool with the folder of the code to read and the path of the output file:

```
git clone https://github.com/expn-pi/CSharpClassDiagramExtractor
cd CSharpClassDiagramExtractor
dotnet run -- <source folder> <output file>
```

On the first run, `dotnet` also downloads the Roslyn package from `api.nuget.org`. The console shows the number of types and of relations.

In an IDE, the same two arguments go in the program arguments of the run configuration (in Rider: Run > Edit Configurations > Program arguments).

### In a Claude cloud environment

The environment starts empty in each conversation, so the .NET 10 SDK is installed first, with the official script:

```
curl -sSL -o dotnet-install.sh https://builds.dotnet.microsoft.com/dotnet/scripts/v1/dotnet-install.sh
bash dotnet-install.sh --channel 10.0 --install-dir ~/.dotnet
export PATH=~/.dotnet:$PATH
```

The account's network settings must allow `builds.dotnet.microsoft.com` and `api.nuget.org`. After that, the commands above work as they are.
