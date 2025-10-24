
using ApartmentListings.Service.Contexts;
using ApartmentListings.Service.Interfaces;
using ApartmentListings.Service.Services;
using Microsoft.EntityFrameworkCore;

namespace ApartmentListings.API
{
  public class Program
  {
    public static void Main(string[] args)
    {
      var builder = WebApplication.CreateBuilder(args);

      // Add services to the container.

      builder.Services.AddControllers();
      // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
      builder.Services.AddEndpointsApiExplorer();
      builder.Services.AddSwaggerGen();

      ConfigureServices(builder.Services, builder.Configuration);

      var app = builder.Build();

      // Configure the HTTP request pipeline.
      if (app.Environment.IsDevelopment())
      {
        app.UseSwagger();
        app.UseSwaggerUI();
      }

      app.UseHttpsRedirection();

      app.UseAuthorization();


      app.MapControllers();

      app.Run();
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
      // Add DbContext with PostgreSQL
      services.AddDbContext<ApplicationDbContext>(options =>
          options.UseNpgsql(
              configuration.GetConnectionString("DefaultConnection"),
              npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
                  maxRetryCount: 5,
                  maxRetryDelay: TimeSpan.FromSeconds(10),
                  errorCodesToAdd: null
              )
          ));

      // Register all listing services
      services.AddScoped<IQuintoAndarListingService, QuintoAndarListingService>();
      services.AddScoped<ILarimvListingService, LarimvListingService>();
      services.AddScoped<IQaListingService, QaListingService>();
      services.AddScoped<ISilvioXimenesListingService, SilvioXimenesListingService>();

      // Add controllers
      services.AddControllers()
          .AddJsonOptions(options =>
          {
            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
          });

      // Add API explorer for Swagger
      services.AddEndpointsApiExplorer();
      services.AddSwaggerGen(options =>
      {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
          Title = "Real Estate Listings API",
          Version = "v1",
          Description = "API for managing real estate listings from multiple sources"
        });
      });

      // Add CORS if needed
      services.AddCors(options =>
      {
        options.AddPolicy("AllowAll", policy =>
        {
          policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
      });

      // Add health checks
      services.AddHealthChecks()
          .AddDbContextCheck<ApplicationDbContext>();

      // Add logging
      services.AddLogging(logging =>
      {
        logging.AddConsole();
        logging.AddDebug();
      });
    }

    

  }
}
