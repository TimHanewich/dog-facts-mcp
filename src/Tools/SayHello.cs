using System;
using ModelContextProtocol.Server;

namespace DogFactsMCP
{
    [McpServerToolType]
    public static class Greetings
    {
        public static string SayHello(string name)
        {
            return "Hello, " + name;
        }
    }
}