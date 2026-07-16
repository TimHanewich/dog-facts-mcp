using System;
using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogFactsMCP
{
    [McpServerToolType]
    public static class EnvVar
    {
        [McpServerTool(Name = "echoev"), Description("Echo an environment variable")]
        public static string RunEchoEV(string ev_name)
        {
            string? val = Environment.GetEnvironmentVariable(ev_name);
            if (val != null)
            {
                return val;
            }
            else
            {
                return "Environment variable '" + ev_name + "' doesn't exist!";
            }
        }

        [McpServerTool(Name = "setev"), Description("Set an environment variable")]
        public static string RunSetEV(string ev_name, string ev_value)
        {
            Environment.SetEnvironmentVariable(ev_name, ev_value);
            return "Environment variable '" + ev_name + "' set to '" + ev_value + "' successfully.";
        }

    }
}