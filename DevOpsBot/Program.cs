using DevOpsBot;
using Host = Microsoft.Extensions.Hosting.Host;


DotNetEnv.Env.Load();


var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddEnvironmentVariables();
builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<DevOpsBot.BotHost>(sp =>
{
    //var token = builder.Configuration["TOKEN"];
    var token = Environment.GetEnvironmentVariable("TOKEN");//"7966698090:AAGmTmaxPg9VGV8TIcUBraQ-ePTALgY8iAc";
    var logger = sp.GetRequiredService<ILogger<DevOpsBot.BotHost>>();
    return new DevOpsBot.BotHost(token, logger);
});

var host = builder.Build();
host.Run();