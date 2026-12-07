using ApiAgree.Data;
using ApiAgree.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;

namespace ApiAgree
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddGrpc();

            var connectionString = builder.Configuration.GetConnectionString("Default");
            builder.Services.AddDbContext<ApiAgreeDbContext>(options =>
               options.UseNpgsql(connectionString)
           );

            var app = builder.Build();

            app.MapGrpcService<GreeterService>();
            app.MapGrpcService<ContractsGrpcService>();
            app.MapGet("/", () => "");

            app.Run();
        }
    }
}
