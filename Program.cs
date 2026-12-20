using Betalgo.Ranul.OpenAI.ObjectModels.RequestModels;
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging;
using System.Linq;
using Terminal.Gui;
using Terminal.Gui.App;
using FoundryTui;

internal class Program
{
    private static async Task<int> Main(string[] args)
    {

        using (var p = Application.Create())
        {

            p.Init();
            var w = new MainWindow();

            var m = new Machine();
            var _ = m.LoadAsync();

            p.Run(w);

        }


        return 0;
    }

    class Machine
    {
        public async Task LoadAsync()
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
                var result = await manager.DownloadAndRegisterEpsAsync(
                   (name, percent) =>
                   {
                       Console.Clear();
                       Console.WriteLine($"{name}: {percent:F1}%");
                   });
            }

            var catalog = await manager.GetCatalogAsync();
            var models = await catalog.ListModelsAsync();


            // Probably I need these
            // https://developer.nvidia.com/cuda-12-8-0-download-archive?utm_source=chatgpt.com
            // https://developer.nvidia.com/cuda/cuda-x-libraries/cudnn?utm_source=chatgpt.com

            var found = models.FirstOrDefault(n => n.Id == "qwen3.5-4b-cuda-gpu:4");

            if (found == null)
            {
                Console.WriteLine("Model not found");
            }


            Console.WriteLine($"Models available: {models.Count()}");
            Console.WriteLine("Whisper:" + found);


            Console.WriteLine($"Downloading model {found.Alias}...");
            await found.DownloadAsync();

            await found.LoadAsync();

            var chat = await found.GetChatClientAsync();

            bool stop = false;
            string readIn = "Hello there";

            while (!stop)
            {
                var response = await chat.CompleteChatAsync(new[] {
                new ChatMessage("user",readIn)
            });

                foreach (var ritem in response.Choices)
                {
                    Console.WriteLine(ritem.Message.Content);
                }

                readIn = Console.ReadLine();

                stop = readIn == "exit";
            }
        }
    }
}