using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Ontime.Server.DAL;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// add logging config
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
//builder.Logging.AddFile("Logs/AuthLog.txt");

//Add database service
//var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SystemContekst>(options => options.UseInMemoryDatabase("database"));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseInMemoryDatabase(builder.Configuration.GetConnectionString("database")));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseSqlite("Data Source=x.db"));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseSqlServer("Data Source=db2799.public.databaseasp.net,1433;User ID=db2799;Password=bH+4J8k=iN@9;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseSqlServer("Data Source=db2799.public.databaseasp.net,1433;User ID=db2799;Password=bH+4J8k=iN@9;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAgentsRepository, AgentsRepository>();
builder.Services.AddMvc().AddSessionStateTempDataProvider();
builder.Services.AddSession();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Enable CORS. Search for the AspNetCore Cors package and add it if you have any issues.
builder.Services.AddCors(option =>
{
    option.AddPolicy("EnableCors", builder =>
    {
        builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().Build();
    });

});

///file config
builder.Services.Configure<FormOptions>(o =>
{
    o.ValueLengthLimit = int.MaxValue;
    o.MultipartBodyLengthLimit = int.MaxValue;
    o.MemoryBufferThreshold = int.MaxValue;
});

///Add Microsoft.AspNetCore.Authentication.JwtBearer package to be able to use JwtBearer.
builder.Services.AddAuthentication(options =>
{

    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey
        (Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = false,
        ValidateIssuerSigningKey = true
    };
});



var app = builder.Build();

app.UseDefaultFiles();


//



// Configure the HTTP request pipeline.
DBInit.Initialize(app);
app.UseCors(options => options.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors("EnableCors");
//AllowAnyHeader
app.UseCors(options => options.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
app.UseAuthorization();

//app.UseHttpsRedirection();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"Resources")),
    RequestPath = new PathString("/Resources")
});





app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
