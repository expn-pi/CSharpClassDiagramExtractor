# CSharpClassDiagramExtractor

Starting point for Claude to work on this project.

## The project

Facts, unless marked:
- A console tool that reads the C# code of a folder and writes a Mermaid class diagram with its classes, its interfaces and the relations between them.
- Its priority is Unity projects, but its core is plain C#: what is specific to Unity is little, such as the folders read and the preprocessor branches (decision).
- It was born to generate the class diagram of PANTHEON, another project of the author, but it does not depend on it. The author sees other uses for it.
- The author works alone. The repository is `C:\Data\Projects\CSharpClassDiagramExtractor`, on GitHub as `expn-pi/CSharpClassDiagramExtractor`.

## How to run

Facts, unless marked:
- In Rider, with two program arguments (Run > Edit Configurations > Program arguments): the folder of the code and the path of the output file, as in `<source folder> <output file>`.
- The console shows the number of types and of relations.
- Claude runs the tool in its cloud environment, on its copy of the repository (decision). Since that environment starts empty in each conversation, the .NET 10 SDK is installed again each time, from `builds.dotnet.microsoft.com`, and the packages come from `api.nuget.org`. Both sites are allowed in the author's account, in Configurações > Recursos > Sites permitidos. The permission also covers the Linux VM of the bridge.
- To test, Claude runs the tool on the C# code of other projects. That code is only data to be processed: this project's job is to generate simplified Mermaid diagrams, not to suggest changes to it (decision).
- The default is the repository `expn-pi/PANTHEONClient`, on GitHub. PANTHEON, larger and more complex, exists only on the author's computer (fact): to use it, the author connects its folder to the conversation, and Claude copies the `.cs` files to the cloud. Other public projects on GitHub, of the author or of other people, also serve (decision).
- In local work, Claude runs the tool in the Linux VM of the bridge. It builds a copy of the code in the session's folder, so that Rider's `bin` and `obj` stay untouched. When the tool reads a git repository in the author's folders, Claude runs it with `GIT_OPTIONAL_LOCKS=0`, so that `git status` does not try to write the index, which would need the delete permission (decision; see Git).

## The diagram

Decisions:
- Only classes and interfaces. Enums and structs are left out, so that the map shows what "runs".
- Relations:
  - generalization: a class inheriting from a class, or an interface from an interface;
  - realization: a class implementing an interface;
  - association: a field;
  - dependency: a local variable, a parameter, a created object, a static call or a return type.
- A dependency is drawn only between two classes with no other relation, since the other relations imply it. A generalization or realization is drawn together with an association, since neither implies the other, as in the Composite pattern.
- Associations look inside arrays and generic arguments (`List<Foo>`, `Dictionary<string, Foo>`, `UnityEvent<Foo>`).
- Dependencies come from every name of a class of the project written in the code of a class, resolved by Roslyn.
- In the inactive preprocessor branches, which Roslyn does not compile, the names of classes are found in the text, and become dependencies. This keeps the factories by platform connected to their implementations.
- Arrows to a generic class point to its definition, and the names are written without the type parameters. Nested classes are written without the name of the class that contains them.
- The file starts with a comment with the commit of the code read, a warning when its `.cs` files have uncommitted changes, and the limitations of the tool.
- Types and relations are sorted, so that two versions of the file can be compared as text.

## How the code is read

Decisions, unless marked:
- All the `.cs` files of the folder go into a single compilation, without the assemblies (`.asmdef`) and without Unity's libraries. Unity's types stay unresolved, which does not matter, since they are not drawn. This is simpler than opening Unity's `.csproj` files, which is what usually causes trouble with Roslyn.
- The cost: classes with the same name in different assemblies become one (fact).
- No preprocessor symbol is defined.

## Environment

Facts:
- Windows, Rider 2026.2, the .NET 10 SDK and `Microsoft.CodeAnalysis.CSharp` 5.12.0.
- Visual Studio 2022 does not work: it does not support .NET 10, and the installation of Visual Studio 2026 failed.
- The project was created in Rider as a Console project, without top-level statements, and with nullable reference types disabled, as in Unity's C#.
- AVG scans the new executable at every run, which freezes Rider for several seconds. An exception for the `bin` folder, in AVG, avoids it (optional).
- Git through TortoiseGit, on `main`, with the remote on GitHub.
- Tests are manual: running the tool on a real C# project and checking the numbers and some samples of the file against the code. There are no automated tests.
- Debugging is done with logs (`isDebug`), not with the debugger.

