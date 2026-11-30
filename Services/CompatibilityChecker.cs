namespace PCBuilderStudio.Services;

public class CompatibilityResult
{
    public bool IsCompatible => Errors.Count == 0;
    public List<string> Errors { get; } = new();
    public List<string> Warnings { get; } = new();
    public int TotalTdpWatts { get; set; }
    public int RecommendedPsuWatts { get; set; }
    public int ActualPsuWatts { get; set; }
    public string BottleneckMessage { get; set; } = "Недостатньо даних для аналізу.";
}

public class CompatibilityChecker
{
    public CompatibilityResult Check(PCBuild build)
    {
        var result = new CompatibilityResult
        {
            TotalTdpWatts = build.GetTotalTdpWatts(),
            ActualPsuWatts = build.ResolvePsuWattage()
        };

        // Запас потужності +20%
        result.RecommendedPsuWatts = (int)Math.Ceiling(result.TotalTdpWatts * 1.2);

        CheckCompleteness(build, result);
        CheckCpuAndMotherboard(build, result);
        CheckPowerSupply(build, result);
        CheckBottleneck(build, result);

        return result;
    }

    private static void CheckCompleteness(PCBuild build, CompatibilityResult result)
    {
        if (build.Cpu == null) result.Errors.Add("Не обрано процесор.");
        if (build.Motherboard == null) result.Errors.Add("Не обрано материнську плату.");
        if (build.Gpu == null) result.Warnings.Add("Не обрано відеокарту (використовуватиметься інтегрована графіка, якщо є).");
        if (build.Psu == null && build.PsuWattage <= 0) result.Errors.Add("Не обрано блок живлення.");
    }

    private static void CheckCpuAndMotherboard(PCBuild build, CompatibilityResult result)
    {
        if (build.Cpu == null || build.Motherboard == null) return;

        string cpuKey = build.Cpu.GetCompatibilityKey().Trim();
        string mbKey = build.Motherboard.GetCompatibilityKey().Trim();

        if (string.IsNullOrEmpty(cpuKey) || string.IsNullOrEmpty(mbKey))
        {
            result.Warnings.Add("Не вдалося перевірити сумісність сокета та ОЗП (порожній ключ сумісності).");
            return;
        }

        // Очікуваний формат ключа: "SOCKET|RAM" (наприклад, "AM5|DDR5" або "LGA1700|DDR4")
        string[] cpuParts = cpuKey.Split('|', StringSplitOptions.TrimEntries);
        string[] mbParts = mbKey.Split('|', StringSplitOptions.TrimEntries);

        if (cpuParts.Length >= 2 && mbParts.Length >= 2)
        {
            if (!string.Equals(cpuParts[0], mbParts[0], StringComparison.OrdinalIgnoreCase))
            {
                result.Errors.Add($"Несумісні сокети: процесор ({cpuParts[0]}) не підходить до материнської плати ({mbParts[0]}).");
            }

            if (!string.Equals(cpuParts[1], mbParts[1], StringComparison.OrdinalIgnoreCase))
            {
                result.Errors.Add($"Несумісний тип ОЗП: процесор ({cpuParts[1]}) не збігається з платою ({mbParts[1]}).");
            }
        }
        else if (!string.Equals(cpuKey, mbKey, StringComparison.OrdinalIgnoreCase))
        {
            result.Errors.Add($"Процесор ({cpuKey}) несумісний з материнською платою ({mbKey}).");
        }
    }

    private static void CheckPowerSupply(PCBuild build, CompatibilityResult result)
    {
        if (result.ActualPsuWatts <= 0) return;

        if (result.ActualPsuWatts < result.TotalTdpWatts)
        {
            result.Errors.Add($"Блок живлення заслабкий: потрібно мінімум {result.TotalTdpWatts} Вт, обрано {result.ActualPsuWatts} Вт.");
        }
        else if (result.ActualPsuWatts < result.RecommendedPsuWatts)
        {
            result.Errors.Add($"Не вистачає запасу потужності БЖ (+20%): потрібно {result.RecommendedPsuWatts} Вт, обрано {result.ActualPsuWatts} Вт.");
        }
    }

    private static void CheckBottleneck(PCBuild build, CompatibilityResult result)
    {
        if (build.Cpu == null || build.Gpu == null)
        {
            result.BottleneckMessage = "Оберіть процесор та відеокарту для оцінки балансу системи.";
            return;
        }

        int cpuScore = build.Cpu.GetPerformanceScore();
        int gpuScore = build.Gpu.GetPerformanceScore();

        if (cpuScore <= 0 || gpuScore <= 0)
        {
            result.BottleneckMessage = "Неможливо визначити вузьке місце (відсутній індекс продуктивності).";
            return;
        }

        double maxScore = Math.Max(cpuScore, gpuScore);
        double diffPercent = Math.Abs(cpuScore - gpuScore) / maxScore * 100.0;

        if (diffPercent <= 25)
        {
            result.BottleneckMessage = $"Збірка збалансована (різниця {diffPercent:F0}%).";
        }
        else if (cpuScore < gpuScore)
        {
            result.BottleneckMessage = $"Вузьке місце — процесор (відстає на {diffPercent:F0}% від відеокарти).";
            result.Warnings.Add(result.BottleneckMessage);
        }
        else
        {
            result.BottleneckMessage = $"Вузьке місце — відеокарта (відстає на {diffPercent:F0}% від процесора).";
            result.Warnings.Add(result.BottleneckMessage);
        }
    }
}
