using ModelContextProtocol.Server;
using System.ComponentModel;

namespace DogFactsMCP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddMcpServer(options =>
            {
                //options.ProtocolVersion = "2024-11-05";    //If needing to specify a protocol version, specify here
            })
            .WithHttpTransport(options =>
            {
                options.Stateless = true;
            })
            .WithToolsFromAssembly();
            var app = builder.Build();

            app.MapMcp();

            app.Run("http://0.0.0.0:5005"); //important: bind to 0.0.0.0 so it is accessible on the public network (NOT localhost)
        }
    }
}

