using FoundryTui.MyTools;
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace FoundryTui;

class Machine : IActionStarter
{
    /// <summary>
    /// User prompts that are waiting to be processed
    /// </summary>
    ConcurrentQueue<string> userPrompts = new ConcurrentQueue<string>();

    /// <summary>
    /// <para>User prompt can trigger tools etc which require results to be fed back into machine.
    /// For example roll dice needs to tell the Machine what number was rolled.  
    /// These are fed back in as a Request which is a collection of Items - can be:</para>
    /// <list type="bullet"><item>Users MessageItem only</item>
    /// <item>ToolResultItem only</item>
    /// <item>Or both (and later other types too)</item>
    /// </list>
    /// </summary>
    ConcurrentQueue<Item> followUps = new ConcurrentQueue<Item>();

    private IProgressReporter _progressReporter;

    public bool Stop = false;
    Tools myTools = new Tools();

    private bool Streaming = false;

    public async Task LoadAsync(IProgressReporter pr)
    {
        _progressReporter = pr;

        var model = await LoadModelAsync("qwen2.5-7b-instruct-trtrtx-gpu:2");

        if(model == null)
        {
            return;
        }

        var session = CreateSession(model);

        
        var rFirst = new Request();
        rFirst.AddItem(MessageItem.System("You are the GM of a roleplaying game. You should forge an exciting and intricate narrative with rich characters who have multiple motivations each that the user won't know to start with. Never speak for the players character. Pause the story whenever it would make sense for the player to provide direction on what their character would do.  You usually do not need to provide lists of available options, the user will understand that they can enter any reasonable action given the descriptions you provide. Start by using the tools to discover the setting, stats and rules of the game then stick to them."));

        await RunRequest(rFirst,session);

        // Core loop (prompt, respond)
        while (!Stop)
        {
            if(!TryBuildRequest(out var req))
            {
                await Task.Delay(10);
                continue;
            }

            pr.ReportStarted("Processing Message");
            try
            {
                await RunRequest(req, session);

                pr.ReportFinished();
            }
            catch(Exception ex)
            {
                Output(ex.ToString());
            }
        }
    }

    private async Task RunRequest(Request r, Session session)
    {
        if(Streaming)
        {
            await using var response = session.ProcessStreamingRequestAsync(r);
            await HandleResponseAsync(response);
        }
        else
        {
            var response = await session.ProcessRequestAsync(r);
            await HandleResponseAsync(response);
        }

    }


    private async Task HandleResponseAsync(StreamingResponse streamingResponse)
    {
        await foreach (var ritem in streamingResponse)
        {
            if (ritem is ToolCallItem toolCall)
            {
                var result = myTools.Run(toolCall);
                followUps.Enqueue(new ToolResultItem(toolCall.CallId, result));
            }
        }

        using var finalResponse = await streamingResponse.FinalResponse;
        foreach (var ritem in finalResponse)
        {
            if (ritem is TextItem t)
            {
                Output(t.Text);
            }
            else
                if (ritem is MessageItem mi)
                {
                    foreach (var part in mi.Parts)
                    {
                        if (part is TextItem ti)
                        {
                            Output(ti.Text);
                        }
                    }
                }
        }
    }
    private async Task HandleResponseAsync(Response response)
    {
        foreach (var ritem in response)
        {
            if (ritem is ToolCallItem toolCall)
            {
                var result = myTools.Run(toolCall);
                followUps.Enqueue(new ToolResultItem(toolCall.CallId, result));
            }
            else
                if(ritem is TextItem t)
            {
                Output(t.Text);
            }
            else
                if (ritem is MessageItem mi)
                {
                    foreach (var part in mi.Parts)
                    {
                        if (part is TextItem ti)
                        {
                            Output(ti.Text);
                        }
                    }
                }
        }
    }

    private void Output(string text)
    {
        _progressReporter.Output(text);
    }

    private bool TryBuildRequest(out Request req)
    {
        req = new Request();

        if (userPrompts.TryDequeue(out var readIn))
        {
            req.AddItem(MessageItem.User(readIn));
        }

        while (followUps.TryDequeue(out var f))
        {
            req.AddItem(f);
        }

        return req.ItemCount > 0;

    }

    private Session CreateSession(IModel? model)
    {
        var session = new ChatSession(model);

        if(Streaming)
        {
            session.SetStreaming(true);
        }


        session.SetOptions(new RequestOptions
        {
            AdditionalOptions =
            {
                { "chat_template_kwargs", """{"enable_thinking":false}""" }
            },
            ToolChoice = Microsoft.AI.Foundry.Local.ToolChoice.Auto
        });


        foreach (var def in myTools.GetDefinitions())
        {
            session.AddToolDefinition(def.Name, def.Description, def.GenerateSchema());
        }

        return session;
    }

    private async Task<IModel?> LoadModelAsync(string modelId)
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
            var result = await manager.DownloadAndRegisterEpsAsync(_progressReporter.ReportProgress);
        }

        var catalog = await manager.GetCatalogAsync();
        var models = await catalog.ListModelsAsync();

        // Probably need these (and/or latest versions)
        // https://developer.nvidia.com/cuda-12-8-0-download-archive?utm_source=chatgpt.com
        // https://developer.nvidia.com/cuda/cuda-x-libraries/cudnn?utm_source=chatgpt.com

        var found = models.FirstOrDefault(n => n.Id == modelId);

        if (found == null)
        {
            return null;
        }

        //found.Info.Capabilities

        await found.DownloadAsync((progress) => _progressReporter.ReportProgress(
            $"Downloading model {found.Alias}...", progress));

        _progressReporter.ReportStarted("Loading Model");
        await found.LoadAsync();
        _progressReporter.ReportFinished();

        return found;
    }

    public void StartAction(string action)
    {
        userPrompts.Enqueue(action);
    }
}