## Working with the author (read first)

Decisions, unless marked:
- Reply in Brazilian Portuguese. Everything written to the project folder is in English: code, identifiers, comments, documentation, commit messages and any other text.
- Use the English names of Rider's windows, panels and menus (Run, Edit Configurations, NuGet) and of other tools (TortoiseGit menus), never translated.
- Write plain Portuguese and avoid excessive anglicisms. Keep in English only names (classes, methods, panels) and well-established terms such as commit or push.
- The author leads the conversation. Answer what was asked and do not propose next steps unless asked. Scope warnings (below) are the exception.
- The author decides when nothing is left open. Claude decides it only when he asks.
- In any evaluation, Claude says what it could not evaluate, instead of guessing. It adds a short note, so that the author can guide it.
- Explain and instruct in small steps, one at a time. Avoid long answers that cover many topics, and never fill the screen with instructions.
- The author knows C# well, through Unity, but is new to Rider, to .NET outside Unity and to Roslyn (fact). Claude explains these subjects as they appear, with detailed instructions. After changing code, Claude says briefly what was done and why, so that the author keeps his command of the code.
- When unsure how a tool or a library behaves, research before instructing, and say what is confirmed and what is a guess.
- Do not assume: ask the author what will be done, how and why. Files he has not pointed out are not part of the task, even when they seem related to it.
- Do not repeat reminders the author already knows.
- Names and structure change often: re-read the current code instead of trusting earlier names, including the ones in this file.
- The project's decisions live only in this file. If Claude's memory disagrees with them, they win.
- One topic per conversation. When asked what changes in this file, reply with only the changed parts.
- If the conversation starts at medium reasoning effort or lower, Claude tells the author in its first reply, so that he can raise it.

## Changing the project

Decisions, unless marked:
- Edit files, or run git commands that change the repository, only with the author's permission, given in the same message. Claude may ask for that permission when it saves a lot of work.
- Change only what the task asks for. When Claude finds names with typos, it points them out and asks before fixing them.
- Keep the author's line breaks: never join lines he broke, even when the result would fit. He breaks lines so that he does not scroll sideways. New code is broken in the same way (see Code style).
- Line endings: when editing a file, keep the ones it already has, without mixing CRLF and LF in the same file. New files get CRLF in the author's folder, and LF in Claude's copy (see Git).
- Claude works on its own copy of the repository, in Claude's cloud environment, and delivers each task through a pull request. The pull request comes from a branch of its own (`claude/<task>`), created from GitHub's `main`. The author reviews and merges it on GitHub, and brings the change to his folder with a Pull in TortoiseGit.
- Local work, in the author's folder, happens only when he is working locally and asks for help. That work is finished, committed and pushed before Claude goes back to pull requests. The author commits and pushes it, unless he asks Claude to.
- In the author's folder, deleting files requires a permission, asked for once per conversation; git also needs it to delete its own `index.lock`.
- Claude may commit, with the author's permission, his small changes included (see Git). Claude can push only from its copy in the cloud, so a commit made in the author's folder has to be carried there first (fact).
- Documentation changes (this file) are made at the end of the conversation, or of a longer stretch of work, since decisions often change along the way. Before writing, Claude shows the Portuguese translation of what it will change.
- A task may take several conversations, and while it is being tested it can leave temporary files and changes behind (test outputs, copies, adjustments made while testing). They are not a subject for the conversation: Claude does not point them out or suggest committing, reverting, deleting or documenting them, since they are cleaned up at the end of the task. New files of this kind stay out of Claude's commits, with no mention. When the task really seems finished, Claude suggests a cleanup step, as an exception to not proposing next steps.

## Scope and simplicity

Decisions:
- Warn the author, even unasked, when something could be done more simply than the direction being taken, and flag appealing extras with a high implementation cost.
- Simpler never means hacks, unless the author chooses a temporary solution, which is then recorded in Pending, to be fixed as soon as possible. Judge maintainability over at least the medium term: putting each piece of code where it belongs is worth the time, because quick hacks make the code hard to extend and bugs hard to find.

