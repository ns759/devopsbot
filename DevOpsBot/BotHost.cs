using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DevOpsBot;

public class BotHost
{
    private readonly string _token;
    private readonly ILogger<BotHost> _logger; 
    
    TelegramBotClient _bot;
    
    public BotHost(string token, ILogger<BotHost> logger)
    {
        _token = token;
        //_token = Environment.GetEnvironmentVariable("TOKEN");
        _logger = logger; 
        _bot = new TelegramBotClient(token);
    }

    public void Start()
    {
        _bot.StartReceiving(UpdateHandler, ErrorHandler);
        _logger.LogInformation("Bot started");
    }

    private async Task UpdateHandler(ITelegramBotClient client, Update update, CancellationToken token)
    {
        _logger.LogInformation("Received update of type: {UpdateType} from user {UserId}", update.Type, update.Message?.From?.Id);
        switch (update.Type)
        {
            case UpdateType.Message:
                var message = update.Message;
                var chatId = message!.Chat.Id;
                switch (message.Type)
                {
                    case MessageType.Text:
                        _logger.LogInformation("Received text message");
                        await _bot.SendMessage(chatId, message.Text ?? string.Empty);
                        break;
                }

                break;
        }
    }

    private async Task ErrorHandler(ITelegramBotClient client, Exception exception, CancellationToken token)
    {
        _logger.LogError(exception, "Error occurred in ErrorHandler");
        await Task.CompletedTask;
    }

}