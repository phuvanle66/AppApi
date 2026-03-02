using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.SemanticKernel;
using System.Text;
using AppApi.Data;
using AppApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
        .AddJsonOptions(o =>
        {
            o.JsonSerializerOptions.PropertyNamingPolicy = null;
        });

// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Employee Tools as scoped (needs DbContext)
builder.Services.AddScoped<EmployeeTools>();

// Register AI Agent Service as scoped (creates new kernel per request)
builder.Services.AddScoped<AiAgentService>(sp =>
{
    // Create a NEW kernel for each request
    var kernelBuilder = Kernel.CreateBuilder();

    //// Read API key from environment variable
    //var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") 
    //             ?? builder.Configuration["OpenAI:ApiKey"]
    //             ?? throw new InvalidOperationException("OpenAI API key not found. Set OPENAI_API_KEY environment variable.");
    //// Read API key from user-secrets variable
    var apiKey = builder.Configuration["OpenAI:ApiKey"]
             ?? throw new InvalidOperationException(
                 "OpenAI API key not found. Configure OpenAI:ApiKey in user-secrets or environment variables.");

    kernelBuilder.AddOpenAIChatCompletion(
        modelId: builder.Configuration["OpenAI:Model"] ?? "gpt-4o-mini",
        apiKey: apiKey
    );
    
    var kernel = kernelBuilder.Build();
    
    // Add tools to this request's kernel
    var employeeTools = sp.GetRequiredService<EmployeeTools>();
    kernel.Plugins.AddFromObject(employeeTools, "EmployeeTools");
    
    return new AiAgentService(kernel);
}); 

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
