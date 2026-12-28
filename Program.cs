var builder = DistributedApplication.CreateBuilder(args);

// This AppHost is intentionally dashboard-only: it starts the Aspire
// Dashboard and stays alive, but it declares no application resources.
// This keeps DCP from reserving the MVC app's endpoints (for example
// http://localhost:4101), so Core.MVC.Clean can be started independently
// at any time — from its IDE launch profile or with
// dotnet run in CoreMVCClean/ — while the AppHost is running.
//
// The MVC app connects to the Dashboard on its own: its launchSettings.json
// sets OTEL_EXPORTER_OTLP_ENDPOINT to the Dashboard OTLP endpoint
// (http://localhost:18890, pinned in Application.AppHost's
// launchSettings.json), so the independently running MVC app delivers its// traces, metrics and Serilog logs to the Dashboard without being
// orchestrated by this AppHost. OTLP uses http/protobuf because Aspire 17
// pins the Dashboard's OTLP HTTP endpoint but generates its OTLP gRPC
// endpoint dynamically.
//
// Note: Aspire 17 has no public client API for an external process to
// register itself as a resource row in the Dashboard's resource list
// (the Aspire.DashboardService.Proto.V1 resource service is internal).
// Telemetry does not require registration — the MVC service appears in the
// Dashboard's structured logs, traces and metrics pages by its OTLP
// resource service name (OTEL_SERVICE_NAME=CoreMVCClean).
//
// The Dashboard frontend URL is also pinned (applicationUrl in
// launchSettings.json -> http://localhost:18888) with launchBrowser/launchUrl
// set to the same address, so every run serves the Dashboard on a fixed
// port and opens the browser there automatically.

builder.Build().Run();
