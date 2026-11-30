namespace PCBuilderStudio.Models;

public class PowerSupply : HardwareComponent
{
    public int Wattage { get; set; }
    public string EfficiencyRating { get; set; }

    // Додаткові властивості-аліаси для сумісності
    public int MaxWattage => Wattage;
    public int NominalPowerWatts => Wattage;
    public string Certificate => EfficiencyRating;

    public PowerSupply(
        string name,
        string manufacturer,
        decimal price,
        int wattage,
        string efficiencyRating)
        : base(name, manufacturer, price)
    {
        Wattage = wattage;
        EfficiencyRating = efficiencyRating;
    }

    /// <summary>
    /// Блок живлення забезпечує енергію системі, тому власне споживання від лінії живлення компонентів = 0 Вт.
    /// Номінальна потужність БЖ доступна через властивість Wattage / MaxWattage.
    /// </summary>
    public override int GetTdpWatts() => 0;

    /// <summary>
    /// Оцінка якості та запасу потужності блока живлення з урахуванням сертифіката 80 PLUS.
    /// </summary>
    public override int GetPerformanceScore()
    {
        double efficiencyBonus = GetEfficiencyPercentage() / 100.0;
        return (int)Math.Round(Wattage * efficiencyBonus);
    }

    public int GetEfficiencyPercentage()
    {
        if (EfficiencyRating.Contains("Titanium", StringComparison.OrdinalIgnoreCase)) return 96;
        if (EfficiencyRating.Contains("Platinum", StringComparison.OrdinalIgnoreCase)) return 94;
        if (EfficiencyRating.Contains("Gold", StringComparison.OrdinalIgnoreCase)) return 90;
        if (EfficiencyRating.Contains("Silver", StringComparison.OrdinalIgnoreCase)) return 88;
        if (EfficiencyRating.Contains("Bronze", StringComparison.OrdinalIgnoreCase)) return 85;
        return 80;
    }

    public bool HasEnoughPower(int totalSystemTdpWatts, double safetyReserveRatio = 1.2)
    {
        return Wattage >= Math.Ceiling(totalSystemTdpWatts * safetyReserveRatio);
    }

    public override string GetCompatibilityKey()
    {
        return $"PSU|Wattage:{Wattage}W|Cert:{EfficiencyRating}";
    }

    public string GetSpecifications()
    {
        return $"Потужність: {Wattage} Вт | Сертифікат: {EfficiencyRating} (ККД ~{GetEfficiencyPercentage()}%)";
    }

    public override string ToString()
    {
        return $"[PSU] {Manufacturer} {Name} ({GetSpecifications()}) — {Price:N0} грн";
    }
}
