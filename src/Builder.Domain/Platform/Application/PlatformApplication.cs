using Builder.Domain.Common;

namespace Builder.Domain.Platform.Application;

public class PlatformApplication : PlatformObjectStatus
{
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Version { get; set; } = "1.0.0";

    public string? Logo { get; set; }

    public string? Theme { get; set; }

    public ICollection<PlatformModule> Modules { get; set; } = new List<PlatformModule>();
}