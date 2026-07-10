# Dog Facts MCP Server

## How I Built This
Step 1: create new web server (ASP.NET)

```
dotnet new web --name "DogFactsMCP" --output .
```

Step 2: add MCP Server package

```
dotnet add package ModelContextProtocol.AspNetCore
```

Use the `ModelContextProtocol.AspNetCore`, not `ModelContextProtocol` for HTTP-based servers using ASP.NET Core. The standard `ModelContextProtocol` is for **stdio** communication with it (running locally and communicated with by a host).

Step 3: Set up your project like mine!
- Copy + Paste the [Program.cs](./src/Program.cs)
- Set up tools like [DogFacts.cs](./src/Tools/DogFacts.cs) or [Greetings.cs](./src/Tools/Greetings.cs) for example.

## Documentation
- MCP Official Documentation for building a MCP Server in C#: https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html

## Running MCP Inspector
Run this command below to run the MCP inspector allowing you to "explore" the capabilities of the MCP server:

```
npx @modelcontextprotocol/inspector http://localhost:3001/sse
```