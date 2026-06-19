# LoggerAndBackgroundJobsTest

A .NET worker service that demonstrates structured logging with **Serilog** and scheduled background jobs with **Quartz.NET**. The service runs as a long-lived console application, logging all activity to both the console and rolling file sinks.

The service registers a Quartz job (`HelloJob`) that fires repeatedly within a configurable daily time window. The job simply logs its execution timestamp and completes. Scheduling parameters (interval, start time, end time) are read from `appsettings.json` and bound to a strongly-typed `QuartzSettings` object.

Serilog is configured via `appsettings.json` to write to the console and to daily rolling log files in the `logs/` directory. The service also exposes a minimal health-check endpoint (`GET /status`) that returns a plain-text confirmation.

## Technologies / Libraries

- .NET 6
- ASP.NET Core (minimal WebHost)
- Quartz.NET 3.14 (scheduling)
- Serilog (structured logging)
- Serilog.Sinks.Console
- Serilog.Sinks.File (rolling daily logs)

## Key Features / Components

- **Quartz.NET Job Scheduling** — Configurable `HelloJob` that runs on a daily time interval (e.g., every 2 seconds between 08:00 and 22:00).
- **Serilog Structured Logging** — Logs are written to both console and daily rolling files with a custom output template.
- **Strongly-Typed Configuration** — `QuartzSettings` class maps the `QuartzSettings` section from `appsettings.json`.
- **Health Endpoint** — `GET /status` returns a simple text response to confirm the service is running.

## How to Run

1. Update `appsettings.json` with desired Quartz scheduling parameters (`IntervalInMinutes`, `StartTime`, `EndTime`).
2. Run the project. The service will start, log "Starting host…", and the `HelloJob` will execute on the configured schedule.
3. Check the console output and the `logs/` folder for rolling log files.
