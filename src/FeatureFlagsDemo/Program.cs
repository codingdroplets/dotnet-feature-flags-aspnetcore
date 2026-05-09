using Microsoft.FeatureManagement;

var builder = WebApplication.CreateBuilder(args);

// ─── Feature Management ───────────────────────────────────────────────────────
// Reads feature flag configuration from appsettings.json under the
// "FeatureManagement" section.  Use AddFeatureManagement() to wire up
// IFeatureManager and support for [FeatureGate] action filter attributes.
builder.Services.AddFeatureManagement(
    builder.Configuration.GetSection("FeatureManagement"));

// ─── MVC / Controllers ────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ─── Swagger / OpenAPI ────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Feature Flags Demo — ASP.NET Core",
        Version     = "v1",
        Description = "Demonstrates Feature Flags in ASP.NET Core Web API using " +
                      "Microsoft.FeatureManagement v4: simple on/off flags, " +
                      "percentage-based rollouts, and [FeatureGate] attribute guards."
    });

    // Include XML doc comments in Swagger UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ─── Developer middleware ─────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Feature Flags Demo v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Make Program accessible for integration-test WebApplicationFactory
public partial class Program { }
