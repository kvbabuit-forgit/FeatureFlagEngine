using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FeatureFlag.Core.Entities
{
    public class Feature
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public bool DefaultEnabled { get; set; }
        public string? Description { get; set; }
    }
}
