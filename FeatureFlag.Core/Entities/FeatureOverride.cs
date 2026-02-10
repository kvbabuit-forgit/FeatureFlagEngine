using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FeatureFlag.Core.Entities
{
    public enum OverrideType
    {
        User,
        Group
    }

    public class FeatureOverride
    {
        public Guid Id { get; set; }
        public string FeatureKey { get; set; } = null!;
        public OverrideType Type { get; set; }
        public string TargetId { get; set; } = null!;
        public bool Enabled { get; set; }
    }
}
