using Microsoft.Extensions.Logging;
using Quartz;

namespace LoggerAndBackgroundJobsTest.jobs;

public class HelloJob : IJob
{
    private readonly ILogger<HelloJob> _logger;

    public HelloJob(ILogger<HelloJob> logger)
    {
        _logger = logger;
    }

    public Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("{Class} executed at {Date}", nameof(HelloJob), DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss"));
        return Task.CompletedTask;
    }
}
