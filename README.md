# discord-bot-rocket-league

## .NET 10

All projects target .NET 10. The Azure Functions project uses the isolated worker
model and Azure Functions runtime v4.

For local Functions development, set `FUNCTIONS_WORKER_RUNTIME` to
`dotnet-isolated` in `HCC.Discord.RocketLeague.AzureFunctions/local.settings.json`.
For example:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

`local.settings.json` is local-only and is not published. Set the Azure Function
app's `FUNCTIONS_WORKER_RUNTIME` setting to `dotnet-isolated` when deploying. The
app also requires an Azure hosting plan that supports .NET 10; Linux Consumption
requires migration to Flex Consumption or another supported plan.
