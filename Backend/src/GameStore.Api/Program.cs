using GameStore.Api.Data;
using GameStore.Api.Features.Genres;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Baskets;
using Microsoft.EntityFrameworkCore;
using GameStore.Api.Shared.Timing;
using Microsoft.AspNetCore.HttpLogging;
using GameStore.Api.Shared.ErrorHandling;
using GameStore.Api.Shared.FileUpload;
using GameStore.Api.Shared.Authorization;
using GameStore.Api.Features.Baskets.Authorization;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails()
                .AddExceptionHandler<GlobalExceptionHandler>();

var connectionString = builder.Configuration.GetConnectionString("GameStore");

builder.Services.AddSqlite<GameStoreContext>(connectionString);

builder.Services.AddValidation();

builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod |
                            HttpLoggingFields.RequestPath |
                            HttpLoggingFields.ResponseStatusCode |
                            HttpLoggingFields.Duration;
    options.CombineLogs = true;

});


builder.Services.AddAuthentication(Schemes.Keycloak)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;
                })
                .AddJwtBearer(Schemes.Keycloak, options =>
                {
                    options.Authority = "http://localhost:8080/realms/gamestore";
                    options.Audience = "gamestore-api";
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;
                });


builder.AddGameStoreAuthorization();

builder.Services.AddSingleton<IAuthorizationHandler, BasketAuthorizationHandler>();


builder.Services.AddHttpContextAccessor()
                .AddSingleton<FileUploader>();


var app = builder.Build();

app.UseStaticFiles();

app.UseAuthorization();
app.MapGameEndpoints();
app.MapGenreEndpoints();
app.MapBaskets();


app.UseHttpLogging();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseExceptionHandler();
}

app.UseStatusCodePages();

await app.InitializeDbAsync();


app.Run();





