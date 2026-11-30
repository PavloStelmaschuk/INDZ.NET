using PCBuilderStudio.Models;
using PCBuilderStudio.Services;

namespace frontend.Models;

public class BuildViewModel
{
    public HardwareComponent? Cpu { get; set; }
    public HardwareComponent? Gpu { get; set; }
    public HardwareComponent? Motherboard { get; set; }
    public HardwareComponent? Psu { get; set; }

    public decimal TotalPrice { get; set; }
    public int TotalTdpWatts { get; set; }
    public int RecommendedPsuWatts { get; set; }
    public int ActualPsuWatts { get; set; }
    public int PerformanceScore { get; set; }
    public int EstimatedFps { get; set; }

    public bool IsCompatible { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public string BottleneckMessage { get; set; } = string.Empty;

    public static BuildViewModel FromBuild(PCBuild build, CompatibilityResult check)
    {
        return new BuildViewModel
        {
            Cpu = build.Cpu,
            Gpu = build.Gpu,
            Motherboard = build.Motherboard,
            Psu = build.Psu,
            TotalPrice = build.GetTotalPrice(),
            TotalTdpWatts = check.TotalTdpWatts,
            RecommendedPsuWatts = check.RecommendedPsuWatts,
            ActualPsuWatts = check.ActualPsuWatts,
            PerformanceScore = build.GetTotalPerformanceScore(),
            EstimatedFps = build.GetEstimatedFps(),
            IsCompatible = check.IsCompatible,
            Errors = check.Errors,
            Warnings = check.Warnings,
            BottleneckMessage = check.BottleneckMessage
        };
    }
}