## Engineering principles

Decisions:
- Maintainability over performance. Above several of the other rules, the code values low coupling, in the sense of being simple for a person to understand and change: the classes have few links between them. High cohesion: each class owns its domain and its rules.
- Exceptions, which many classes may know: data transport classes; very generic superclasses, which know no other classes; and utility classes that know few others, among them the classes with only static methods (such as `AuxSymbols`).
- In code and design proposals, organization comes before convenience.
- Methods trust each other: each assumes the others did their part. Avoid defensive checks inside methods, since they hide errors; use explicit, loud checks sparingly, in vulnerable or confusing spots.
- A class's methods may have an implicit order of use; do not add handling for misuse.
- Derived data, such as flags, is precomputed right after the processing that produces it, and kept in sync, instead of being computed on demand, not even in the getter.
- Each class keeps control of its own data and does the work on it. A common pattern: tell a class to compute, then collect its results through its getters, as each one is needed. The results of a class are collected, through its getters, by the class that holds it, which passes the data on to the others that need it; the helper classes of the same owner do not know each other. Getters of collections preferably return copies.
- Calls go down, events go up: a class calls the objects it holds directly; a part does not know who holds it, and notifies it through an event. Events and asynchronous methods are used only where they are needed.
- Singletons are welcome, mainly to save processing.
- Inheritance: a base class has only what all its subclasses use; what only some of them need goes to an object they hold. When a base class needs something that each subclass decides, it asks through a virtual method (Template Method) instead of keeping a copy that the subclasses push to it.
- The same method name in different classes is welcome.
- No field of a class is public. Plain data structs, such as `Relation`, are the exception.
- Stateless helpers are static classes with static methods only, with the `Aux` prefix (such as `AuxGit`).
- No method chaining: calls made on the result of the previous call, as in `list.Where(...).Select(...)`, or methods that return the object itself so that calls can be strung together.
- The author renames and refactors at every small change, and tests the implementations often.

## Code style

Decisions, unless marked:
- What most of the existing code does is the rule; when in doubt, ask.
- `this.` on every member access; static members go through the class name.
- A leading `_` on every private or protected member: fields and methods are in `_camelCase` (`_types`, `_collectInheritance`). Constants are in `UPPER_SNAKE_CASE`. Classes, public methods and enumerators are in `PascalCase`.
- Vertical code: it grows downward, not sideways.
  - Lines stay within 68 columns, counting a tab as 4, where Rider's visual guide is. Method declarations stay within 65 columns, as in the author's other projects, where the IDE adds an indicator after a collapsed method; whether Rider does the same is still to be tested (hypothesis).
  - When a line must be broken, the last line stays whole if possible: that is the point of breaking as early as possible. Before the last line, the breaks go in every suitable place: after the `=` of an assignment; in access paths, with the `.` at the end of the line, up to the called method; and after the `(` of a call or signature. In a call, the break at the `.` comes before the break at the `(`, whether the `.` follows an object or a static class. There is never a break after `this.`.
  - Arguments and parameters go grouped, as many as fit in each line, or one per line when that makes something complicated easier to read; the same goes for the parts of a broken string concatenation.
  - When a method declaration does not fit in one line and its return type is not `void`, the first break may come after the return type, if the name and the parameters fit together in the next line.
  - No inline conditionals (one-line `if`, ternary operator) or several statements per line. Braces on every `if` and `else`.
  - Blank lines separate statements, or small groups of related ones.
  - Conditions go into named booleans before the `if` (`bool isNotNull = baseType != null;`, then `if (isNotNull)`).
  - When an `if` returns and the other outcome is also a return, that return goes in an `else`, not after the `if`.
  - Object constructions and calls go into named temporaries before being passed as arguments; simple literals may go directly.
  - Each line is extremely simple to understand, with as few indirections and embedded operations as possible. A member access or an array element goes into a temporary before going into a calculation or an index; the result of a call goes into a temporary before being assigned to an array element; and an array element gets no compound operator, such as `+=`: its current value goes into a temporary, the calculation into another line, and the assignment into one more.
  - The spacing and the breaks in the header of a `for` are free.
