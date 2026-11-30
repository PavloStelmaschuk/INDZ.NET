namespace PCBuilderStudio.Models;

public class Motherboard : HardwareComponent
{
    public string Socket { get; set; }
    public string SupportedRamType { get; set; }
    public string FormFactor { get; set; }
    public string Chipset { get; set; }
    public int TdpWatts { get; set; }

    // Додаткові властивості-аліаси для зручної інтеграції з валідатором сумісності
    public string RamType => SupportedRamType;
    public string MemoryType => SupportedRamType;

    public Motherboard(
        string name,
        string manufacturer,
        decimal price,
        string socket,
        string supportedRamType,
        string formFactor,
        string chipset,
        int tdpWatts = 45)
        : base(name, manufacturer, price)
    {
        Socket = socket;
        SupportedRamType = supportedRamType;
        FormFactor = formFactor;
        Chipset = chipset;
        TdpWatts = tdpWatts;
    }

    public override int GetTdpWatts() => TdpWatts;

    /// <summary>
    /// Оцінка класу материнської плати на основі чіпсета, типу ОЗП та форм-фактора.
    /// </summary>
    public override int GetPerformanceScore()
    {
        int score = 300;

        if (SupportedRamType.Contains("DDR5", StringComparison.OrdinalIgnoreCase))
            score += 200;
        else
            score += 100;

        if (Chipset.StartsWith("Z", StringComparison.OrdinalIgnoreCase) ||
            Chipset.StartsWith("X", StringComparison.OrdinalIgnoreCase))
            score += 250;
        else if (Chipset.StartsWith("B", StringComparison.OrdinalIgnoreCase))
            score += 150;
        else
            score += 80;

        return score;
    }

    public bool IsCompatibleWithProcessor(Processor processor)
    {
        return string.Equals(Socket, processor.Socket, StringComparison.OrdinalIgnoreCase)
            && string.Equals(SupportedRamType, processor.SupportedRamType, StringComparison.OrdinalIgnoreCase);
    }

    public override string GetCompatibilityKey()
    {
        return $"MB|Socket:{Socket}|RAM:{SupportedRamType}|FormFactor:{FormFactor}";
    }

    public string GetSpecifications()
    {
        return $"Сокет: {Socket} | Чіпсет: {Chipset} | ОЗП: {SupportedRamType} | Форм-фактор: {FormFactor}";
    }

    public override string ToString()
    {
        return $"[MB] {Manufacturer} {Name} ({GetSpecifications()}) — {Price:N0} грн";
    }
}
