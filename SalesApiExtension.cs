using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text.Json.Serialization;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Reflection;

namespace Ambev.DeveloperEvaluation.WebApi;

public static class SalesApiExtension
{
    public static IServiceCollection AddSalesApi(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrar o repositório de vendas
        services.AddScoped<ISaleRepository, SaleRepository>();
        
        // Configurar Swagger para incluir documentação da API de vendas
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Ambev Developer Evaluation API",
                Version = "v1",
                Description = "API para avaliação de desenvolvedores da Ambev",
                Contact = new OpenApiContact
                {
                    Name = "Equipe de Desenvolvimento",
                    Email = "dev@ambev.com.br"
                }
            });
            
            // Incluir comentários XML para documentação da API
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }
        });
        
        // Configurar JSON para lidar com enumerações como strings
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });
        
        return services;
    }
    
    public static IApplicationBuilder UseSalesApi(this IApplicationBuilder app)
    {
        // Configurações específicas da API de vendas, se necessário
        return app;
    }
}
