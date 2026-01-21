using AutoMapper;
using DataAccess;
using NessTest.Server.Services;
using NessTest.Server.Services.Interfaces;
using Services.mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// NHibernate
builder.Services.AddTransient<ISessionFactoryHelper, NHibernateHelper>();

// services
builder.Services.AddScoped<IRolesService, RolesService>();
builder.Services.AddScoped<IUsersService, UsersService>();

// AutoMapper
var mapperConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new EntityToModel());
    mc.AddProfile(new ModelToEntity());
});
IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

// CORS
var corsOrigins = builder.Configuration["CorsOrigins"]?.Split(",");
if (corsOrigins != null && corsOrigins.Length > 0)
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy", policyBuilder =>
        {
            policyBuilder
                .WithOrigins(corsOrigins) // מקור ה-frontend
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials(); // חשוב אם שולחים cookies או auth headers
        });
    });
}

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("CorsPolicy");

app.UseAuthorization();

app.MapControllers();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action=Index}/{id?}");
});

app.MapFallbackToFile("/index.html");

app.Run();
