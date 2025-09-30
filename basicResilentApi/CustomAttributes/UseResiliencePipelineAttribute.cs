namespace basicResilientApi.CustomAttributes;

[AttributeUsage(AttributeTargets.Class)]
public class UseResiliencePipelineAttribute : Attribute
{
    public string PipelineName { get;}

    public UseResiliencePipelineAttribute(string pipeLineName)
    {
        PipelineName = pipeLineName;
    }

}
