namespace PCBuilderStudio.Models;

public class Processor : HardwareComponent
{
    public string Socket { get; set; }
    public double FrequencyGhz { get; set; }
    public int Cores { get; set; }
    public int Threads { get; set; }
    public string SupportedRamType { get; set; }
    public int TdpWatts { get; set; }

    // Додаткові властивості-аліаси для зручної інтеграції з модулем валідації збірки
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

    /// <summary>
    /// Формула розрахунку продуктивності процесора:
    /// враховує кількість ядер, потоків, тактову частоту та бонус пропускної здатності DDR5.
    /// </summary>
    public override int GetPerformanceScore()
    {
        double baseScore = (Cores * 180 + Threads * 60) * (FrequencyGhz / 3.5);
        double ramMultiplier = SupportedRamType.Contains("DDR5", StringComparison.OrdinalIgnoreCase) ? 1.12 : 1.0;
        return (int)Math.Round(baseScore * ramMultiplier);
    }

    public override string GetCompatibilityKey()
    {
        return $"CPU|Socket:{Socket}|RAM:{SupportedRamType}";
    }

    public string GetSpecifications()
    {
        return $"Сокет: {Socket} | {Cores} ядер / {Threads} потоків | {FrequencyGhz:F1} ГГц | ОЗП: {SupportedRamType} | TDP: {TdpWatts} Вт";
    }

    public override string ToString()
    {
        return $"[CPU] {Manufacturer} {Name} ({GetSpecifications()}) — {Price:N0} грн";
    }
}
