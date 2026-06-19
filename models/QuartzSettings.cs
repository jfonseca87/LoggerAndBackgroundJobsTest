namespace LoggerAndBackgroundJobsTest.models;

public class QuartzSettings
{
    public int IntervalInMinutes { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
