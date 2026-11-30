namespace PCBuilderStudio.Models;

public class Processor : HardwareComponent
{
    public string Socket { get; set; }
    public double FrequencyGhz { get; set; }
    public int Cores { get; set; }
    public int Threads { get; set; }
    public string SupportedRamType { get; set; }
    public int TdpWatts { get; set; }

    public double ClockSpeedGhz => FrequencyGhz;
    public string RamType => SupportedRamType;
    public string MemoryType => SupportedRamType;

    public Processor(
        string name,
        string manufacturer,
        decimal price,
        string socket,
        double frequencyGhz,
        int cores,
        string supportedRamType,
        int tdpWatts,
        int threads = 0)
        : base(name, manufacturer, price)
    {
        Socket = socket;
        FrequencyGhz = frequencyGhz;
        Cores = cores;
        Threads = threads > 0 ? threads : cores * 2;
        SupportedRamType = supportedRamType;
        TdpWatts = tdpWatts;
    }

    public override int GetTdpWatts() => TdpWatts;

    public override int GetPerformanceScore()
    {
        double baseScore = (Cores * 110 + Threads * 40) * (FrequencyGhz / 4.0);
        double ramMultiplier = SupportedRamType.Contains("DDR5", StringComparison.OrdinalIgnoreCase) ? 1.15 : 1.0;
        return (int)Math.Round(baseScore * ramMultiplier);
    }

    public override string GetCompatibilityKey()
    {
        return $"{Socket}|{SupportedRamType}";
    }

    public string GetSpecifications()
    {
        return $"Сокет: {Socket} | {Cores} ядер / {Threads} потоків | {FrequencyGhz:F1} ГГц | ОЗП: {SupportedRamType} | TDP: {TdpWatts} Вт";
    }

    public override string ToString()
    {
        return $"{Manufacturer} {Name} ({Socket}, {Cores} ядер, {FrequencyGhz:F1} ГГц, {SupportedRamType})";
    }
}
