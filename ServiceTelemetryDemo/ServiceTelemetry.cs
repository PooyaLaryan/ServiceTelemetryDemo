using System.Diagnostics.Metrics;

namespace ServiceTelemetryDemo;

internal class ServiceTelemetry
{
    private static Meter SampleDemoMeter = new("demo.SampleDempMeter");
    private static Counter<int> Counter = SampleDemoMeter.CreateCounter<int>("SampleCounterName");

    internal static void SampleCounter(bool isTrue)
    {
        Counter.Add(1, new KeyValuePair<string, object>("Success", isTrue));
    }
}
