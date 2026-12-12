using DAL.Admin;
using DAL.Admin.Interface;
using DAL.Authentication.Login;
using DAL.Authentication.Login.Interface;
using DAL.Customer;
using DAL.Customer.Interface;
using DAL.MasterAppSettings;
using DAL.MasterAppSettings.ExceptionHandling;
using DAL.MasterLookupList;
using DAL.MasterLookupList.Interface;
using DAL.Product;
using DAL.Product.Interface;
using DAL.User;
using DAL.User.Interface;
using Microsoft.OpenApi.Models;
using MilkBookAPI.Authentication;
using Model.Authentication;
using Model.MasterAppSettings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // lets you paste the JWT from the login response into Swagger's "Authorize" button
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Paste the JWT token returned by the login API.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

// configure strongly typed settings object
builder.Services.AddCors();
builder.Services.AddHttpContextAccessor();

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// fail fast if the JWT secret was not configured (use user-secrets locally, environment variable on the server)
if (string.IsNullOrWhiteSpace(builder.Configuration["AppSettings:Secret"]))
{
    throw new InvalidOperationException(
        "AppSettings:Secret is not configured. Locally run: " +
        "dotnet user-secrets set \"AppSettings:Secret\" \"<long random string>\" --project MilkBookAPI");
}

builder.Services.AddSingleton<SQLDBContext>();

builder.Services.AddScoped<QueryResponseModel, QueryResponseModel>();
builder.Services.AddScoped<ExceptionDetails, ExceptionDetails>();

builder.Services.AddScoped<ILoginDAL, LoginDAL>();
builder.Services.AddScoped<IAdminDAL, AdminDAL>();
builder.Services.AddScoped<IUserDAL, UserDAL>();
builder.Services.AddScoped<ICustomerDAL, CustomerDAL>();
builder.Services.AddScoped<IProductDAL, ProductDAL>();
builder.Services.AddScoped<IMasterLookupListDAL, MasterLookupListDAL>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// global cors policy
app.UseCors(x => x
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

// custom jwt auth middleware
app.UseMiddleware<JWTMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => "MilkBook API is running successfully!");

app.Run();
