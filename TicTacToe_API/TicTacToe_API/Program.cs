using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Infrastructure.Data;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TicTacToe_API.Hubs;

namespace TicTacToe_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            //builder.Services.AddAuthentication("Bearer")
            //.AddJwtBearer("Bearer", options =>
            //{
            //    options.TokenValidationParameters = new TokenValidationParameters
            //    {
            //        ValidateIssuer = true,
            //        ValidateAudience = true,
            //        ValidateLifetime = true,
            //        ValidateIssuerSigningKey = true,

            //        ValidIssuer = "TicTacToeShowdown_API",
            //        ValidAudience = "TicTacToeShowdown",
            //        IssuerSigningKey = new SymmetricSecurityKey(
            //         Encoding.UTF8.GetBytes("My-super-secret-key-is-SCD-Project"))
            //    };
            //});
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowBlazor",
                    builder => builder.WithOrigins("https://localhost:7213")
                                      .AllowAnyHeader()
                                      .AllowAnyMethod()
                                      .AllowCredentials());
            });


            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddDbContext<TicTacToeContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Tic Tac Toe Showdown API",
                    Version = "v1"
                });
            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            builder.Services.AddSignalR();
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {

                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tic Tac Toe API v1");
                });
            }

            app.MapGet("/", context =>
            {
                context.Response.Redirect("/swagger");
                return Task.CompletedTask;
            });
            app.UseHttpsRedirection();
            app.UseCors("AllowBlazor");
            app.UseAuthentication();
            app.UseAuthorization();

            //app.UseCors("BlazorPolicy");
            //app.MapControllers();
            //app.MapHub<GameHub>("/gamehub");
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<GameHub>("/gamehub");     
                endpoints.MapHub<ScoreHub>("/scorehub");  
            });
            app.Run();
        }
    }
}

//using Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;
//using TicTacToe_API.Hubs;

//namespace TicTacToe_API
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // Add services to the container.

//            builder.Services.AddControllers();
//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen();
//            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//            builder.Services.AddDbContext<TicTacToeContext>(options =>
//                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//            builder.Services.AddSignalR();

//            builder.Services.AddCors(options =>
//            {
//                options.AddPolicy("AllowBlazor", policy =>
//                    policy.WithOrigins("https://localhost:7213")                           .AllowAnyHeader()
//                          .AllowAnyMethod()
//                          .AllowCredentials());
//            });

//            var app = builder.Build();

//            // Configure the HTTP request pipeline.
//            if (app.Environment.IsDevelopment())
//            {
//                app.UseSwagger();                             
//                app.UseSwaggerUI();  
//            }
//            app.UseRouting();
//            app.UseHttpsRedirection();
//            app.UseCors("AllowBlazor");

//            app.UseAuthorization();


//            app.MapControllers();
//            app.MapHub<GameHub>("/gamehub");
//            app.Run();
//        }
//    }
//}

