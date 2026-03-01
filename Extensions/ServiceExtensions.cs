using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;
using ASP.NET_imtahan_Project.Validation.InvoiceValidations;
using ASP.NET_imtahan_Project.Mapping;
using ASP.NET_imtahan_Project.Services.Interfaces;
using ASP.NET_imtahan_Project.Services;
using ASP.NET_imtahan_Project.Config;
using ASP.NET_imtahan_Project.Data;
using ASP.NET_imtahan_Project.Models;

namespace ASP.NET_imtahan_Project.Extensions;

public static class ServiceCollectionExtensions
{
    // ================================
    // Swagger
    // ================================
    public static IServiceCollection AddSwagger(
        this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1",
                new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Invoice API",
                    Description = "Full CRUD API for Invoice Management System"
                });

            // XML comments
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);

            // JWT Support
            options.AddSecurityDefinition("Bearer",
                new OpenApiSecurityScheme
                {
                    Description = """
                    JWT Authorization header using the Bearer scheme.
                    Example: Authorization: Bearer {token}
                    """,
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT"
                });

            options.AddSecurityRequirement(
                new OpenApiSecurityRequirement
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

        return services;
    }

    // ================================
    // DbContext
    // ================================
    public static IServiceCollection AddInvoiceDbContext(
     this IServiceCollection services,
     IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnectionString"); 

        services.AddDbContext<InvoiceDbContext>(
            options => options.UseSqlServer(connectionString));

        return services;
    }

    // ================================
    // Identity
    // ================================
    public static IServiceCollection AddIdentityAndDb(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtConfig>(
            configuration.GetSection(JwtConfig.SectionName));

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;

            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<InvoiceDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }

    // ================================
    // JWT + Authorization Policies
    // ================================
    public static IServiceCollection AddJwtAuthenticationAndAuthorization(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtConfig = new JwtConfig();
        configuration.GetSection("JwtSettings").Bind(jwtConfig);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtConfig.Issuer,
                    ValidAudience = jwtConfig.Audience,

                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtConfig.SecretKey!)),

                    ClockSkew = TimeSpan.Zero
                };
        });

        // Authorization Policies
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly",
                policy => policy.RequireRole("Admin"));

            options.AddPolicy("AdminOrManager",
                policy => policy.RequireRole("Admin", "Manager"));

            options.AddPolicy("UserOrAbove",
                policy => policy.RequireRole("Admin", "Manager", "User"));
        });

        return services;
    }

    // ================================
    // CORS
    // ================================
    public static IServiceCollection AddCorsPolicy(
        this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("InvoicePolicy",
                policy =>
                {
                    policy.WithOrigins(
                        "http://localhost:3000",
                        "http://127.0.0.1:3000")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
                });
        });

        return services;
    }

    // ================================
    // FluentValidation
    // ================================
    public static IServiceCollection AddFluentValidation(
        this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateInvoiceDtoValidator>();
        services.AddFluentValidationAutoValidation();

        return services;
    }

    // ================================
    // AutoMapper + Services
    // ================================
    public static IServiceCollection AddAutoMapperAndOtherDI(
     this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));

        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>(); // <- əlavə edildi

        return services;
    }
}