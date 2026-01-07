using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using LabTrack.Api.Data;
using LabTrack.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IChatbotService, ChatbotService>();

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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("EngineerOrAbove", policy => policy.RequireRole("Admin", "Engineer"));
    options.AddPolicy("TechnicianOrAbove", policy => policy.RequireRole("Admin", "Engineer", "Technician"));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Auth endpoints
app.MapPost("/api/auth/login", async (LoginRequest request, IAuthService authService) =>
{
    var result = await authService.LoginAsync(request);
    return result.Success ? Results.Ok(result) : Results.Unauthorized();
});

app.MapPost("/api/auth/register", async (RegisterRequest request, IAuthService authService) =>
{
    var result = await authService.RegisterAsync(request);
    return result.Success ? Results.Ok(result) : Results.BadRequest(result.Message);
}).RequireAuthorization("AdminOnly");

// Asset endpoints
app.MapGet("/api/assets", async (IAssetService assetService, int page = 1, int pageSize = 10) =>
{
    var assets = await assetService.GetAssetsAsync(page, pageSize);
    return Results.Ok(assets);
}).RequireAuthorization("TechnicianOrAbove");

app.MapGet("/api/assets/{id}", async (int id, IAssetService assetService) =>
{
    var asset = await assetService.GetAssetByIdAsync(id);
    return asset != null ? Results.Ok(asset) : Results.NotFound();
}).RequireAuthorization("TechnicianOrAbove");

app.MapPost("/api/assets", async (Asset asset, IAssetService assetService) =>
{
    var result = await assetService.CreateAssetAsync(asset);
    return result.Success ? Results.Created($"/api/assets/{result.Data.Id}", result.Data) : Results.BadRequest(result.Message);
}).RequireAuthorization("EngineerOrAbove");

app.MapPut("/api/assets/{id}", async (int id, Asset asset, IAssetService assetService) =>
{
    var result = await assetService.UpdateAssetAsync(id, asset);
    return result.Success ? Results.Ok(result.Data) : Results.BadRequest(result.Message);
}).RequireAuthorization("EngineerOrAbove");

app.MapDelete("/api/assets/{id}", async (int id, IAssetService assetService) =>
{
    var result = await assetService.DeleteAssetAsync(id);
    return result.Success ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("AdminOnly");

// Ticket endpoints
app.MapGet("/api/tickets", async (ITicketService ticketService, int page = 1, int pageSize = 10) =>
{
    var tickets = await ticketService.GetTicketsAsync(page, pageSize);
    return Results.Ok(tickets);
}).RequireAuthorization("TechnicianOrAbove");

app.MapGet("/api/tickets/{id}", async (int id, ITicketService ticketService) =>
{
    var ticket = await ticketService.GetTicketByIdAsync(id);
    return ticket != null ? Results.Ok(ticket) : Results.NotFound();
}).RequireAuthorization("TechnicianOrAbove");

app.MapPost("/api/tickets", async (Ticket ticket, ITicketService ticketService) =>
{
    var result = await ticketService.CreateTicketAsync(ticket);
    return result.Success ? Results.Created($"/api/tickets/{result.Data.Id}", result.Data) : Results.BadRequest(result.Message);
}).RequireAuthorization("EngineerOrAbove");

app.MapPut("/api/tickets/{id}", async (int id, Ticket ticket, ITicketService ticketService) =>
{
    var result = await ticketService.UpdateTicketAsync(id, ticket);
    return result.Success ? Results.Ok(result.Data) : Results.BadRequest(result.Message);
}).RequireAuthorization("EngineerOrAbove");

app.MapDelete("/api/tickets/{id}", async (int id, ITicketService ticketService) =>
{
    var result = await ticketService.DeleteTicketAsync(id);
    return result.Success ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("AdminOnly");

// Comment endpoints
app.MapGet("/api/tickets/{ticketId}/comments", async (int ticketId, ITicketService ticketService) =>
{
    var comments = await ticketService.GetCommentsAsync(ticketId);
    return Results.Ok(comments);
}).RequireAuthorization("TechnicianOrAbove");

app.MapPost("/api/tickets/{ticketId}/comments", async (int ticketId, Comment comment, ITicketService ticketService) =>
{
    var result = await ticketService.AddCommentAsync(ticketId, comment);
    return result.Success ? Results.Created($"/api/tickets/{ticketId}/comments/{result.Data.Id}", result.Data) : Results.BadRequest(result.Message);
}).RequireAuthorization("EngineerOrAbove");

// Chatbot endpoint
app.MapPost("/api/chatbot/query", async (ChatbotQuery query, IChatbotService chatbotService) =>
{
    var result = await chatbotService.ProcessQueryAsync(query.Query);
    return Results.Ok(new { response = result });
}).RequireAuthorization("TechnicianOrAbove");

app.Run();

// Models for requests
public record LoginRequest(string Username, string Password);
public record RegisterRequest(string Username, string Password, string Role);
public record ChatbotQuery(string Query);
