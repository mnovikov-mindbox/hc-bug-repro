using HotChocolate.Diagnostics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services
	.AddOpenTelemetry()
	.ConfigureResource(r => r.AddService("hc-multi-schema-bug"))
	.WithTracing(t => t
		.AddAspNetCoreInstrumentation()
		.AddHotChocolateInstrumentation()
		.AddConsoleExporter());

// First schema — the one we hit at /graphql
builder.Services
	.AddGraphQLServer()
	.AddQueryType<DefaultQuery>()
	.AddInstrumentation(o => o.IncludeDataLoaderKeys = true);

// Second schema. Toggle the .AddInstrumentation call below to reproduce / not reproduce the bug.
builder.Services
	.AddGraphQLServer(schemaName: "Admin")
	.AddQueryType<AdminQuery>()
	.AddInstrumentation(o => o.IncludeDataLoaderKeys = true); // <-- comment this line and the bug disappears

var app = builder.Build();

app.MapGraphQL();
app.MapGraphQL("/admin", schemaName: "Admin");

app.Run();

public class DefaultQuery
{
	public string Hello() => "world";
}

public class AdminQuery
{
	public string Ping() => "pong";
}
