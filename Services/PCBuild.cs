using PCBuilderStudio.Models;

namespace PCBuilderStudio.Services;

public class PCBuild
{
    public HardwareComponent? Cpu { get; set; }
    public HardwareComponent? Gpu { get; set; }
    public HardwareComponent? Motherboard { get; set; }
    public HardwareComponent? Psu { get; set; }

    public int PsuWattage { get; set; }

    public List<HardwareComponent> GetComponents()
    {
        var list = new List<HardwareComponent>();
        if (Cpu != null) list.Add(Cpu);
        if (Gpu != null) list.Add(Gpu);
        if (Motherboard != null) list.Add(Motherboard);
        if (Psu != null) list.Add(Psu);
        return list;
    }

    public decimal GetTotalPrice()
    {
        return GetComponents().Sum(c => c.Price);
    }

    public int GetTotalTdpWatts()
    {
        int total = 0;
        if (Cpu != null) total += Cpu.GetTdpWatts();
        if (Gpu != null) total += Gpu.GetTdpWatts();
        if (Motherboard != null) total += Motherboard.GetTdpWatts();
        return total;
    }

    public int GetTotalPerformanceScore()
    {
        int cpuScore = Cpu?.GetPerformanceScore() ?? 0;
        int gpuScore = Gpu?.GetPerformanceScore() ?? 0;

        if (cpuScore == 0 || gpuScore == 0)
        {
            return cpuScore + gpuScore;
        }

        return (int)Math.Round(cpuScore * 0.4 + gpuScore * 0.6);
    }

    public int GetEstimatedFps()
    {
        int score = GetTotalPerformanceScore();
        if (score <= 0) return 0;

        return Math.Clamp(score / 10, 15, 300);
    }

    public int ResolvePsuWattage()
    {
        if (PsuWattage > 0) return PsuWattage;
        if (Psu == null) return 0;

        string key = Psu.GetCompatibilityKey();
        string digits = new string(key.Where(char.IsDigit).ToArray());
        if (int.TryParse(digits, out int watts) && watts > 0)
        {
            return watts;
        }

        return Psu.GetPerformanceScore();
    }

    public void Clear()
    {
        Cpu = null;
        Gpu = null;
        Motherboard = null;
        Psu = null;
        PsuWattage = 0;
    }
}
