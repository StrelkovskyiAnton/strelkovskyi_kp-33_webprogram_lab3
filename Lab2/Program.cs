using FluentValidation.AspNetCore;
using Lab2;
using Lab2.Repositories;
using Lab2.Repositories.Cachers;
using Lab2.Repositories.Interfaces;
using Lab2.Repositories.Loggers;
using Lab2.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<ArrowCreateDtoValidator>());
builder.Services.AddMemoryCache();
builder.Services.Configure<ApiBehaviorSettings>(builder.Configuration.GetSection("ApiBehavior"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ArrowRepository>();
builder.Services.AddScoped<IArrowRepository>(provider =>
{
    var baseRepo = provider.GetRequiredService<ArrowRepository>();
    var cache = provider.GetRequiredService<IMemoryCache>();
    var logger = provider.GetRequiredService<ILogger<ArrowRepositoryLoggingDecorator>>();
    var settings = provider.GetRequiredService<IOptions<ApiBehaviorSettings>>().Value;

    IArrowRepository repo = baseRepo;
    if (settings.EnableCaching)
        repo = new ArrowRepositoryCachingDecorator(repo, cache);

    repo = new ArrowRepositoryLoggingDecorator(repo, logger);

    return repo;
});

builder.Services.AddScoped<FigureRepository>();
builder.Services.AddScoped<IFigureRepository>(provider =>
{
    var baseRepo = provider.GetRequiredService<FigureRepository>();
    var cache = provider.GetRequiredService<IMemoryCache>();
    var logger = provider.GetRequiredService<ILogger<FigureRepositoryLoggingDecorator>>();
    var settings = provider.GetRequiredService<IOptions<ApiBehaviorSettings>>().Value;

    IFigureRepository repo = baseRepo;
    if (settings.EnableCaching)
        repo = new FigureRepositoryCachingDecorator(repo, cache);

    repo = new FigureRepositoryLoggingDecorator(repo, logger);

    return repo;
});

builder.Services.AddScoped<TextBlockRepository>();
builder.Services.AddScoped<ITextBlockRepository>(provider =>
{
    var baseRepo = provider.GetRequiredService<TextBlockRepository>();
    var cache = provider.GetRequiredService<IMemoryCache>();
    var logger = provider.GetRequiredService<ILogger<TextBlockRepositoryLoggingDecorator>>();
    var settings = provider.GetRequiredService<IOptions<ApiBehaviorSettings>>().Value;

    ITextBlockRepository repo = baseRepo;
    if (settings.EnableCaching)
        repo = new TextBlockRepositoryCachingDecorator(repo, cache);

    repo = new TextBlockRepositoryLoggingDecorator(repo, logger);

    return repo;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
