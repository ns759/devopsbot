using DevOpsBot;
using Host = Microsoft.Extensions.Hosting.Host;


DotNetEnv.Env.Load();


var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddEnvironmentVariables();
builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<DevOpsBot.BotHost>(sp =>
{

    var token = Environment.GetEnvironmentVariable("TOKEN");
    var logger = sp.GetRequiredService<ILogger<DevOpsBot.BotHost>>();
    return new DevOpsBot.BotHost(token, logger);
});

var host = builder.Build();
host.Run();