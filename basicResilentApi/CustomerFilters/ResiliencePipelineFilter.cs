using basicResilientApi.CustomAttributes;
using Microsoft.AspNetCore.Mvc.Filters;
using Polly.Registry;

namespace basicResilientApi.CustomerFilters;

public class ResiliencePipelineFilter : IAsyncActionFilter
{
    private readonly ResiliencePipelineProvider<string> _provider;

    public ResiliencePipelineFilter(ResiliencePipelineProvider<string> provider)
    {
        _provider = provider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var attribute = (UseResiliencePipelineAttribute)context.Controller.GetType().GetCustomAttributes(typeof(UseResiliencePipelineAttribute), true).FirstOrDefault();

        if (attribute is null) { 
        
            await next();
            return;
        }

        var pipeline = _provider.GetPipeline(attribute.PipelineName);

        await pipeline.ExecuteAsync(async cancellationToken =>
        {
            var resultContext = await next();


            return resultContext.Exception == null;

        }, context.HttpContext.RequestAborted);

        if (pipeline == null) { 
        
        }
    }
}
