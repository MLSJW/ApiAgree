using ApiAgree.Services;

namespace ApiAgree
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddGrpc();

            var app = builder.Build();

            app.MapGrpcService<GreeterService>();
            app.MapGet("/", () => "");

            app.Run();
        }
    }
}
