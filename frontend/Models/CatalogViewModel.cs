using PCBuilderStudio.Models;

namespace frontend.Models;

public class CatalogViewModel
{
    public List<Processor> Processors { get; set; } = new();
    public List<GraphicsCard> GraphicsCards { get; set; } = new();
    public List<Motherboard> Motherboards { get; set; } = new();
    public List<PowerSupply> PowerSupplies { get; set; } = new();

    public List<HardwareComponent> AllFilteredComponents { get; set; } = new();

    public string SelectedCategory { get; set; } = "All";
    public string SelectedSocket { get; set; } = "All";
    public string SelectedRamType { get; set; } = "All";
    public string SearchQuery { get; set; } = string.Empty;

    public List<string> AvailableSockets { get; set; } = new();
    public List<string> AvailableRamTypes { get; set; } = new();

    public Processor? SelectedProcessor { get; set; }
    public GraphicsCard? SelectedGraphicsCard { get; set; }
    public Motherboard? SelectedMotherboard { get; set; }
    public PowerSupply? SelectedPowerSupply { get; set; }

    public string? StatusMessage { get; set; }

    public int SelectedCount =>
        (SelectedProcessor != null ? 1 : 0) +
        (SelectedGraphicsCard != null ? 1 : 0) +
        (SelectedMotherboard != null ? 1 : 0) +
        (SelectedPowerSupply != null ? 1 : 0);

    public decimal SelectedTotalPrice =>
        (SelectedProcessor?.Price ?? 0) +
        (SelectedGraphicsCard?.Price ?? 0) +
        (SelectedMotherboard?.Price ?? 0) +
        (SelectedPowerSupply?.Price ?? 0);

    public int SelectedTotalTdpWatts =>
        (SelectedProcessor?.GetTdpWatts() ?? 0) +
        (SelectedGraphicsCard?.GetTdpWatts() ?? 0) +
        (SelectedMotherboard?.GetTdpWatts() ?? 0);
}
