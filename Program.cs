using Betalgo.Ranul.OpenAI.ObjectModels.RequestModels;
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging;
using System.Linq;
using Terminal.Gui;
using Terminal.Gui.App;
using FoundryTui;
using System.Collections.Concurrent;

internal class Program
{
    private static async Task<int> Main(string[] args)
    {

        using (var p = Application.Create())
        {

            p.Init();

            var m = new Machine();
            var w = new MainWindow(m);

            var _ = m.LoadAsync(w);

            p.Run(w);
            m.Stop = true;

        }


        return 0;
    }

    class Machine : IActionStarter
    {
        ConcurrentQueue<string> pendingActions = new ConcurrentQueue<string>();

        public bool Stop = false;

        public async Task LoadAsync(IProgressReporter pr)
        {

            var config = new Configuration
            {
                AppName = "app-name",
                LogLevel = Microsoft.AI.Foundry.Local.LogLevel.Information,
            };

            using var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
            });
            var logger = loggerFactory.CreateLogger<Program>();

            await FoundryLocalManager.CreateAsync(config, logger);
            var manager = FoundryLocalManager.Instance;

            var eps = manager.DiscoverEps();

            if (eps.Any())
            {
                var result = await manager.DownloadAndRegisterEpsAsync(pr.ReportProgress);
            }

            var catalog = await manager.GetCatalogAsync();
            var models = await catalog.ListModelsAsync();


            // Probably I need these
            // https://developer.nvidia.com/cuda-12-8-0-download-archive?utm_source=chatgpt.com
            // https://developer.nvidia.com/cuda/cuda-x-libraries/cudnn?utm_source=chatgpt.com

            var found = models.FirstOrDefault(n => n.Id == "qwen3.5-4b-cuda-gpu:4");

            if (found == null)
            {
                return;
            }
            

            await found.DownloadAsync((progress)=>pr.ReportProgress($"Downloading model {found.Alias}...",progress));

            pr.ReportStarted("Loading Model");
            await found.LoadAsync();
            pr.ReportFinished();

            var chat = await found.GetChatClientAsync();

            string readIn = "Hello there";

            while (!Stop)
            {
                pr.ReportStarted("Processing Message");
                var response = await chat.CompleteChatAsync(new[] {
                    new ChatMessage("user",readIn)
                });
                pr.ReportFinished();


                foreach (var ritem in response.Choices)
                {
                    pr.Output(ritem.Message.Content);
                }

                // wait for user to enter a command
                while (pendingActions.Count == 0)
                {
                    await Task.Delay(10);
                    readIn = pendingActions.Take(1).FirstOrDefault() ?? string.Empty;
                    
                    if(!string.IsNullOrWhiteSpace(readIn))
                    {
                        break;
                    }
                }
            }
        }

        public void StartAction(string action)
        {
            pendingActions.Append(action);
        }
    }
}