using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace HCC.Discord.RocketLeague.AzureFunctions;

public class Functions
{
    private readonly ILogger<Functions> _logger;

    public Functions(ILogger<Functions> logger)
    {
        _logger = logger;
    }

    [Function("Function1")]
    public void Run([TimerTrigger("0 */5 * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {ExecutionTime}", DateTime.Now);
    }
}
