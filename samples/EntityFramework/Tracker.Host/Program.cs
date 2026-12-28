internal static class Program
{
    private static void Main(string[] args)
    {
        var builder = DistributedApplication.CreateBuilder(args);

        builder.AddDotnetProject("tracker-service", "../Tracker.Service/Tracker.Service.csproj");
        builder.AddDotnetProject("tracker-web", "../Tracker.Web/Tracker.Web.csproj");

        builder.Build().Run();
    }
}
