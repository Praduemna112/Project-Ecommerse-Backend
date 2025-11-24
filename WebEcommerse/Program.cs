using OpenSearch.Client;
using WebEcommerse.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Configuration
builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowReactApp",
      policy =>
      {
        policy.WithOrigins("http://192.168.0.100:3000")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();

        //policy.WithOrigins("http://localhost:5173")
        //        .AllowAnyHeader()
        //        .AllowAnyMethod()
        //        .AllowCredentials();
      });
});
var configuration = builder.Configuration;
// OpenSearch setup
var osUri = new Uri(configuration["OpenSearch:Uri"] ?? "http://localhost:9200");
var defaultIndex = configuration["OpenSearch:DefaultIndex"] ?? "products";

var settings = new ConnectionSettings(osUri)
.DefaultIndex(defaultIndex)
.EnableDebugMode();

var client = new OpenSearchClient(settings);
builder.Services.AddSingleton<IOpenSearchClient>(client);
builder.Services.AddSingleton<OpenSearchService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors("AllowReactApp");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
// Ensure index exists at startup
using (var scope = app.Services.CreateScope())
{
  var osService = scope.ServiceProvider.GetRequiredService<OpenSearchService>();
  await osService.EnsureIndexAsync();
}
app.Run();
