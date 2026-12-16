# CSharpClassDiagramExtractor

A console tool that reads the C# code of a folder and writes a Mermaid class diagram with its classes, its interfaces and the relations between them.

## What it is for

A class diagram is a map of a project: it shows which classes exist and how they connect, which helps to understand the code, to plan changes and to explain the project to others. Generated from the code, this one can be redone after every change.

For a small project, or one easily divided into modules, with a diagram for each module's folder, the Mermaid diagram may be enough as it is: in a `mermaid` code block of a Markdown file, it is drawn by GitHub, as in this README. For larger projects, it is a starting point for more elaborate diagrams:

- Its text can be edited directly, to add members or notes, or to remove what is not needed.
- Its information, such as the classes and their relations, can be copied into another tool.
- It can be imported into some diagram tools: in draw.io, Arrange > Insert > Mermaid turns it into editable shapes, and in StarUML (version 7 or later), Tools > Generate Diagram by Mermaid turns it into model elements.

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

## What the diagram shows

The diagram follows the usual UML notation, with these differences:

- Only the classes and interfaces written in the folder read are drawn. Enums, structs and delegates are left out, and so are the types that the code only uses, such as Unity's `MonoBehaviour`.
- The boxes have only the names of the classes, with no attributes or methods, and the arrows have no labels or multiplicities.
- Interfaces and abstract classes have no mark: their boxes look like those of the other classes.
- The names have no type parameters, no namespace and no containing class: `Pool<Bullet>` and `Pool<Enemy>` point to the same box, `Pool`, and `Inventory.Slot` is just `Slot`.
- Associations also come from the generic arguments of a field's type, and not only from collections: a `UnityEvent<Foo>` field links its class to `Foo`.
- The code in inactive preprocessor branches (`#if`) is read too: the classes named there become dependencies of the class in which the branch is written.
- The file starts with a comment with the commit of the code read, a warning when its `.cs` files have uncommitted changes, and the limitations of the tool.
- Types and relations are sorted, so that two versions of the file can be compared as text.

## Limitations

- Classes with the same name, in different namespaces, assemblies or containing classes, are shown as one box, with the relations of all of them.
- No preprocessor symbol is defined, so the code inside `#if UNITY_EDITOR`, for example, is in an inactive branch. There, classes are found by their names in the text, and every relation found, even one from a field, is shown as a dependency.
- Inactive branches outside classes are ignored: a class written only in an inactive branch is not drawn, and when a class has two versions, one of them in an inactive branch (`#if`/`#else`), the relations that only that version has are lost.
- A dependency is not caught when neither the class name nor `var` is written, as in `Factory.Create().Run()`, extension methods or `using static`.

## Class diagram of this tool

The class diagram of this tool's own code, drawn in Visual Paradigm, with the classes arranged in an order that is easier to follow. The drawing shows the code of the latest commit in [its history](https://github.com/expn-pi/CSharpClassDiagramExtractor/commits/main/images/ClassDiagram.png), so it may lag behind the Mermaid diagram below:

![Class diagram of this tool, drawn in Visual Paradigm](images/ClassDiagram.png)

The same diagram, as the tool itself writes it, without the commit line of its header: it is kept up to date with the code, so it shows the code of the commit it is in:

```mermaid
%% Class diagram generated by CSharpClassDiagramExtractor
%% Shown: classes and interfaces, with dependencies only between classes with no other relation
%% Limitations:
%% - classes with the same name are shown as one
%% - in inactive preprocessor branches, classes are found by name only, and every relation found there is shown as a dependency
%% - inactive preprocessor branches outside classes are ignored
%% - a dependency is not caught when neither the class name nor var is written, as in Factory.Create().Run(), extension methods or using static
classDiagram
    class AuxGit
    class AuxSymbols
    class DiagramHeader
    class MermaidWriter
    class Program
    class RelationsCollector
    class SourceReader
    class TypesCollector

    DiagramHeader ..> AuxGit
    Program ..> AuxSymbols
    Program ..> DiagramHeader
    Program ..> MermaidWriter
    Program ..> RelationsCollector
    Program ..> SourceReader
    Program ..> TypesCollector
    RelationsCollector ..> AuxSymbols
    TypesCollector ..> AuxSymbols
```

## License

This project is licensed under the MIT License: see [LICENSE.md](LICENSE.md).
