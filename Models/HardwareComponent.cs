using PCBuilderStudio.Interfaces;

namespace PCBuilderStudio.Models;

public abstract class HardwareComponent : IPowerConsumer
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public decimal Price { get; set; }

    protected HardwareComponent(string name, string manufacturer, decimal price)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
    }

    public abstract int GetTdpWatts();
    public abstract int GetPerformanceScore();
    public abstract string GetCompatibilityKey();

    public override string ToString()
    {
        return $"{Manufacturer} {Name} — {Price} грн";
    }
}
