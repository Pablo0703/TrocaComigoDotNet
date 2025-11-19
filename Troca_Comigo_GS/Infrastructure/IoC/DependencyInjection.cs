using Application.Interface;
using Application.Service;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Infrastructure.IoC
{
    public static class DependencyInjection
    {
        public static void AddIoC(this IServiceCollection services, IConfiguration configuration)
        {
            // ==========================================
            // Usuário - Integração com API Java
            // ==========================================

            // HttpClient para chamar o backend Java
            services.AddHttpClient<IUsuarioClient, UsuarioClient>(client =>
            {
                // BaseAddress definida no appsettings.json
                client.BaseAddress = new Uri(configuration["JavaApi:BaseUrl"]);
            });

            // Service responsável por lógica de usuário (interno do .NET)
            services.AddScoped<IUsuarioInterface, UsuarioService>();


            // ==========================================
            // Serviço de Matchmaking
            // ==========================================
            services.AddScoped<IMatchInterface, MatchService>();


            // ==========================================
            // Se usarmos MongoDB para histórico de matches,
            // registraremos aqui depois.
            // ==========================================
        }
    }
}
