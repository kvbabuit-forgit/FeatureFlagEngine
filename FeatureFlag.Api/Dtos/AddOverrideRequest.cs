using FeatureFlag.Core.Entities;

namespace FeatureFlag.Api.Dtos;

public class AddOverrideRequest
{
    public OverrideType Type { get; set; }
    public string TargetId { get; set; } = null!;
    public bool Enabled { get; set; }
}
