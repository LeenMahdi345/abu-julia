using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Uni.BLL.Interfaces;
using Uni.BLL.Interfaces.IServices;
using Uni.BLL.Repository;
using Uni.BLL.Services;
using Uni.Contracts.DTOs.Requests.AccountRequests;
using Uni.DAL.Data;
using Uni.DAL.Models;
using Uni.PL.Utility;

var builder = WebApplication.CreateBuilder(args);

//Cors Policy
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin();
                      });
});

builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Uni.PL", Version = "v1" });
    c.AddServer(new OpenApiServer { Url = "/" });
});

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Services
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

//fluent validation 

builder.Services.AddScoped<IValidator<RegisterRequest>, CreateRegisterReqValidation>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Identity (GUID)
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(opts =>
{
    opts.User.RequireUniqueEmail = true;
    opts.Password.RequiredLength = 8;
    opts.Password.RequireUppercase = true;
    opts.Password.RequireLowercase = true;
    opts.Password.RequireDigit = true;
    opts.Password.RequireNonAlphanumeric = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
