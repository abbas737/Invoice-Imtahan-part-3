using ASP.NET_imtahan_Project.Extensions;


var builder = WebApplication.CreateBuilder(args);

// ================================
// Services Registration
// ================================
builder.Services.AddSwagger()
                .AddInvoiceDbContext(builder.Configuration)
                .AddIdentityAndDb(builder.Configuration)
                .AddJwtAuthenticationAndAuthorization(builder.Configuration)
                .AddFluentValidation()
                .AddAutoMapperAndOtherDI();

var app = builder.Build();

// ================================
// Pipeline / Middleware
// ================================
app.UseInvoicePipeline();

app.Run();