- Strings are joined with `+`, with no interpolation (`$"..."`). The type is explicit in the declaration of variables and fields, with no `var`, and implicit in the instantiation, with `new ()`, whenever possible. Arrays keep the type, since `new ()` does not create arrays.
- Indentation may mix tabs and spaces, as the IDEs leave it; do not convert it.
- Few comments. Section comments group the methods by subject (`// Associations`).
- One class per file, with the same name. Enumerators and structs go in files apart from the classes, never inside them; they may share a file with each other.
- Large classes group their members in `#region` blocks, as a navigation aid: `Attributes`, `PublicMethods`, `ProtectedMethods` and `PrivateMethods`, in this order. A region is worth it only when its part of the class already has a lot of code.
- Name prefixes with a fixed meaning: `Abstract*` for abstract classes, `I*` for interfaces and `Aux*` for static helpers.
- Booleans start with `is`, negations included (`isNotNull`, `isNotEmpty`).
- No properties: getters and setters are methods; for booleans, `GetIsX()`.
- Success and a value come back together in a tuple, `(bool, T)`.
- A method that logs starts with a local `bool isDebug = false;`, and its `Console.WriteLine` calls go inside `if (isDebug)`, so that the logs of each method can be turned on alone. Log messages start with the class name.

## Git

Decisions, unless marked:
- `.gitignore` is a whitelist: everything is ignored, except the kinds of file it lists (`.gitignore`, `.sln`, `.csproj`, `.cs`, `global.json` and `.md`). `bin/`, `obj/` and `.idea/` are never versioned, even with allowed files inside. A new kind of file is versioned only through a new rule.
- Line endings: in the repository and in Claude's copy, text files have LF; in the author's folder, CRLF. In local work, the git that Claude uses runs in a Linux VM, through the bridge, and does not read Git for Windows' configuration (fact), so `core.autocrlf=true` is in the configuration of the author's copy, and both gits see the files the same way. The C# files are UTF-8 with BOM, as Rider creates them (fact).
- The repository's configuration also has the author's name and e-mail. So the author is the author of every commit, and Claude appears in the `Co-Authored-By` line at the end of its messages, with the `Claude-Session` line, both asked for by the Claude app.
- Claude commits, or opens a pull request, only with the author's permission. When asking for it, Claude shows the commit message, or the pull request's title and description, and lists the files, pointing out any it would rather leave out, and why. A commit takes everything changed, the author's small changes included, except the new temporary files of a task in progress.
- In the author's folder, commands that change the index (`git add`, `git commit`, `git rm --cached`, `git mv`) need the delete permission on the folder, because git deletes its own `index.lock` (fact).
- In TortoiseGit's commit dialog, new files appear as "unversioned" and usually come unchecked. Check that they are checked (fact).
- Commit messages are in English. Title: one sentence in the passive voice, with the main change. Body: items with hyphens, where the number of hyphens indicates the level (`-`, `--`, `---`), by class, with the role of each new class and the changes in the existing ones. No pending lists in commit messages; they go in Pending.
- The title and the description of pull requests follow the rules of the commit messages. The description ends with the lines asked for by the Claude app.

## Pending

- Test whether Rider adds an indicator after a collapsed method, to confirm the column limit of method declarations (see Code style).

## Maintaining this file

Decisions:
- This file holds only what every conversation needs and cannot learn from the code: how to work with the author, rules, conventions, environment, and the decisions of the tool with their reasons.
- Its rules are this project's own, and evolve apart from those of the author's other projects. The author decides what each project brings from the others' rules.
- If this file grows too much, an area's decisions go to a file of its own in `Docs/`, listed here.
- The documentation records what is being done and why, not a diary.
- Each statement is marked as a fact, a decision or a hypothesis. When all the statements of a section are of the same type, the mark may come only once, for the whole section. When the type is not clear, Claude asks, without hesitating.
- Objectives are decisions. Claude suggests changing an objective only when it seems truly unviable, and not just because a method failed. The author decides.
- What the code shows (class roles, members, call order) is not described here: read the code.
- When a decision changes, rewrite or remove the text it replaces instead of adding to it.
- Markdown files: one line per paragraph or list item, never wrapped by hand.
