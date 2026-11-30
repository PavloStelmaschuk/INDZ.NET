using frontend.Models;
using Microsoft.AspNetCore.Mvc;
using PCBuilderStudio.Models;

namespace frontend.Controllers;

public class CatalogController : Controller
{
    private static readonly List<Processor> _processors = new()
    {
        new Processor("Ryzen 5 7600X", "AMD", 9499m, "AM5", 4.7, 6, "DDR5", 105, 12),
        new Processor("Ryzen 7 7800X3D", "AMD", 16999m, "AM5", 4.2, 8, "DDR5", 120, 16),
        new Processor("Ryzen 5 5600X", "AMD", 5699m, "AM4", 3.7, 6, "DDR4", 65, 12),
        new Processor("Core i5-13400F", "Intel", 7899m, "LGA1700", 4.1, 10, "DDR4", 65, 16),
        new Processor("Core i5-14600K", "Intel", 13299m, "LGA1700", 5.3, 14, "DDR5", 125, 20),
        new Processor("Core i7-14700K", "Intel", 17899m, "LGA1700", 5.6, 20, "DDR5", 125, 28)
    };

    private static readonly List<GraphicsCard> _graphicsCards = new()
    {
        new GraphicsCard("GeForce RTX 4060", "NVIDIA", 13999m, 8, 2460, 115, "GDDR6"),
        new GraphicsCard("GeForce RTX 4070 Super", "NVIDIA", 27999m, 12, 2475, 220, "GDDR6X"),
        new GraphicsCard("GeForce RTX 4080 Super", "NVIDIA", 45999m, 16, 2550, 320, "GDDR6X"),
        new GraphicsCard("Radeon RX 7600", "AMD", 11899m, 8, 2655, 165, "GDDR6"),
        new GraphicsCard("Radeon RX 7800 XT", "AMD", 23499m, 16, 2430, 263, "GDDR6")
    };

    private static readonly List<Motherboard> _motherboards = new()
    {
        new Motherboard("MAG B650 TOMAHAWK WIFI", "MSI", 8999m, "AM5", "DDR5", "ATX", "B650", 45),
        new Motherboard("ROG STRIX X670E-F GAMING", "ASUS", 15999m, "AM5", "DDR5", "ATX", "X670E", 55),
        new Motherboard("B550M AORUS ELITE", "Gigabyte", 4399m, "AM4", "DDR4", "Micro-ATX", "B550", 35),
        new Motherboard("PRO B760M-P DDR4", "MSI", 4599m, "LGA1700", "DDR4", "Micro-ATX", "B760", 40),
        new Motherboard("Z790 AORUS ELITE AX", "Gigabyte", 11499m, "LGA1700", "DDR5", "ATX", "Z790", 50)
    };

    private static readonly List<PowerSupply> _powerSupplies = new()
    {
        new PowerSupply("MAG A550BN", "MSI", 2199m, 550, "80+ Bronze"),
        new PowerSupply("Pure Power 12 M 650W", "be quiet!", 4399m, 650, "80+ Gold"),
        new PowerSupply("RM750e", "Corsair", 5199m, 750, "80+ Gold"),
        new PowerSupply("ROG Thor 850P2", "ASUS", 9499m, 850, "80+ Platinum"),
        new PowerSupply("Straight Power 12 1000W", "be quiet!", 8999m, 1000, "80+ Platinum")
    };

    public static Processor? SelectedProcessor { get; set; } = _processors[0];
    public static GraphicsCard? SelectedGraphicsCard { get; set; } = _graphicsCards[1];
    public static Motherboard? SelectedMotherboard { get; set; } = _motherboards[0];
    public static PowerSupply? SelectedPowerSupply { get; set; } = _powerSupplies[2];

    public static IReadOnlyList<Processor> GetProcessors() => _processors;
    public static IReadOnlyList<GraphicsCard> GetGraphicsCards() => _graphicsCards;
    public static IReadOnlyList<Motherboard> GetMotherboards() => _motherboards;
    public static IReadOnlyList<PowerSupply> GetPowerSupplies() => _powerSupplies;

    public static List<HardwareComponent> GetSelectedComponents()
    {
        var list = new List<HardwareComponent>();
        if (SelectedProcessor != null) list.Add(SelectedProcessor);
        if (SelectedMotherboard != null) list.Add(SelectedMotherboard);
        if (SelectedGraphicsCard != null) list.Add(SelectedGraphicsCard);
        if (SelectedPowerSupply != null) list.Add(SelectedPowerSupply);
        return list;
    }

