using System;
using ModelContextProtocol.Server;

namespace DogFactsMCP
{
    [McpServerToolType]
    public static class Greetings
    {
        [McpServerTool]
        public static string SayHello(string name)
        {
            return "Hello, " + name;
        }
    }
}