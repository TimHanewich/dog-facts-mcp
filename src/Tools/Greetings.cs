using System;
using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogFactsMCP
{
    [McpServerToolType]
    public static class Greetings
    {
        [McpServerTool(Name = "say_hello"), Description("Greet the user by name.")]
        public static string SayHello(string name)
        {
            return "Woof woof, " + name + "!";
        }
    }
}