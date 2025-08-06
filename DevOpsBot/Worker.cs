namespace DevOpsBot;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly BotHost _bot;
    private readonly IConfiguration _configuration;

    public Worker(
        ILogger<Worker> logger,
        BotHost bot,
        IConfiguration configuration)
    {
        _logger = logger;
        _bot = bot;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("Bot Worker starting at: {time}", DateTimeOffset.Now);

            _bot.Start();

            // Keep the service running until cancellation is requested
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Critical error in Bot Worker");
            throw;
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Bot Worker stopping at: {time}", DateTimeOffset.Now);
        await base.StopAsync(cancellationToken);
    }
}