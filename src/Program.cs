using ModelContextProtocol.Server;
using System.ComponentModel;

namespace DogFactsMCP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddMcpServer()
                .WithHttpTransport(options =>
                {
                    // Stateless mode is recommended for servers that don't need
                    // server-to-client requests like sampling or elicitation.
                    // See the Sessions documentation for details.
                    options.Stateless = true;
                })
                .WithToolsFromAssembly();
            var app = builder.Build();

            app.MapMcp();

            app.Run("http://0.0.0.0:5005"); //important: bind to 0.0.0.0 so it is accessible on the public network (NOT localhost)
        }
    }
}

