using Betalgo.Ranul.OpenAI.ObjectModels.RealtimeModels;
using Betalgo.Ranul.OpenAI.ObjectModels.RequestModels;
using FoundryTui;
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Linq;
using Terminal.Gui;
using Terminal.Gui.App;
using static Betalgo.Ranul.OpenAI.ObjectModels.RealtimeModels.RealtimeEventTypes.Client.Conversation;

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
                LogLevel = Microsoft.AI.Foundry.Local.LogLevel.Information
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

            var found = models.FirstOrDefault(n => n.Id == "qwen2.5-7b-instruct-trtrtx-gpu:2");

            if (found == null)
            {
                return;
            }
            

            await found.DownloadAsync((progress)=>pr.ReportProgress($"Downloading model {found.Alias}...",progress));

            pr.ReportStarted("Loading Model");
            await found.LoadAsync();
            pr.ReportFinished();

            var session = new ChatSession(found);
            session.SetStreaming(true);

            session.SetOptions(new RequestOptions
            {
                Search = new SearchOptions
                {
                    Temperature = 0.2f
                },
                AdditionalOptions =
                {
                    { "chat_template_kwargs", """{"enable_thinking":false}""" }
                },
                ToolChoice = Microsoft.AI.Foundry.Local.ToolChoice.Auto 

            });

            
            session.AddToolDefinition(
    "write_file",
    "A tool for writing text output to file system.",
    """
    {
      "type": "object",
      "properties": {
        "first": { "type": "string", "description": "The absolute path including drive to write to" },
        "second": { "type": "string", "description": "The contents to write to the file" }
      },
      "required": ["first", "second"]
    }
    """);

            string readIn = "write 'hello' to c:/temp/hello.txt using tool write_file";

            while (!Stop)
            {
                if(!string.IsNullOrWhiteSpace(readIn))
                {
                    pr.ReportStarted("Processing Message");

                    var req = new Request();

                    req.AddItem(MessageItem.User(readIn));

                    try
                    {
                        await using var streamingResponse = session.ProcessStreamingRequestAsync(req);

                        await foreach (var ritem in streamingResponse)
                        {
                            if (ritem is ToolCallItem toolCall)
                            {
                                // TODO run it
                            }
                        }

                        using var finalResponse = await streamingResponse.FinalResponse;
                        foreach (var ritem in finalResponse)
                        {
                            if (ritem is TextItem t)
                            {
                                pr.Output(t.Text);
                            }
                            else
                                if (ritem is MessageItem mi)
                                {
                                    foreach (var part in mi.Parts)
                                    {
                                        if (part is TextItem ti)
                                        {
                                            pr.Output(ti.Text);
                                        }
                                    }
                                }
                                else if (ritem is ToolCallItem toolCall)
                                {
                                    // TODO run it
                                }
                        }

                        pr.ReportFinished();
                        readIn = string.Empty;
                    }
                    catch(Exception ex)
                    {
                        pr.Output(ex.ToString());
                    }
                    
                }

                // wait for user to enter a command
                while (!pendingActions.TryDequeue(out readIn))
                {
                    await Task.Delay(10);
                }
            }
        }

        public void StartAction(string action)
        {
            pendingActions.Enqueue(action);
        }
    }
}