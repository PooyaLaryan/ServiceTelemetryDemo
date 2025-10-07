// See https://aka.ms/new-console-template for more information
using OpenTelemetry;
using OpenTelemetry.Metrics;
using ServiceTelemetryDemo;
using System.Diagnostics.Metrics;
using System.Net;

var ipAddress = IPAddress.Loopback;
var uriPrefixes = new List<string>
            {
                $"http://{ipAddress}:9464/"
            };

Sdk.CreateMeterProviderBuilder()
                .AddHttpClientInstrumentation()
                .AddMeter("demo.*")
                .AddPrometheusHttpListener(p =>
                {
                    p.UriPrefixes = uriPrefixes.Distinct().ToArray();
                    p.ScrapeEndpointPath = string.Empty;
                })
                .Build();


for (int i = 0;i< 10000000; i++)
{
    ServiceTelemetry.SampleCounter(true);
    Console.WriteLine("SampleCounter Invoked");
    await Task.Delay(1000);
}


Console.ReadLine();