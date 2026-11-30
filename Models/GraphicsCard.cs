namespace PCBuilderStudio.Models;

public class GraphicsCard : HardwareComponent
{
    public int VramGb { get; set; }
    public int CoreClockMhz { get; set; }
    public int TdpWatts { get; set; }
    public string MemoryType { get; set; }

    // Додаткові властивості-аліаси для сумісності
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

    /// <summary>
    /// Формула ігрової продуктивності (Gaming Score):
    /// висока вага частоти GPU та обсягу відеопам'яті.
    /// </summary>
    public int GetGamingScore()
    {
        return (int)Math.Round((VramGb * 220) + (CoreClockMhz * 1.45) + (TdpWatts * 3.2));
    }

    /// <summary>
    /// Формула робочої продуктивності (Workstation / Rendering Score):
    /// підвищена вага обсягу VRAM для 3D-рендерингу та AI-задач.
    /// </summary>
    public int GetWorkstationScore()
    {
        return (int)Math.Round((VramGb * 310) + (CoreClockMhz * 1.15) + (TdpWatts * 2.8));
    }

    /// <summary>
    /// Загальний індекс продуктивності відеокарти (середньозважений ігровий та робочий показник).
    /// </summary>
    public override int GetPerformanceScore()
    {
        return (int)Math.Round(GetGamingScore() * 0.65 + GetWorkstationScore() * 0.35);
    }

    public override string GetCompatibilityKey()
    {
        return $"GPU|VRAM:{VramGb}GB|TDP:{TdpWatts}W";
    }

    public string GetSpecifications()
    {
        return $"VRAM: {VramGb} ГБ {MemoryType} | Частота: {CoreClockMhz} МГц | TDP: {TdpWatts} Вт | Ігровий рейтинг: {GetGamingScore()}";
    }

    public override string ToString()
    {
        return $"[GPU] {Manufacturer} {Name} ({GetSpecifications()}) — {Price:N0} грн";
    }
}
