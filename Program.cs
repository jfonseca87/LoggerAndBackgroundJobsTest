using LoggerAndBackgroundJobsTest.jobs;
using LoggerAndBackgroundJobsTest.models;
using Quartz;
using Serilog;

try
{
    var configuration = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();

    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(configuration)
        .Enrich.FromLogContext()
        .CreateLogger();

    Log.Information("Starting host…");

    var host = Host.CreateDefaultBuilder(args)
        .UseSerilog() 
        .ConfigureAppConfiguration((ctx, cfg) =>
        {
            cfg.AddConfiguration(configuration);
        })
        .ConfigureWebHostDefaults(webBuilder =>
        {
            webBuilder.ConfigureServices((ctx, services) =>
            {
                services.AddOptions<QuartzSettings>()
                        .Bind(ctx.Configuration.GetSection("QuartzSettings"));

                services.AddQuartz(q =>
                {
                    var jobKey = new JobKey("HelloJob");
                    q.AddJob<HelloJob>(opts => opts.WithIdentity(jobKey));

                    q.AddTrigger(opt =>
                    {
                        var quartzSettings = ctx.Configuration.GetSection("QuartzSettings").Get<QuartzSettings>()!;

                        opt.ForJob(jobKey)
                            .WithIdentity("HelloJob-trigger")
                            .WithDailyTimeIntervalSchedule(
                                quartzSettings!.IntervalInMinutes,
                                IntervalUnit.Second,
                                x => x
                                    .OnEveryDay()
                                    .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(
                                        quartzSettings.StartTime.Hours,
                                        quartzSettings.StartTime.Minutes))
                                    .EndingDailyAt(TimeOfDay.HourAndMinuteOfDay(
                                        quartzSettings.EndTime.Hours,
                                        quartzSettings.EndTime.Minutes)
                                    )
                            );
                    });
                });

                services.AddQuartzHostedService(opt =>
                    opt.WaitForJobsToComplete = true);
            });

            webBuilder.Configure(app =>
            {
                app.UseRouting();
                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapGet("/status", () => Results.Text("Service is running..."));
                });
            });

        })
        .Build();

    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly.");
}
finally
{
    Log.Information("Closing logger");
    Log.CloseAndFlush();
}
