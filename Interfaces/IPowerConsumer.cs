namespace PCBuilderStudio.Interfaces;

public interface IPowerConsumer
{
    int GetTdpWatts();
    int GetPerformanceScore();
    string GetCompatibilityKey();
}
