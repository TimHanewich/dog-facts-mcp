## Inspecting via the Inspector
![inspecting](https://i.imgur.com/9ih0NCH.png)

Command to pass is:

```
dotnet run --project "C:\Users\timh\Downloads\dog-facts-mcp\stdio\src\DogFactsMCP.csproj"
```

So split it as the command (`dotnet`) and then the arguments after! **Make sure you pass the path of the .csproj file in quotes!**

However, every time that runs, it re-builds the project and can overlap with other clients you may be testing it on. Instead it is easier to first,

Build it:

```
dotnet build
```

And then provide the `.exe` file directly that the client can run

```
C:\Users\timh\Downloads\dog-facts-mcp\stdio\src\bin\Debug\net10.0\DogFactsMCP.exe
```

And in that case, just directly provide the path above as the command! (no quotes)

![connection](https://i.imgur.com/E1cQO5q.png)

Obviously that is using the latest `.exe` build of the project. So run `dotnet build` every time you want to test something new you added (also requires you to disconnect + reconnect in the inspector).

*Note: if you point your MCP Inspector directly at the build `.exe` file, it may have issues with using it while dotnet overwrites it. May best to build it, then copy and paste it somewhere else, then point the MCP inspector at that.*


## How to make this
First create the project:

```
dotnet new console
```

Then add these packages:
```
dotnet add package ModelContextProtocol
dotnet add package Microsoft.Extensions.Hosting
```