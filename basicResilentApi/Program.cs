using basicResilientApi.CustomerFilters;
using Microsoft.AspNetCore.RateLimiting;
using Polly;
using System.Net;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddResilienceEnricher();


builder.Services.AddResiliencePipeline("defaultpipe", builder =>
{
    builder.AddRetry(
            new Polly.Retry.RetryStrategyOptions()
            {
                BackoffType = DelayBackoffType.Exponential,
                MaxRetryAttempts = 5,
                Delay = TimeSpan.FromSeconds(10),
                UseJitter = true,
                ShouldHandle = new PredicateBuilder().Handle<Exception>()
            }
        )
        .AddCircuitBreaker(
            new Polly.CircuitBreaker.CircuitBreakerStrategyOptions()
            {
                SamplingDuration = TimeSpan.FromSeconds(10),
                FailureRatio = 0.7,
                MinimumThroughput = 10,
                ShouldHandle = static args =>
                {
                    return ValueTask.FromResult(args is { Outcome.Result: HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests });
                }
            })

        .AddTimeout(TimeSpan.FromSeconds(60))
    ;
});


builder.Services.AddResiliencePipeline("aggressivepipe", builder =>
{
    builder.AddRetry(
            new()
            {
                BackoffType = DelayBackoffType.Exponential,
                Delay = TimeSpan.FromSeconds(3),
                MaxRetryAttempts = 3,
                UseJitter = true,
                ShouldHandle = new PredicateBuilder().Handle<Exception>()
            }
        )
    .AddCircuitBreaker(new()
    {
        MinimumThroughput = 3,
        SamplingDuration = TimeSpan.FromSeconds(5),
        FailureRatio = 0.7,
        ShouldHandle = static args =>
        {
            return ValueTask.FromResult(args is { Outcome.Result: HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests });
        }
    })
    .AddTimeout(TimeSpan.FromSeconds(30))
    ;
    
});





builder.Services.AddRateLimiter(builder =>
{
    builder.AddSlidingWindowLimiter("default", options  =>
    {
        options.Window = TimeSpan.FromSeconds(5);
        options.PermitLimit = 10;
        options.QueueLimit = 10;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});

builder.Services.AddControllers(
        options =>
        {
            options.Filters.Add<ResiliencePipelineFilter>();
        }
    );

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapGet("/testroute", () =>
{
    return "Hello World !";
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
