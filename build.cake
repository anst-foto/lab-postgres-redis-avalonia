var target = Argument("target", "Build");
var configuration = Argument("configuration", "Release");
var project = "./ProductCatalog/ProductCatalog.csproj";

Task("Clean").Does(() => DotNetClean(project, new DotNetCleanSettings
{
    Configuration = configuration
}));

Task("Infra").Does(() =>
{
    if (StartProcess("docker", "compose up -d --no-recreate --wait") != 0)
        throw new CakeException("Ошибка запуска Docker Compose");
});

Task("Restore").Does(() => DotNetRestore(project));

Task("Build")
    .IsDependentOn("Restore")
    .Does(() => DotNetBuild(project, new DotNetBuildSettings
    {
        Configuration = configuration,
        NoRestore = true
    }));

Task("Run")
    .IsDependentOn("Infra")
    .IsDependentOn("Build")
    .Does(() =>
    {
        if (StartProcess("dotnet", $"run --project {project} -c {configuration} --no-build") != 0)
            throw new CakeException("Ошибка запуска приложения");
    });

Task("Default").IsDependentOn("Build");

RunTarget(target);
