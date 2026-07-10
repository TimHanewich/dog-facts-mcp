# Dog Facts MCP Server

![pic](https://i.imgur.com/5oqqegx.png)

## How to Run This
1. `git clone` it
2. Navigate to `src` folder
3. `dotnet run`
4. It will be served on port `5005`, accessible via [Streamable HTTP](https://modelcontextprotocol.io/specification/2025-03-26/basic/transports#streamable-http). Open the [MCP Inspector](https://modelcontextprotocol.io/docs/tools/inspector) to test it out!

## How I Built This
Step 1: create new web server (ASP.NET)

```
dotnet new web --name "DogFactsMCP" --output .
```

Step 2: add MCP Server package

```
dotnet add package ModelContextProtocol.AspNetCore
```

Use the [`ModelContextProtocol.AspNetCore`](https://www.nuget.org/packages/ModelContextProtocol.AspNetCore), not [`ModelContextProtocol`](https://www.nuget.org/packages/ModelContextProtocol) for HTTP-based servers using ASP.NET Core. The standard `ModelContextProtocol` is for **stdio** communication with it (running locally and communicated with by a host).

Step 3: Set up your project like mine!
- Copy + Paste the [Program.cs](./src/Program.cs)
- Set up tools like [DogFacts.cs](./src/Tools/DogFacts.cs) or [Greetings.cs](./src/Tools/Greetings.cs) for example.

## Documentation
- MCP Official Documentation for building a MCP Server in C#: https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html

## Running MCP Inspector
Run this command below to run the MCP inspector allowing you to "explore" the capabilities of the MCP server:

```
npx @modelcontextprotocol/inspector
```

## Tools not Discoverable through Copilot Studio
![issue](https://i.imgur.com/hfNdz99.png)

- From [here](https://community.powerplatform.com/forums/thread/details/?threadid=e755730e-bc48-f111-bec7-000d3a54c8ca)
- Copilot Studio supported MCP version: 2024-11-05