    [HttpGet]
    public IActionResult Index(
        string category = "All",
        string socket = "All",
        string ramType = "All",
        string? search = null)
    {
        var query = search?.Trim() ?? string.Empty;

        var filteredProcessors = _processors
            .Where(p => (socket == "All" || p.Socket.Equals(socket, StringComparison.OrdinalIgnoreCase)) &&
                        (ramType == "All" || p.SupportedRamType.Equals(ramType, StringComparison.OrdinalIgnoreCase)) &&
                        MatchesSearch(p, query))
            .ToList();

        var filteredGraphicsCards = _graphicsCards
            .Where(g => MatchesSearch(g, query))
            .ToList();

        var filteredMotherboards = _motherboards
            .Where(m => (socket == "All" || m.Socket.Equals(socket, StringComparison.OrdinalIgnoreCase)) &&
                        (ramType == "All" || m.SupportedRamType.Equals(ramType, StringComparison.OrdinalIgnoreCase)) &&
                        MatchesSearch(m, query))
            .ToList();

        var filteredPowerSupplies = _powerSupplies
            .Where(psu => MatchesSearch(psu, query))
            .ToList();

        if (category != "All")
        {
            if (!category.Equals("CPU", StringComparison.OrdinalIgnoreCase)) filteredProcessors.Clear();
            if (!category.Equals("GPU", StringComparison.OrdinalIgnoreCase)) filteredGraphicsCards.Clear();
            if (!category.Equals("MB", StringComparison.OrdinalIgnoreCase)) filteredMotherboards.Clear();
            if (!category.Equals("PSU", StringComparison.OrdinalIgnoreCase)) filteredPowerSupplies.Clear();
        }

        var allFiltered = new List<HardwareComponent>();
        allFiltered.AddRange(filteredProcessors);
        allFiltered.AddRange(filteredMotherboards);
        allFiltered.AddRange(filteredGraphicsCards);
        allFiltered.AddRange(filteredPowerSupplies);

        var viewModel = new CatalogViewModel
        {
            Processors = filteredProcessors,
            GraphicsCards = filteredGraphicsCards,
            Motherboards = filteredMotherboards,
            PowerSupplies = filteredPowerSupplies,
            AllFilteredComponents = allFiltered,
            SelectedCategory = category,
            SelectedSocket = socket,
            SelectedRamType = ramType,
            SearchQuery = query,
            AvailableSockets = _processors.Select(p => p.Socket)
                .Union(_motherboards.Select(m => m.Socket))
                .Distinct()
                .OrderBy(s => s)
                .ToList(),
            AvailableRamTypes = _processors.Select(p => p.SupportedRamType)
                .Union(_motherboards.Select(m => m.SupportedRamType))
                .Distinct()
                .OrderBy(r => r)
                .ToList(),
            SelectedProcessor = SelectedProcessor,
            SelectedGraphicsCard = SelectedGraphicsCard,
            SelectedMotherboard = SelectedMotherboard,
            SelectedPowerSupply = SelectedPowerSupply,
            StatusMessage = TempData["StatusMessage"] as string
        };

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult SelectComponent(
        string componentType,
        string name,
        string category = "All",
        string socket = "All",
        string ramType = "All",
        string? search = null)
    {
        switch (componentType?.ToUpperInvariant())
        {
            case "CPU":
                var cpu = _processors.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (cpu != null)
                {
                    SelectedProcessor = cpu;
                    TempData["StatusMessage"] = $"Процесор {cpu.Manufacturer} {cpu.Name} додано до поточної збірки.";
                }
                break;

            case "GPU":
                var gpu = _graphicsCards.FirstOrDefault(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (gpu != null)
                {
                    SelectedGraphicsCard = gpu;
                    TempData["StatusMessage"] = $"Відеокарту {gpu.Manufacturer} {gpu.Name} додано до поточної збірки.";
                }
                break;

            case "MB":
                var mb = _motherboards.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (mb != null)
                {
                    SelectedMotherboard = mb;
                    TempData["StatusMessage"] = $"Материнську плату {mb.Manufacturer} {mb.Name} додано до поточної збірки.";
                }
                break;

            case "PSU":
                var psu = _powerSupplies.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (psu != null)
                {
                    SelectedPowerSupply = psu;
                    TempData["StatusMessage"] = $"Блок живлення {psu.Manufacturer} {psu.Name} додано до поточної збірки.";
                }
                break;
        }

        return RedirectToAction(nameof(Index), new { category, socket, ramType, search });
    }

    [HttpPost]
    public IActionResult ClearBuild(
        string category = "All",
        string socket = "All",
        string ramType = "All",
        string? search = null)
    {
        SelectedProcessor = null;
        SelectedGraphicsCard = null;
        SelectedMotherboard = null;
        SelectedPowerSupply = null;
        TempData["StatusMessage"] = "Вибір комплектуючих у збірці очищено.";

        return RedirectToAction(nameof(Index), new { category, socket, ramType, search });
    }

    private static bool MatchesSearch(HardwareComponent component, string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return true;

        return component.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || component.Manufacturer.Contains(query, StringComparison.OrdinalIgnoreCase)
            || component.GetCompatibilityKey().Contains(query, StringComparison.OrdinalIgnoreCase);
    }
}
