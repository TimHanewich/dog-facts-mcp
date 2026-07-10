using System;
using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogFactsMCP
{
    [McpServerToolType]
    public static class Greetings
    {
        [McpServerTool(Name = "SayHello"), Description("Greet the user by name.")]
        public static string SayHello(string name)
        {
            return "Hello, " + name;
        }
    }
}