namespace PCBuilderStudio.Models;

public class GraphicsCard : HardwareComponent
{
    public int VramGb { get; set; }
    public int CoreClockMhz { get; set; }
    public int TdpWatts { get; set; }
    public string MemoryType { get; set; }

    public int MemoryGb => VramGb;
    public int FrequencyMhz => CoreClockMhz;

    public GraphicsCard(
        string name,
        string manufacturer,
        decimal price,
        int vramGb,
        int coreClockMhz,
        int tdpWatts,
        string memoryType = "GDDR6X")
        : base(name, manufacturer, price)
    {
        VramGb = vramGb;
        CoreClockMhz = coreClockMhz;
        TdpWatts = tdpWatts;
        MemoryType = memoryType;
    }

    public override int GetTdpWatts() => TdpWatts;

    public int GetGamingScore()
    {
        return (int)Math.Round((VramGb * 75) + (CoreClockMhz * 0.35) + (TdpWatts * 1.6));
    }

    public int GetWorkstationScore()
    {
        return (int)Math.Round((VramGb * 105) + (CoreClockMhz * 0.28) + (TdpWatts * 1.4));
    }

    public override int GetPerformanceScore()
    {
        return (int)Math.Round(GetGamingScore() * 0.65 + GetWorkstationScore() * 0.35);
    }

    public override string GetCompatibilityKey()
    {
        return $"{VramGb}GB|{MemoryType}";
    }

    public string GetSpecifications()
    {
        return $"VRAM: {VramGb} ГБ {MemoryType} | Частота: {CoreClockMhz} МГц | TDP: {TdpWatts} Вт | Ігровий рейтинг: {GetGamingScore()}";
    }

    public override string ToString()
    {
        return $"{Manufacturer} {Name} ({VramGb} ГБ {MemoryType}, {CoreClockMhz} МГц)";
    }
}
